import 'dart:async';
import 'dart:convert';

import 'package:flutter/foundation.dart';
import 'package:http/http.dart' as http;

import 'account_auth.dart';
import 'auth_configuration.dart';
import 'browser_account_auth.dart';
import 'permission_service.dart';
import 'verified_account.dart';

enum AccountSessionStatus {
  initializing,
  signedOut,
  signingIn,
  authenticated,
  demo,
  noWorkspace,
}

class AccountSessionController extends ChangeNotifier {
  AccountSessionController({
    required this.auth,
    http.Client? client,
    this.demoEnabled = AuthConfiguration.demoEnabled,
    this.apiBaseUrl = AuthConfiguration.apiBaseUrl,
  }) : _http = client ?? http.Client();
  static final instance = AccountSessionController(
    auth: createBrowserAccountAuth(),
  );
  final AccountAuth auth;
  final http.Client _http;
  final bool demoEnabled;
  final String apiBaseUrl;
  AccountSessionStatus _status = AccountSessionStatus.initializing;
  AccountSessionStatus get status => _status;
  bool get isAccountSession =>
      _status == AccountSessionStatus.authenticated ||
      _status == AccountSessionStatus.noWorkspace;
  bool get hasWorkspace =>
      _status == AccountSessionStatus.authenticated ||
      _status == AccountSessionStatus.demo;
  bool get browserSupported => auth.supported;
  bool get canCancelSignIn => auth is CancellableAccountAuth;
  bool _cancellingSignIn = false;
  bool _signingOut = false;
  bool get signingOut => _signingOut;
  String? message;
  VerifiedAccount? account;
  String? _validatedToken, _validatingToken;
  Future<void>? _initialization, _validation;
  int _generation = 0;
  StreamSubscription<void>? _ended;

  Future<void> initialize() => _initialization ??= _initialize();
  Future<void> _initialize() async {
    final generation = _generation;
    try {
      await auth.initialize();
      _listenForEnd();
      final token = await auth.accessToken();
      if (generation != _generation) return;
      if (token == null) {
        _clear();
        return;
      }
      await _validateAccount(token, generation);
    } catch (_) {
      if (generation != _generation) return;
      await _forgetSafely();
      _clear('Sign-in is unavailable. Check the connection and try again.');
    }
  }

  Future<void> signIn({Map<String, dynamic>? extraParameters}) async {
    if (_status == AccountSessionStatus.signingIn || _signingOut) return;
    // End the local demo identity before starting a normal account flow.
    final generation = ++_generation;
    _validatedToken = null;
    account = null;
    UserSessionController.instance.clearAccount();
    message = null;
    _status = AccountSessionStatus.signingIn;
    notifyListeners();
    try {
      await auth.initialize();
      if (generation != _generation) return;
      _listenForEnd();
      await auth.signIn(extraParameters: extraParameters);
      if (generation != _generation) return;
      final token = await auth.accessToken();
      if (generation != _generation) return;
      if (token != null) {
        await _validateAccount(token, generation);
      }
      // Same-page navigation leaves this document; do not manufacture an account.
      else if (!kIsWeb) {
        await _forgetSafely();
        if (generation == _generation) {
          _clear('Sign-in was not completed. Please try again.');
        }
      } else {
        _clear();
      }
    } catch (_) {
      if (generation != _generation) return;
      await _forgetSafely();
      if (generation == _generation) {
        _clear('Sign-in was not completed. Please try again.');
      }
    }
  }

  Future<void> configureTotp() =>
      signIn(extraParameters: const {'kc_action': 'CONFIGURE_TOTP'});

  Future<void> cancelPendingSignIn([
    String reason = 'Sign-in was not completed. Please try again.',
  ]) async {
    if (_status != AccountSessionStatus.signingIn || _cancellingSignIn) return;
    final generation = ++_generation;
    _cancellingSignIn = true;
    try {
      if (auth case final CancellableAccountAuth cancellable) {
        await cancellable.cancelSignIn();
      }
      await _forgetSafely();
    } finally {
      _cancellingSignIn = false;
      if (generation == _generation) _clear(reason);
    }
  }

  void enterLocalDemo() {
    if (!demoEnabled ||
        isAccountSession ||
        _signingOut ||
        _status == AccountSessionStatus.signingIn) {
      return;
    }
    _generation++;
    _validatedToken = null;
    account = null;
    message = null;
    UserSessionController.instance.startLocalDemo();
    _status = AccountSessionStatus.demo;
    notifyListeners();
  }

  Future<String> accessToken() async {
    if (!isAccountSession) throw const AccountSessionExpired();
    final generation = _generation;
    try {
      final token = await auth.accessToken();
      if (generation != _generation || !isAccountSession) {
        throw const AccountSessionExpired();
      }
      if (token == null) throw const AccountSessionExpired();
      if (_validatedToken != token) await _validateAccount(token, generation);
      if (generation != _generation || !isAccountSession) {
        throw const AccountSessionExpired();
      }
      return token;
    } on AccountSessionExpired {
      if (generation == _generation) {
        await _forgetSafely();
        if (generation == _generation) {
          _clear('Your session ended. Please sign in again.');
        }
      }
      rethrow;
    }
  }

  Future<void> _validateAccount(String token, int generation) async {
    if (_validatingToken == token && _validation != null) return _validation!;
    _validatingToken = token;
    final work = _loadAccount(token, generation);
    _validation = work;
    try {
      await work;
    } finally {
      if (identical(_validation, work)) {
        _validation = null;
        _validatingToken = null;
      }
    }
  }

  Future<void> _loadAccount(String token, int generation) async {
    final response = await _http.get(
      Uri.parse('$apiBaseUrl/api/system/v1/Session'),
      headers: {'Authorization': 'Bearer $token'},
    );
    if (generation != _generation) throw const AccountSessionExpired();
    if (response.statusCode == 401 || response.statusCode == 403) {
      throw const AccountSessionExpired();
    }
    if (response.statusCode != 200) {
      throw StateError('Account verification is unavailable.');
    }
    final verified = VerifiedAccount.fromJson(
      jsonDecode(response.body) as Map<String, dynamic>,
    );
    account = verified;
    _validatedToken = token;
    UserSessionController.instance.activateAccount(verified.toProfile());
    _status = verified.workspaceRole == null
        ? AccountSessionStatus.noWorkspace
        : AccountSessionStatus.authenticated;
    message = null;
    notifyListeners();
  }

  Future<void> signOut() async {
    if (_signingOut) return;
    final wasAccount = isAccountSession;
    _signingOut = canCancelSignIn && wasAccount;
    _clear();
    try {
      if (wasAccount) {
        try {
          await auth.signOut();
        } catch (_) {
          await _forgetSafely();
          message = 'Signed out here. The identity provider could not confirm sign-out.';
          notifyListeners();
        }
      } else {
        await _forgetSafely();
      }
    } finally {
      if (_signingOut) {
        _signingOut = false;
        notifyListeners();
      }
    }
  }

  void _clear([String? notice]) {
    _generation++;
    _validatedToken = null;
    _validatingToken = null;
    _validation = null;
    account = null;
    _status = AccountSessionStatus.signedOut;
    message = notice;
    UserSessionController.instance.clearAccount();
    notifyListeners();
  }

  void _listenForEnd() {
    _ended ??= auth.sessionEnded.listen((_) {
      if (isAccountSession) _clear('Your session ended. Please sign in again.');
    });
  }

  Future<void> _forgetSafely() async {
    try {
      await auth.forget();
    } catch (_) {
      /* Local UI still fails closed when the provider is unavailable. */
    }
  }

  @override
  void dispose() {
    _ended?.cancel();
    super.dispose();
  }
}

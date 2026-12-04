import 'dart:io';

import 'package:oidc/oidc.dart';
import 'package:oidc_default_store/oidc_default_store.dart';

import 'account_auth.dart';
import 'auth_configuration.dart';
import 'linux_oidc_callback.dart';
import 'linux_oidc_user_manager.dart';

AccountAuth createBrowserAccountAuth() =>
    Platform.isLinux ? _LinuxAccountAuth() : _MobileAccountAuth();

class _MobileAccountAuth implements AccountAuth {
  static final _mobileRedirectUri = Uri.parse(
    'io.openecommerce.front://oauth2redirect',
  );
  bool get _isLinux => false;

  OidcUserManager? _managerInstance;
  OidcUserManager get _manager => _managerInstance ??= _createManager();

  @override
  bool get supported => true;

  OidcUserManager _createManager() {
    final authority = Uri.parse(AuthConfiguration.authority);
    if (authority.scheme != 'https' &&
        !(authority.scheme == 'http' &&
            const ['localhost', '127.0.0.1', '::1'].contains(authority.host))) {
      throw StateError(
        'The identity provider must use HTTPS outside loopback.',
      );
    }
    final createManager = _isLinux
        ? LinuxOidcUserManager.new
        : OidcUserManager.lazy;
    final redirectUri = _isLinux ? LinuxOidcCallback.uri : _mobileRedirectUri;
    return createManager(
      discoveryDocumentUri: OidcUtils.getOpenIdConfigWellKnownUri(authority),
      clientCredentials: const OidcClientAuthentication.none(
        clientId: AuthConfiguration.clientId,
      ),
      store: OidcDefaultStore(),
      settings: OidcUserManagerSettings(
        redirectUri: redirectUri,
        postLogoutRedirectUri: redirectUri,
        scope: const ['openid', 'profile', 'email'],
        refreshBefore: (_) => const Duration(seconds: 15),
        initMode: OidcInitMode.blockingValidate,
        expectedIssuer: authority,
        strictIssuerValidation: true,
        supportOfflineAuth: false,
      ),
    );
  }

  @override
  Future<void> initialize() async {
    final manager = _manager;
    try {
      await manager.init();
    } catch (_) {
      await manager.dispose();
      _managerInstance = null;
      rethrow;
    }
  }

  @override
  Future<void> signIn({Map<String, dynamic>? extraParameters}) async {
    await _manager.loginAuthorizationCodeFlow(extraParameters: extraParameters);
  }

  @override
  Future<String?> accessToken() async {
    try {
      return await _manager.getAccessToken();
    } on OidcInteractionRequiredException {
      await _manager.forgetUser();
      throw const AccountSessionExpired();
    }
  }

  @override
  Future<void> signOut() async {
    try {
      await _manager.logout();
    } finally {
      await _manager.forgetUser();
    }
  }

  @override
  Future<void> forget() => _manager.forgetUser();

  @override
  Stream<void> get sessionEnded =>
      _manager.userChanges().where((user) => user == null).map((_) {});
}

class _LinuxAccountAuth extends _MobileAccountAuth
    implements CancellableAccountAuth {
  Future<OidcUser?>? _login;

  @override
  bool get _isLinux => true;

  @override
  Future<void> signIn({Map<String, dynamic>? extraParameters}) async {
    final login = (_manager as LinuxOidcUserManager).login(
      extraParameters: extraParameters,
    );
    _login = login;
    try {
      await login;
    } finally {
      _login = null;
    }
  }

  @override
  Future<void> cancelSignIn() async {
    final login = _login;
    if (login == null) return;
    (_manager as LinuxOidcUserManager).cancelLogin();
    try {
      await login;
    } catch (_) {
      // The cancelled operation must settle before a retry can use the store.
    }
  }
}

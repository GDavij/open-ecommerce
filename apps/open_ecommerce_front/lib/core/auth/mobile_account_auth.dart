import 'package:oidc/oidc.dart';
import 'package:oidc_default_store/oidc_default_store.dart';

import 'account_auth.dart';
import 'auth_configuration.dart';

AccountAuth createBrowserAccountAuth() => _MobileAccountAuth();

class _MobileAccountAuth implements AccountAuth {
  static final _redirectUri = Uri.parse('io.openecommerce.front://oauth2redirect');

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
    return OidcUserManager.lazy(
      discoveryDocumentUri: OidcUtils.getOpenIdConfigWellKnownUri(authority),
      clientCredentials: const OidcClientAuthentication.none(
        clientId: AuthConfiguration.clientId,
      ),
      store: OidcDefaultStore(),
      settings: OidcUserManagerSettings(
        redirectUri: _redirectUri,
        postLogoutRedirectUri: _redirectUri,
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
    await _manager.loginAuthorizationCodeFlow(
      extraParameters: extraParameters,
    );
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

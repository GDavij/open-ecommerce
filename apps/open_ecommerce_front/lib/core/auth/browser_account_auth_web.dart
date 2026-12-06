import 'package:oidc_core/oidc_core.dart';
import 'package:oidc_web_core/oidc_web_core.dart';

import 'account_auth.dart';
import 'auth_configuration.dart';

AccountAuth createBrowserAccountAuth() => _BrowserAccountAuth();

class _BrowserAccountAuth implements AccountAuth {
  OidcUserManagerWeb? _managerInstance;
  OidcUserManagerWeb get _manager => _managerInstance ??= _createManager();
  @override
  bool get supported => true;
  OidcUserManagerWeb _createManager() {
    final authority = Uri.parse(AuthConfiguration.authority);
    if (authority.scheme != 'https' &&
        !(authority.scheme == 'http' &&
            const ['localhost', '127.0.0.1', '::1'].contains(authority.host))) {
      throw StateError(
        'The identity provider must use HTTPS outside loopback.',
      );
    }
    final callback = Uri.base.resolve('oidc-redirect.html');
    return OidcUserManagerWeb.lazy(
      discoveryDocumentUri: OidcUtils.getOpenIdConfigWellKnownUri(authority),
      clientCredentials: const OidcClientAuthentication.none(
        clientId: AuthConfiguration.clientId,
      ),
      store: const OidcWebStore(
        storagePrefix: 'open_ecommerce_oidc',
        encryption: OidcWebStoreEncryption.required,
      ),
      settings: OidcUserManagerSettings(
        redirectUri: callback,
        postLogoutRedirectUri: callback,
        scope: const ['openid', 'profile', 'email'],
        refreshBefore: (_) => const Duration(seconds: 15),
        initMode: OidcInitMode.blockingValidate,
        expectedIssuer: authority,
        strictIssuerValidation: true,
        supportOfflineAuth: false,
        options: const OidcPlatformSpecificOptions(
          web: OidcPlatformSpecificOptions_Web(
            navigationMode:
                OidcPlatformSpecificOptions_Web_NavigationMode.samePage,
          ),
        ),
      ),
    );
  }

  @override
  Future<void> initialize() async {
    final manager = _manager;
    try { await manager.init(); }
    catch (_) { await manager.dispose(); _managerInstance = null; rethrow; }
  }
  @override
  Future<void> signIn({Map<String, dynamic>? extraParameters}) async {
    await _manager.loginAuthorizationCodeFlow(
      originalUri: Uri.base.resolve('./'),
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
      await _manager.logout(originalUri: Uri.base.resolve('./'));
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

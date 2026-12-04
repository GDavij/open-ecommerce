import 'dart:async';

import 'package:oidc/oidc.dart';

import 'linux_oidc_callback.dart';

class LinuxOidcUserManager extends OidcUserManager {
  LinuxOidcUserManager({
    required super.discoveryDocumentUri,
    required super.clientCredentials,
    required super.store,
    required super.settings,
  }) : super.lazy();

  final _callback = const LinuxOidcCallback();
  Completer<void>? _loginCancellation;

  Future<OidcUser?> login({Map<String, dynamic>? extraParameters}) async {
    final cancellation = Completer<void>();
    _loginCancellation = cancellation;
    try {
      return await loginAuthorizationCodeFlow(extraParameters: extraParameters);
    } finally {
      _loginCancellation = null;
    }
  }

  void cancelLogin() {
    final cancellation = _loginCancellation;
    if (cancellation != null && !cancellation.isCompleted) {
      cancellation.complete();
    }
  }

  @override
  Future<OidcAuthorizeResponse?> getAuthorizationResponse(
    OidcProviderMetadata metadata,
    OidcAuthorizeRequest request,
    OidcPlatformSpecificOptions options,
    Map<String, dynamic> preparationResult,
  ) async {
    final state = request.state!;
    OidcAuthorizeResponse? response;
    try {
      final endpoint = metadata.authorizationEndpoint;
      if (endpoint == null) {
        throw StateError('The issuer has no authorization endpoint.');
      }
      final uri = await _callback.waitForRedirect(
        request.generateUri(endpoint),
        state: state,
        cancellation: _loginCancellation,
      );
      if (uri != null) {
        response = await OidcEndpoints.parseAuthorizeResponse(responseUri: uri);
      }
      return response;
    } finally {
      if (response == null) {
        await store.setStateData(state: state, stateData: null);
        await store.setStateCodeVerifier(state: state, codeVerifier: null);
      }
    }
  }

  @override
  Future<OidcEndSessionResponse?> getEndSessionResponse(
    OidcProviderMetadata metadata,
    OidcEndSessionRequest request,
    OidcPlatformSpecificOptions options,
    Map<String, dynamic> preparationResult,
  ) async {
    final state = request.state!;
    try {
      final endpoint = metadata.endSessionEndpoint;
      if (endpoint == null) {
        throw StateError('The issuer has no logout endpoint.');
      }
      final uri = await _callback.waitForRedirect(
        request.generateUri(endpoint),
        state: state,
      );
      return OidcEndSessionResponse.fromJson(uri!.queryParameters);
    } catch (_) {
      await store.setStateData(state: state, stateData: null);
      rethrow;
    }
  }
}

import '../auth/account_session_controller.dart';
import '../auth/auth_configuration.dart';
import '../auth/permission_service.dart';

import 'dart:convert';

import 'package:http/http.dart' as http;

class ApiTransport {
  static const String defaultBaseUrl = AuthConfiguration.apiBaseUrl;
  final String baseUrl;

  ApiTransport({
    this.baseUrl = defaultBaseUrl,
    http.Client? client,
    AccountSessionController? session,
  }) : _http = client ?? http.Client(),
       _session = session ?? AccountSessionController.instance;

  final http.Client _http;
  final AccountSessionController _session;

  static const String keycloakTokenUrl =
      'http://localhost:8085/realms/openecommerce/protocol/openid-connect/token';
  static const String keycloakClientId = 'open-ecommerce-frontend';
  static const String keycloakPassword = 'dev';

  String? _token;
  String? _tokenIdentity;
  DateTime? _tokenExpiresAt;
  static const bool demoProfilesEnabled = bool.fromEnvironment(
    'OPEN_ECOMMERCE_DEMO_PROFILES',
  );

  Future<void> _ensureToken() async {
    final identity = UserSessionController.instance.currentUser.id;
    final revision = UserSessionController.instance.revision;
    final session = _session;
    if (session.isAccountSession) {
      final token = await session.accessToken();
      if (UserSessionController.instance.revision != revision ||
          UserSessionController.instance.currentUser.id != identity) {
        throw StateError('The signed-in account changed during the request.');
      }
      _token = token;
      _tokenIdentity = identity;
      return;
    }
    if (session.status != AccountSessionStatus.demo) {
      _token = null;
      _tokenIdentity = null;
      throw StateError('Account sign-in is required.');
    }

    if (_token != null &&
        _tokenIdentity == identity &&
        (_tokenExpiresAt?.isAfter(DateTime.now()) ?? false)) {
      return;
    }
    _token = null;
    _tokenIdentity = null;
    if (!demoProfilesEnabled) {
      throw StateError(
        'Account sign-in is required; local demonstration profiles are disabled.',
      );
    }
    final response = await _http.post(
      Uri.parse(keycloakTokenUrl),
      headers: {'Content-Type': 'application/x-www-form-urlencoded'},
      body: {
        'grant_type': 'password',
        'client_id': keycloakClientId,
        'username': UserSessionController.instance.currentUser.identityUsername,
        'password': keycloakPassword,
      },
    );
    if (UserSessionController.instance.revision != revision ||
        UserSessionController.instance.currentUser.id != identity) {
      throw StateError('The workspace profile changed during sign-in.');
    }
    if (response.statusCode != 200) {
      throw StateError('Workspace sign-in was not accepted.');
    }
    final credentials = jsonDecode(response.body) as Map<String, dynamic>;
    _token = credentials['access_token'] as String?;
    if (_token == null || _token!.isEmpty) {
      throw StateError('Workspace sign-in did not supply an access token.');
    }
    final lifetime = (credentials['expires_in'] as num?)?.toInt() ?? 60;
    _tokenExpiresAt = DateTime.now().add(
      Duration(seconds: lifetime > 30 ? lifetime - 30 : 0),
    );
    _tokenIdentity = identity;
  }

  Map<String, String> _headers(Map<String, String>? headers) {
    final merged = <String, String>{...?headers};
    if (_token != null &&
        _tokenIdentity == UserSessionController.instance.currentUser.id) {
      merged['Authorization'] = 'Bearer $_token';
    }
    return merged;
  }

  Future<http.Response> get(Uri uri, {Map<String, String>? headers}) async {
    await _ensureToken();
    return _http.get(uri, headers: _headers(headers));
  }

  Future<http.Response> post(
    Uri uri, {
    Map<String, String>? headers,
    Object? body,
    Encoding? encoding,
  }) async {
    await _ensureToken();
    return _http.post(
      uri,
      headers: _headers(headers),
      body: body,
      encoding: encoding,
    );
  }

  Future<http.Response> put(
    Uri uri, {
    Map<String, String>? headers,
    Object? body,
    Encoding? encoding,
  }) async {
    await _ensureToken();
    return _http.put(
      uri,
      headers: _headers(headers),
      body: body,
      encoding: encoding,
    );
  }

  Future<http.Response> delete(
    Uri uri, {
    Map<String, String>? headers,
    Object? body,
    Encoding? encoding,
  }) async {
    await _ensureToken();
    return _http.delete(
      uri,
      headers: _headers(headers),
      body: body,
      encoding: encoding,
    );
  }

  Future<String?> bearerToken() async {
    await _ensureToken();
    return _tokenIdentity == UserSessionController.instance.currentUser.id
        ? _token
        : null;
  }
}

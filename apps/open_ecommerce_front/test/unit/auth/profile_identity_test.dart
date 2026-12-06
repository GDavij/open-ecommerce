import 'package:open_ecommerce_front/core/auth/account_session_controller.dart';
import 'dart:async';
import 'dart:convert';

import 'package:flutter_test/flutter_test.dart';
import 'package:http/http.dart' as http;
import 'package:http/testing.dart';
import 'package:open_ecommerce_front/core/auth/permission_service.dart';
import 'package:open_ecommerce_front/core/network/api_transport.dart';
import 'package:open_ecommerce_front/domains/administration/data/services/database_api.dart';

void main() {
  final session = UserSessionController.instance;
  setUp(() { if (ApiTransport.demoProfilesEnabled) AccountSessionController.instance.enterLocalDemo(); });
  tearDown(() => session.switchUser(UserProfile.administrator));
  test('Reusing an API client after a profile switch obtains the new identity token', () async {
    session.switchUser(UserProfile.administrator);
    final usernames = <String>[];
    final headers = <String?>[];
    final api = ApiTransport(
      client: MockClient((request) async {
        if (request.url.toString() == ApiTransport.keycloakTokenUrl) {
          final username = Uri.splitQueryString(request.body)['username']!;
          usernames.add(username);
          return http.Response(
            jsonEncode({'access_token': 'token-$username'}),
            200,
          );
        }
        headers.add(request.headers['Authorization']);
        return http.Response('{}', 200);
      }),
    );
    await DatabaseApi(transport: api).getDatabaseStatus();
    if (!ApiTransport.demoProfilesEnabled) {
      expect(usernames, isEmpty);
      expect(headers, isEmpty);
      return;
    }
    session.switchUser(UserProfile.courierDriver);
    await DatabaseApi(transport: api).getDatabaseStatus();
    expect(usernames, ['profile-administrator', 'profile-courierdriver']);
    expect(headers, [
      'Bearer token-profile-administrator',
      'Bearer token-profile-courierdriver',
    ]);
  });
  test('An in-flight sign-in cannot send the previous profile token after a switch', () async {
    session.switchUser(UserProfile.administrator);
    final gate = Completer<http.Response>();
    var apiCalls = 0;
    final api = ApiTransport(
      client: MockClient((request) async {
        if (request.url.toString() == ApiTransport.keycloakTokenUrl) {
          return gate.future;
        }
        apiCalls++;
        return http.Response('{}', 200);
      }),
    );
    final loading = DatabaseApi(transport: api).getDatabaseStatus();
    await Future<void>.delayed(Duration.zero);
    session.switchUser(UserProfile.courierDriver);
    gate.complete(http.Response('{"access_token":"old-profile-token"}', 200));
    expect(await loading, isNull);
    expect(apiCalls, 0);
  });
}

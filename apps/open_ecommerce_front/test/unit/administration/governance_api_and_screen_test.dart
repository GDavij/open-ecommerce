import 'dart:convert';

import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:http/http.dart' as http;
import 'package:http/testing.dart';
import 'package:open_ecommerce_front/core/auth/account_auth.dart';
import 'package:open_ecommerce_front/core/auth/account_session_controller.dart';
import 'package:open_ecommerce_front/core/network/api_transport.dart';
import 'package:open_ecommerce_front/domains/administration/data/administration_api.dart';
import 'package:open_ecommerce_front/features/administration/presentation/administration_screen.dart';

class _TestAuth implements AccountAuth {
  @override
  bool get supported => true;
  @override
  Future<void> initialize() async {}
  @override
  Future<void> signIn({Map<String, dynamic>? extraParameters}) async {}
  @override
  Future<String?> accessToken() async => 'test-token';
  @override
  Future<void> signOut() async {}
  @override
  Future<void> forget() async {}
  @override
  Stream<void> get sessionEnded => const Stream.empty();
}

void main() {
  group('GovernanceApi & TenantsApi', () {
    test('calls expected governance endpoints and parses responses', () async {
      final calls = <String>[];
      final client = MockClient((req) async {
        calls.add('${req.method} ${req.url.path}');
        if (req.url.path == '/api/system/v1/Session') {
          return http.Response(
            jsonEncode({
              'subject': 'admin-1',
              'issuer': 'http://localhost:8085/realms/openecommerce',
              'email': 'admin@openecommerce.local',
              'name': 'Admin',
              'roles': ['Administrator'],
            }),
            200,
          );
        }
        if (req.url.path == '/api/user-access/v1/Accounts' && req.method == 'GET') {
          return http.Response(
            jsonEncode([
              {
                'id': 'acc-1',
                'accountType': 'Staff',
                'email': 'driver@openecommerce.local',
                'role': 'Driver',
                'active': true,
              },
            ]),
            200,
          );
        }
        if (req.url.path == '/api/user-access/v1/Accounts/acc-1/role' &&
            req.method == 'PUT') {
          return http.Response(jsonEncode({'id': 'acc-1', 'role': 'Logistics'}), 200);
        }
        if (req.url.path == '/api/system/v1/Governance/hubs' &&
            req.method == 'POST') {
          return http.Response(jsonEncode({'id': 'hub-1', 'code': 'SP-01'}), 201);
        }
        if (req.url.path == '/api/system/v1/Governance/hubs/hub-1' &&
            req.method == 'PUT') {
          return http.Response(jsonEncode({'id': 'hub-1', 'name': 'SP Hub Updated'}), 200);
        }
        if (req.url.path == '/api/system/v1/Governance/collaborators/col-1' &&
            req.method == 'PUT') {
          return http.Response(jsonEncode({'id': 'col-1', 'firstName': 'Ana'}), 200);
        }
        if (req.url.path == '/api/system/v1/Tenants' && req.method == 'POST') {
          return http.Response(
            jsonEncode({
              'id': 't-1',
              'name': 'SP Branch',
              'slug': 'sp-branch',
              'planTier': 0,
              'status': 0,
            }),
            201,
          );
        }
        return http.Response('[]', 200);
      });

      final session = AccountSessionController(auth: _TestAuth(), client: client);
      await session.initialize();

      final api = AdministrationApi(
        transport: ApiTransport(client: client, session: session),
      );

      final accounts = await api.governance.getAccounts();
      expect(accounts, hasLength(1));
      expect(accounts.first['email'], 'driver@openecommerce.local');

      final roleOk = await api.governance.updateAccountRole('acc-1', role: 'Logistics');
      expect(roleOk, isTrue);

      final hubOk = await api.governance.createHub({'code': 'SP-01', 'name': 'SP Hub'});
      expect(hubOk, isTrue);

      final hubUpdated = await api.governance.updateHub('hub-1', {'name': 'SP Hub Updated'});
      expect(hubUpdated, isTrue);

      final colUpdated = await api.governance.updateCollaborator('col-1', {'firstName': 'Ana'});
      expect(colUpdated, isTrue);

      final tenant = await api.tenants.createTenant(name: 'SP Branch', slug: 'sp-branch');
      expect(tenant, isNotNull);
      expect(tenant!.slug, 'sp-branch');

      expect(calls, containsAllInOrder([
        'GET /api/user-access/v1/Accounts',
        'PUT /api/user-access/v1/Accounts/acc-1/role',
        'POST /api/system/v1/Governance/hubs',
        'PUT /api/system/v1/Governance/hubs/hub-1',
        'PUT /api/system/v1/Governance/collaborators/col-1',
        'POST /api/system/v1/Tenants',
      ]));
    });
  });

  testWidgets(
    'AdministrationScreen renders 5 governance tabs cleanly at 360px mobile width',
    (WidgetTester tester) async {
      tester.view.physicalSize = const Size(360, 800);
      tester.view.devicePixelRatio = 1.0;
      addTearDown(tester.view.resetPhysicalSize);

      await tester.pumpWidget(
        const MaterialApp(home: Scaffold(body: AdministrationScreen())),
      );
      await tester.pumpAndSettle();

      expect(find.text('Workspaces'), findsOneWidget);
      expect(find.text('Accounts'), findsOneWidget);
      expect(find.text('Staff'), findsOneWidget);
      expect(find.text('Branches'), findsOneWidget);
      expect(find.text('Customers'), findsOneWidget);

      await tester.ensureVisible(find.text('Branches'));
      await tester.tap(find.text('Branches'));
      await tester.pumpAndSettle();
      expect(find.text('Branches & Hubs'), findsOneWidget);

      await tester.ensureVisible(find.text('Customers'));
      await tester.tap(find.text('Customers'));
      await tester.pumpAndSettle();
      expect(find.text('No customer registrations returned.'), findsOneWidget);
    },
  );
}

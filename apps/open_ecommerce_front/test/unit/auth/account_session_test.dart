import 'package:open_ecommerce_front/core/auth/account_auth.dart';
import '../../support/account_fixtures.dart';
import 'dart:async';
import 'dart:convert';

import 'package:flutter_test/flutter_test.dart';
import 'package:http/http.dart' as http;
import 'package:http/testing.dart';
import 'package:open_ecommerce_front/core/auth/account_session_controller.dart';
import 'package:open_ecommerce_front/core/auth/permission_service.dart';
import 'package:open_ecommerce_front/core/auth/verified_account.dart';
import 'package:open_ecommerce_front/core/network/api_transport.dart';
import 'package:open_ecommerce_front/domains/administration/data/services/database_api.dart';

class _DesktopAccountAuth extends FakeAccountAuth
    implements CancellableAccountAuth {
  final logout = Completer<void>();
  int signInCalls = 0;

  @override
  Future<void> signIn({Map<String, dynamic>? extraParameters}) async {
    signInCalls++;
    await super.signIn(extraParameters: extraParameters);
  }

  @override
  Future<void> signOut() async {
    await logout.future;
    await super.signOut();
  }

  @override
  Future<void> cancelSignIn() async {}
}

void main() {
  final users = UserSessionController.instance;
  tearDown(() {
    users.clearAccount();
    for (final p in UserSessionController.profiles) {
      p.resetToDefaults();
    }
  });
  test(
    'Desktop blocks re-entry until provider logout and local cleanup finish',
    () async {
      final auth = _DesktopAccountAuth()..token = 'example-access';
      final session = AccountSessionController(
        auth: auth,
        demoEnabled: true,
        client: MockClient(
          (_) async => http.Response(jsonEncode(accountBody()), 200),
        ),
      );
      addTearDown(session.dispose);
      await session.initialize();
      final logout = session.signOut();
      expect(session.signingOut, isTrue);
      expect(session.account, isNull);
      await session.signIn();
      session.enterLocalDemo();
      expect(auth.signInCalls, 0);
      expect(session.status, AccountSessionStatus.signedOut);

      auth.logout.complete();
      await logout;
      expect(session.signingOut, isFalse);
      await session.signIn();
      expect(auth.signInCalls, 1);
    },
  );
  test('All thirteen issuer roles resolve exactly one workspace; Administrator wins and ambiguous business grants fail closed', () {
    for (final entry in VerifiedAccount.realmRoles.entries) {
      final account = VerifiedAccount.fromJson(accountBody(roles: [entry.key]));
      expect(account.workspaceRole, entry.value);
      expect(
        account.toProfile().permissions,
        ProfilePermissions.ceilings[entry.value],
      );
    }
    expect(
      VerifiedAccount.fromJson(
        accountBody(roles: ['Administrator', 'FinanceManager']),
      ).workspaceRole,
      AppRole.administrator,
    );
    expect(
      VerifiedAccount.fromJson(
        accountBody(roles: ['FinanceManager', 'LogisticsManager']),
      ).workspaceRole,
      isNull,
    );
    expect(
      VerifiedAccount.fromJson(accountBody(roles: ['Staff', 'not-a-workspace']))
          .toProfile()
          .accessibleModuleLabels,
      isEmpty,
    );
  });
  test('Restored account uses API-verified identity and cannot switch into another profile or local demo', () async {
    final auth = FakeAccountAuth()..token = 'account-access';
    final session = AccountSessionController(
      auth: auth,
      demoEnabled: true,
      client: MockClient((request) async {
        expect(request.headers['Authorization'], 'Bearer account-access');
        return http.Response(jsonEncode(accountBody(roles: ['Driver'])), 200);
      }),
    );
    addTearDown(session.dispose);
    await session.initialize();
    expect(session.status, AccountSessionStatus.authenticated);
    expect(users.currentUser.name, 'Synthetic Account');
    expect(users.canAccessModule('courier'), isTrue);
    users.switchUser(UserProfile.administrator);
    session.enterLocalDemo();
    users.togglePermission(AppPermission.administrationRead, true);
    expect(users.currentUser.role, AppRole.courierDriver);
    expect(users.canAccessModule('administration'), isFalse);
    expect(session.status, AccountSessionStatus.authenticated);
  });
  test('Default signed-out session obtains no business token and does not enter demo implicitly', () async {
    final auth = FakeAccountAuth();
    final session = AccountSessionController(auth: auth, demoEnabled: false);
    addTearDown(session.dispose);
    await session.initialize();
    session.enterLocalDemo();
    expect(session.status, AccountSessionStatus.signedOut);
    expect(users.currentUser.activePermissions, isEmpty);
    await expectLater(
      session.accessToken(),
      throwsA(isA<AccountSessionExpired>()),
    );
  });
  test('Unknown account role stays authenticated without a workspace or demo escalation', () async {
    final auth = FakeAccountAuth()..token = 'unknown';
    final session = AccountSessionController(
      auth: auth,
      demoEnabled: true,
      client: MockClient(
        (_) async => http.Response(
          jsonEncode(accountBody(roles: ['UnmappedRole'])),
          200,
        ),
      ),
    );
    addTearDown(session.dispose);
    await session.initialize();
    expect(session.status, AccountSessionStatus.noWorkspace);
    expect(users.accountActive, isTrue);
    users.switchUser(UserProfile.administrator);
    session.enterLocalDemo();
    expect(users.currentUser.activePermissions, isEmpty);
  });
  test('Terminal expiry clears identity and tokens instead of reusing the previous account', () async {
    final auth = FakeAccountAuth()..token = 'initial';
    final session = AccountSessionController(
      auth: auth,
      client: MockClient(
        (_) async => http.Response(jsonEncode(accountBody()), 200),
      ),
    );
    addTearDown(session.dispose);
    await session.initialize();
    auth.expired = true;
    await expectLater(
      session.accessToken(),
      throwsA(isA<AccountSessionExpired>()),
    );
    expect(session.status, AccountSessionStatus.signedOut);
    expect(session.account, isNull);
    expect(users.currentUser.permissions, isEmpty);
  });
  test('Logout wins over an in-flight account verification response', () async {
    final gate = Completer<http.Response>();
    final auth = FakeAccountAuth()..token = 'pending';
    final session = AccountSessionController(
      auth: auth,
      client: MockClient((_) => gate.future),
    );
    addTearDown(session.dispose);
    final restore = session.initialize();
    await Future<void>.delayed(Duration.zero);
    await session.signOut();
    gate.complete(http.Response(jsonEncode(accountBody()), 200));
    await restore;
    expect(session.status, AccountSessionStatus.signedOut);
    expect(users.currentUser.permissions, isEmpty);
  });
  test('Fresh tokens are rechecked once across concurrent callers and can change the workspace', () async {
    var validations = 0;
    final auth = FakeAccountAuth()..token = 'initial';
    final session = AccountSessionController(
      auth: auth,
      client: MockClient((request) async {
        validations++;
        await Future<void>.delayed(Duration.zero);
        return http.Response(
          jsonEncode(
            accountBody(
              roles: request.headers['Authorization'] == 'Bearer initial'
                  ? ['Driver']
                  : ['Customer'],
            ),
          ),
          200,
        );
      }),
    );
    addTearDown(session.dispose);
    await session.initialize();
    auth.token = 'refreshed';
    expect(await Future.wait([session.accessToken(), session.accessToken()]), [
      'refreshed',
      'refreshed',
    ]);
    expect(validations, 2);
    expect(users.currentUser.role, AppRole.customer);
    expect(users.canAccessModule('courier'), isFalse);
  });
  test('An API client uses the account token, sends no password request and cannot reuse it after sign-out', () async {
    final auth = FakeAccountAuth()..token = 'normal-account';
    final session = AccountSessionController(
      auth: auth,
      client: MockClient(
        (_) async => http.Response(jsonEncode(accountBody()), 200),
      ),
    );
    addTearDown(session.dispose);
    await session.initialize();
    final calls = <String?>[];
    final api = ApiTransport(
      session: session,
      client: MockClient((request) async {
        expect(request.url.path, '/api/system/v1/Database/status');
        expect(request.method, 'GET');
        calls.add(request.headers['Authorization']);
        return http.Response('{}', 200);
      }),
    );
    expect(await DatabaseApi(transport: api).getDatabaseStatus(), isNotNull);
    await session.signOut();
    expect(await DatabaseApi(transport: api).getDatabaseStatus(), isNull);
    expect(calls, ['Bearer normal-account']);
    expect(auth.signOutCalls, 1);
    expect(users.currentUser.permissions, isEmpty);
  });
  test('Provider initialization failure can recover through an explicit sign-in retry', () async {
    final auth = FakeAccountAuth()..failInitialize = true;
    final session = AccountSessionController(auth:auth,client:MockClient((_) async=>http.Response(jsonEncode(accountBody()),200)));
    addTearDown(session.dispose);
    await session.initialize();expect(session.status,AccountSessionStatus.signedOut);
    auth.failInitialize=false;auth.token='recovered';
    await session.signIn();expect(session.status,AccountSessionStatus.authenticated);
    auth.ended.add(null);await Future<void>.delayed(Duration.zero);
    expect(session.status,AccountSessionStatus.signedOut);expect(users.currentUser.permissions,isEmpty);
  });
  test('Rejected provider sign-in is sanitised and fails closed', () async {
    final auth = FakeAccountAuth()..failSignIn = true;
    final session = AccountSessionController(auth: auth);
    addTearDown(session.dispose);
    await session.initialize();
    await session.signIn();
    expect(session.status, AccountSessionStatus.signedOut);
    expect(session.message, isNot(contains('private provider details')));
    expect(users.currentUser.permissions, isEmpty);
  });
}

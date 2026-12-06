import 'dart:async';

import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:open_ecommerce_front/core/auth/account_auth.dart';
import 'package:open_ecommerce_front/core/auth/account_session_controller.dart';
import 'package:open_ecommerce_front/core/auth/permission_service.dart';
import 'package:open_ecommerce_front/shared/layouts/account_gate.dart';
import 'package:open_ecommerce_front/shared/layouts/responsive_shell.dart';

class SignedOutAuth implements AccountAuth {
  @override
  bool get supported => true;
  @override
  Future<void> initialize() async {}
  @override
  Future<String?> accessToken() async => null;
  @override
  Future<void> signIn({Map<String, dynamic>? extraParameters}) async {}
  @override
  Future<void> signOut() async {}
  @override
  Future<void> forget() async {}
  @override
  Stream<void> get sessionEnded => const Stream.empty();
}

void main() {
  tearDown(UserSessionController.instance.clearAccount);
  testWidgets(
    'Default account gateway exposes sign-in without an administrator workspace or demo entry',
    (tester) async {
      final controller = AccountSessionController(
        auth: SignedOutAuth(),
        demoEnabled: false,
      );
      addTearDown(controller.dispose);
      await tester.pumpWidget(
        MaterialApp(home: AccountGate(controller: controller)),
      );
      await tester.pumpAndSettle();
      expect(find.text('Sign in'), findsOneWidget);
      expect(find.byType(ResponsiveShell), findsNothing);
      expect(find.text('Administration'), findsNothing);
      expect(find.text('Open local demo'), findsNothing);
      expect(UserSessionController.instance.currentUser.permissions, isEmpty);
    },
  );
  testWidgets(
    'Opt-in demo is an explicit entry rather than automatic sign-in',
    (tester) async {
      final controller = AccountSessionController(
        auth: SignedOutAuth(),
        demoEnabled: true,
      );
      addTearDown(controller.dispose);
      await tester.pumpWidget(
        MaterialApp(home: AccountGate(controller: controller)),
      );
      await tester.pumpAndSettle();
      expect(find.text('Open local demo'), findsOneWidget);
      expect(find.byType(ResponsiveShell), findsNothing);
      expect(controller.status, AccountSessionStatus.signedOut);
    },
  );
}

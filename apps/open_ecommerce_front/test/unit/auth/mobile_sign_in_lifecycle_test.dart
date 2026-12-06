import 'dart:async';

import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:open_ecommerce_front/core/auth/account_auth.dart';
import 'package:open_ecommerce_front/core/auth/account_session_controller.dart';
import 'package:open_ecommerce_front/shared/layouts/account_gate.dart';

class _PendingSignInAuth implements AccountAuth {
  final Completer<void> signInCompleter = Completer<void>();
  Map<String, dynamic>? lastExtraParameters;

  @override
  bool get supported => true;

  @override
  Future<void> initialize() async {}

  @override
  Future<void> signIn({Map<String, dynamic>? extraParameters}) {
    lastExtraParameters = extraParameters;
    return signInCompleter.future;
  }

  @override
  Future<String?> accessToken() async => null;

  @override
  Future<void> signOut() async {}

  @override
  Future<void> forget() async {}

  @override
  Stream<void> get sessionEnded => const Stream.empty();
}

class _CancellableSignInAuth extends _PendingSignInAuth
    implements CancellableAccountAuth {
  @override
  Future<void> cancelSignIn() async => signInCompleter.complete();
}

void main() {
  test(
    'cancelPendingSignIn resets signingIn state with retryable error message',
    () async {
      final auth = _PendingSignInAuth();
      final controller = AccountSessionController(
        auth: auth,
        demoEnabled: true,
      );

      unawaited(controller.signIn());
      await Future<void>.delayed(Duration.zero);
      expect(controller.status, AccountSessionStatus.signingIn);

      await controller.cancelPendingSignIn();
      expect(controller.status, AccountSessionStatus.signedOut);
      expect(
        controller.message,
        'Sign-in was not completed. Please try again.',
      );

      // Demo remains available after cancelled sign-in.
      controller.enterLocalDemo();
      auth.signInCompleter.complete();
      await Future<void>.delayed(Duration.zero);
      expect(controller.status, AccountSessionStatus.demo);
    },
  );

  test(
    'configureTotp passes kc_action=CONFIGURE_TOTP to OIDC sign-in flow',
    () async {
      final auth = _PendingSignInAuth();
      final controller = AccountSessionController(auth: auth);

      unawaited(controller.configureTotp());
      await Future<void>.delayed(Duration.zero);

      expect(auth.lastExtraParameters, {'kc_action': 'CONFIGURE_TOTP'});
    },
  );

  testWidgets(
    'AccountGate cancels pending sign-in when app resumes without completing OIDC',
    (WidgetTester tester) async {
      final auth = _PendingSignInAuth();
      final controller = AccountSessionController(
        auth: auth,
        demoEnabled: true,
      );

      await tester.pumpWidget(
        MaterialApp(home: AccountGate(controller: controller)),
      );
      await tester.pump();

      await tester.tap(find.text('Sign in'));
      await tester.pump();
      expect(controller.status, AccountSessionStatus.signingIn);
      expect(find.byType(CircularProgressIndicator), findsOneWidget);

      tester.binding.handleAppLifecycleStateChanged(AppLifecycleState.resumed);
      await tester.pump(const Duration(milliseconds: 950));

      expect(controller.status, AccountSessionStatus.signedOut);
      expect(
        find.text('Sign-in was not completed. Please try again.'),
        findsOneWidget,
      );
      expect(find.text('Sign in'), findsOneWidget);
      expect(find.text('Open local demo'), findsOneWidget);
    },
  );

  testWidgets(
    'Desktop focus does not cancel the login, but Cancel sign-in does',
    (WidgetTester tester) async {
      final auth = _CancellableSignInAuth();
      final controller = AccountSessionController(auth: auth);
      await tester.pumpWidget(
        MaterialApp(home: AccountGate(controller: controller)),
      );
      await tester.pump();
      await tester.tap(find.text('Sign in'));
      await tester.pump();

      tester.binding.handleAppLifecycleStateChanged(AppLifecycleState.resumed);
      await tester.pump(const Duration(milliseconds: 950));
      expect(controller.status, AccountSessionStatus.signingIn);

      await tester.tap(find.text('Cancel sign-in'));
      await tester.pump();
      expect(auth.signInCompleter.isCompleted, isTrue);
      expect(controller.status, AccountSessionStatus.signedOut);
      expect(find.text('Sign in'), findsOneWidget);
    },
  );
}

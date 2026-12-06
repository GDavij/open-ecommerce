import 'package:open_ecommerce_front/core/auth/verified_account.dart';
import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:open_ecommerce_front/core/auth/permission_service.dart';
import 'package:open_ecommerce_front/shared/components/user_login_permissions_dialog.dart';

void main() {
  group('UserLoginPermissionsDialog Widget Tests', () {
    setUp(() {
      final admin = UserSessionController.availableProfiles.firstWhere(
        (p) => p.role == AppRole.administrator,
      );
      UserSessionController.instance.switchUser(admin);
      UserSessionController.instance.resetCurrentPermissions();
    });

    testWidgets('Signed-in account sees its own profile without the demo identities', (tester) async {
      tester.view.physicalSize = const Size(1200,1000);tester.view.devicePixelRatio=1;
      addTearDown(tester.view.resetPhysicalSize);
      final session = UserSessionController.instance;
      addTearDown(session.clearAccount);
      session.activateAccount(VerifiedAccount.fromJson({
        'subject':'signed-courier','issuer':'https://issuer.example/realm','name':'Signed Courier',
        'email':'courier@example.invalid','roles':['Driver'],
      }).toProfile());
      await tester.pumpWidget(const MaterialApp(home:Scaffold(body:UserLoginPermissionsDialog())));
      await tester.pumpAndSettle();
      expect(find.text('Signed Courier'),findsWidgets);
      expect(find.text('Gabriel Medina'),findsNothing);expect(find.text('Elena Rostova'),findsNothing);
      expect(find.text('Open Profile'),findsNothing);
      session.switchUser(UserProfile.administrator);
      expect(session.currentUser.role,AppRole.courierDriver);
    });

    testWidgets('Renders user profiles and allows profile switching', (
      WidgetTester tester,
    ) async {
      UserSessionController.instance.switchUser(UserProfile.administrator);
      tester.view.physicalSize = const Size(1200, 1000);
      tester.view.devicePixelRatio = 1.0;
      addTearDown(tester.view.resetPhysicalSize);

      await tester.pumpWidget(
        const MaterialApp(
          home: Scaffold(body: UserLoginPermissionsDialog(initialTab: 0)),
        ),
      );
      await tester.pump();
      await tester.pump(const Duration(milliseconds: 100));

      expect(find.text('Workspace Profiles'), findsOneWidget);
      expect(find.text('Gabriel Medina'), findsWidgets); // Header & List
      await tester.scrollUntilVisible(
        find.text('Elena Rostova'),
        120,
        scrollable: find.byType(Scrollable).last,
      );
      // The enclosing profile card contains its own sign-in action.
      final buttons = find.widgetWithText(ElevatedButton, 'Open Profile');
      if (!const bool.fromEnvironment('OPEN_ECOMMERCE_DEMO_PROFILES')) {
        expect(tester.widget<ElevatedButton>(buttons.first).onPressed, isNull);
        return;
      }
      await tester.tap(buttons.first);
      await tester.pump();
      await tester.pump(const Duration(milliseconds: 100));

      expect(
        UserSessionController.instance.currentUser.role,
        AppRole.executive,
      );
    });

    testWidgets(
      'Permissions matrix is read only and cannot grant other workspaces',
      (WidgetTester tester) async {
        tester.view.physicalSize = const Size(1200, 1000);
        tester.view.devicePixelRatio = 1.0;
        addTearDown(tester.view.resetPhysicalSize);

        final finance = UserSessionController.availableProfiles.firstWhere(
          (p) => p.role == AppRole.financeManager,
        );
        UserSessionController.instance.switchUser(finance);

        await tester.pumpWidget(
          const MaterialApp(
            home: Scaffold(body: UserLoginPermissionsDialog(initialTab: 1)),
          ),
        );
        await tester.pump();
        await tester.pump(const Duration(milliseconds: 100));

        for (final tile in tester.widgetList<SwitchListTile>(
          find.byType(SwitchListTile),
        )) {
          expect(tile.onChanged, isNull);
        }
        expect(
          tester
              .widget<OutlinedButton>(
                find.widgetWithText(OutlinedButton, 'Reset to Role Defaults'),
              )
              .onPressed,
          isNull,
        );
        // Category headers exist
        expect(find.text('COMMERCE & ORDERS'), findsOneWidget);

        // Reset to Role Defaults button exists
        expect(find.text('Reset to Role Defaults'), findsOneWidget);

        // Verify switch exists for View Orders & Sagas
        expect(find.text('View Orders & Sagas'), findsOneWidget);

        // Scroll down to check Finance category
        await tester.scrollUntilVisible(
          find.text('FINANCE & TREASURY'),
          200,
          scrollable: find.byType(Scrollable).last,
        );
        expect(find.text('FINANCE & TREASURY'), findsOneWidget);
      },
    );
  });
}

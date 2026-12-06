import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:open_ecommerce_front/core/auth/permission_service.dart';
import 'package:open_ecommerce_front/shared/layouts/responsive_shell.dart';
import 'package:open_ecommerce_front/shared/components/bespoke_sidebar.dart';
import 'package:open_ecommerce_front/features/courier/presentation/courier_mobile_screen.dart';

void main() {
  group('ResponsiveShell Widget Tests', () {
    setUp(() {
      final admin = UserSessionController.availableProfiles.firstWhere(
        (p) => p.role == AppRole.administrator,
      );
      UserSessionController.instance.switchUser(admin);
      UserSessionController.instance.resetCurrentPermissions();
    });

    testWidgets(
      'Renders BespokeSidebar when screen width is desktop (>= 900)',
      (WidgetTester tester) async {
        tester.view.physicalSize = const Size(1200, 800);
        tester.view.devicePixelRatio = 1.0;
        addTearDown(tester.view.resetPhysicalSize);

        await tester.pumpWidget(const MaterialApp(home: ResponsiveShell()));
        await tester.pump();
        await tester.pump(const Duration(milliseconds: 50));

        expect(find.byType(BespokeSidebar), findsOneWidget);
      },
    );

    testWidgets(
      'Single-workspace mobile profile does not show unrelated bottom navigation',
      (WidgetTester tester) async {
        tester.view.physicalSize = const Size(400, 800);
        tester.view.devicePixelRatio = 1.0;
        addTearDown(tester.view.resetPhysicalSize);

        await tester.pumpWidget(const MaterialApp(home: ResponsiveShell()));
        await tester.pump();
        await tester.pump(const Duration(milliseconds: 50));

        expect(find.byType(BottomNavigationBar), findsNothing);
        expect(find.text('Administration'), findsWidgets);
        expect(find.text('B2C Storefront'), findsNothing);
      },
    );

    testWidgets(
      'Carlos Lima (Courier) sees strictly Courier Cockpit and no executive modules',
      (WidgetTester tester) async {
        final courier = UserSessionController.availableProfiles.firstWhere(
          (p) => p.role == AppRole.courierDriver,
        );
        UserSessionController.instance.switchUser(courier);

        tester.view.physicalSize = const Size(1200, 800);
        tester.view.devicePixelRatio = 1.0;
        addTearDown(tester.view.resetPhysicalSize);

        await tester.pumpWidget(const MaterialApp(home: ResponsiveShell()));
        await tester.pump();
        await tester.pump(const Duration(milliseconds: 50));

        // Courier Cockpit is the only navigation item rendered
        expect(find.text('Courier Cockpit'), findsOneWidget);
        expect(find.text('Orders & Saga'), findsNothing);
        expect(find.text('Finance & Treasury'), findsNothing);
        expect(find.text('Human Resources'), findsNothing);
        expect(find.text('Fiscal & NF-e'), findsNothing);

        // The active body is CourierMobileScreen
        expect(find.byType(CourierMobileScreen), findsOneWidget);
      },
    );

    testWidgets('Elena Rostova (Finance) sees only Finance', (
      WidgetTester tester,
    ) async {
      final finance = UserSessionController.availableProfiles.firstWhere(
        (p) => p.role == AppRole.financeManager,
      );
      UserSessionController.instance.switchUser(finance);

      tester.view.physicalSize = const Size(1200, 800);
      tester.view.devicePixelRatio = 1.0;
      addTearDown(tester.view.resetPhysicalSize);

      await tester.pumpWidget(const MaterialApp(home: ResponsiveShell()));
      await tester.pump();
      await tester.pump(const Duration(milliseconds: 50));

      // Finance authorized modules present
      expect(find.text('Dashboard'), findsNothing);
      expect(find.text('Orders & Saga'), findsNothing);
      expect(find.text('Finance & Treasury'), findsOneWidget);
      expect(find.text('Fiscal & NF-e'), findsNothing);

      // Non-finance modules strictly hidden
      expect(find.text('Logistics Fleet'), findsNothing);
      expect(find.text('Human Resources'), findsNothing);
      expect(find.text('Courier Cockpit'), findsNothing);
    });
  });
}

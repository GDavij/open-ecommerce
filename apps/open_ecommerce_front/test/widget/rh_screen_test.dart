import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:open_ecommerce_front/domains/human_resources/data/human_resources_api.dart';
import 'package:open_ecommerce_front/features/rh/presentation/rh_screen.dart';

void main() {
  group('RhScreen Widget Tests', () {
    testWidgets('Renders RH Screen header, tabs, metric badges, and collaborators list', (tester) async {
      await tester.binding.setSurfaceSize(const Size(1280, 900));

      await tester.pumpWidget(
        MaterialApp(
          home: RhScreen(apiClient: HumanResourcesApi()),
        ),
      );

      await tester.pump();
      await tester.pump(const Duration(milliseconds: 300));

      // Header title and subtitle
      expect(find.text('Human Resources & Staff Operations'), findsOneWidget);
      expect(find.textContaining('CLT/PJ Collaborator Master'), findsOneWidget);

      // Metric Badges
      expect(find.text('TOTAL STAFF'), findsOneWidget);
      expect(find.text('DRIVERS ON-DUTY'), findsOneWidget);

      // Tab bar items
      expect(find.text('Collaborators Directory (0)'), findsOneWidget);
      expect(find.text('Contracts & Payroll Ledger'), findsOneWidget);
      expect(find.text('Fleet Driver Rosters & Shifts'), findsOneWidget);
      expect(find.byTooltip('Next tab'), findsOneWidget);

      // The directory comes from the HR module. This test has no API, so the list stays empty.
      expect(find.text('Gabriel Medina'), findsNothing);

      // Search bar present
      expect(find.byType(TextField), findsOneWidget);
    });

    testWidgets('Switches to Contracts & Payroll Ledger tab successfully', (tester) async {
      await tester.binding.setSurfaceSize(const Size(1280, 900));

      await tester.pumpWidget(
        MaterialApp(
          home: RhScreen(apiClient: HumanResourcesApi()),
        ),
      );

      await tester.pump();
      await tester.pump(const Duration(milliseconds: 300));

      // Tap on Contracts tab
      await tester.tap(find.text('Contracts & Payroll Ledger'));
      await tester.pumpAndSettle();

      expect(find.text('GROSS BASE PAYROLL'), findsOneWidget);
      expect(find.text('NET PAYROLL DISBURSED'), findsOneWidget);
      expect(find.text('Itemized Active Contracts Ledger'), findsOneWidget);
    });
  });
}

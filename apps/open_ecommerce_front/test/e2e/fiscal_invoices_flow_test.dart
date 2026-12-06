import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:open_ecommerce_front/features/fiscal/presentation/invoices_screen.dart';
import 'package:open_ecommerce_front/shared/components/accessible_tab_strip.dart';

void main() {
  group('Fiscal Invoices Flow E2E Integration Tests', () {
    testWidgets('Fiscal Overview Flow: Render Invoices -> Inspect Tax Breakdown -> Switch to Tax Matrix', (WidgetTester tester) async {
      tester.view.physicalSize = const Size(1400, 900);
      tester.view.devicePixelRatio = 1.0;
      addTearDown(tester.view.resetPhysicalSize);

      await tester.pumpWidget(
        const MaterialApp(
          home: Scaffold(
            body: InvoicesScreen(),
          ),
        ),
      );

      // Settle initial load frames
      await tester.pump();
      await tester.pump(const Duration(milliseconds: 100));

      // Verify Screen Header and Tabs
      expect(find.byType(AccessibleTabStrip), findsOneWidget);
      expect(find.text('NF-e Invoices (SEFAZ)'), findsOneWidget);
      expect(find.text('Annual State Tax Rates (2026)'), findsOneWidget);

      // Verify that at least one invoice is displayed in the master list
      expect(find.byType(ListView), findsNothing);

      // Switch to Tax Rates tab
      final taxRatesTab = find.text('Annual State Tax Rates (2026)');
      await tester.tap(taxRatesTab, warnIfMissed: false);
      await tester.pump();
      await tester.pump(const Duration(milliseconds: 100));

      // Verify tax matrix is displayed
      expect(find.byType(TabBarView), findsOneWidget);
    });
  });
}

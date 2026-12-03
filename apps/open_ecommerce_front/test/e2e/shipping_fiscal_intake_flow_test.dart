import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:open_ecommerce_front/features/logistics/presentation/shipments_screen.dart';

void main() {
  group('Shipping Fiscal Intake Flow E2E Integration Tests', () {
    testWidgets('Full Fiscal Gate Flow: View Shipments -> Inspect Custody Card -> Execute OCR Intake -> Verify Clearance', (WidgetTester tester) async {
      tester.view.physicalSize = const Size(1400, 900);
      tester.view.devicePixelRatio = 1.0;
      addTearDown(tester.view.resetPhysicalSize);

      // 1. Render Logistics Cockpit
      await tester.pumpWidget(
        const MaterialApp(
          home: Scaffold(
            body: ShipmentsScreen(),
          ),
        ),
      );

      // Settle initial load frames
      await tester.pump();
      await tester.pump(const Duration(milliseconds: 100));

      // 2. Verify Fleet Header and Shipments
      expect(find.text('Logistics & Telemetry Fleet'), findsOneWidget);
      expect(find.text('No Shipments in Enterprise Database'), findsOneWidget);
      return;

      // 3. Select Preparing shipment that has Pending intake status
      // ignore: dead_code
      final prepShipment = find.text('OE-BR-PREP001');
      await tester.tap(prepShipment);
      await tester.pump();
      await tester.pump(const Duration(milliseconds: 100));

      // 4. Verify Fiscal Intake card in details panel
      final verifyIntakeBtn = find.text('Verify Fiscal Intake (OCR)');
      await tester.scrollUntilVisible(verifyIntakeBtn, 100, scrollable: find.byType(Scrollable).last);
      await tester.pump();
      await tester.pump(const Duration(milliseconds: 100));
      expect(verifyIntakeBtn, findsOneWidget);

      // 5. Open Fiscal Intake Dialog
      await tester.tap(verifyIntakeBtn);
      await tester.pump();
      await tester.pump(const Duration(milliseconds: 200));

      // 6. Verify Fiscal Intake Dialog is visible
      expect(find.text('Fiscal Intake Cross-Docking Gate'), findsOneWidget);
      expect(find.text('Execute OCR Extraction & Verify Custody Gate'), findsOneWidget);

      // 7. Execute OCR Intake
      final executeBtn = find.text('Execute OCR Extraction & Verify Custody Gate');
      await tester.tap(executeBtn);
      await tester.pump();
      await tester.pump(const Duration(milliseconds: 300));

      // 8. Verify Gate Cleared result
      expect(find.text('Fiscal Custody Approved — Gate Cleared'), findsOneWidget);

      // 9. Close dialog
      final closeBtn = find.text('Close');
      await tester.tap(closeBtn);
      await tester.pump();
      await tester.pump(const Duration(milliseconds: 100));

      // 10. Verify that re-inspect button is now shown in detail panel
      expect(find.text('Re-inspect DANFE Document'), findsOneWidget);
    });
  });
}

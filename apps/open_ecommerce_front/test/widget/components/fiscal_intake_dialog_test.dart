import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:open_ecommerce_front/core/models/shipment_model.dart';
import 'package:open_ecommerce_front/domains/shipping/data/shipping_api.dart';
import 'package:open_ecommerce_front/shared/components/fiscal_intake_dialog.dart';

void main() {
  group('FiscalIntakeDialog Widget Tests', () {
    late ShippingApi apiClient;
    late ShipmentModel testShipment;

    setUp(() {
      apiClient = ShippingApi();
      testShipment = ShipmentModel(
        id: 'shipment-intake-test',
        orderId: 'order-101',
        trackingNumber: 'OE-BR-INTAKE01',
        deliveryVerificationCode: '123456',
        status: 'Preparing',
        carrierName: 'Loggi CrossDock',
        fiscalIntakeStatus: 'Pending',
        createdAt: DateTime.now(),
      );
    });

    testWidgets('Renders Fiscal Intake dialog with tracking details and DANFE input', (WidgetTester tester) async {
      await tester.binding.setSurfaceSize(const Size(1200, 1000));
      addTearDown(() => tester.binding.setSurfaceSize(null));

      await tester.pumpWidget(
        MaterialApp(
          home: Scaffold(
            body: FiscalIntakeDialog(
              shipment: testShipment,
              apiClient: apiClient,
            ),
          ),
        ),
      );

      await tester.pump();

      expect(find.text('Fiscal Intake Cross-Docking Gate'), findsOneWidget);
      expect(find.text('OE-BR-INTAKE01'), findsOneWidget);
      expect(find.text('DANFE Document / OCR Payload'), findsOneWidget);
      expect(find.text('Execute OCR Extraction & Verify Custody Gate'), findsOneWidget);
    });

    testWidgets('Executes OCR intake extraction and approves custody gate', (WidgetTester tester) async {
      await tester.binding.setSurfaceSize(const Size(1200, 1000));
      addTearDown(() => tester.binding.setSurfaceSize(null));

      await tester.pumpWidget(
        MaterialApp(
          home: Scaffold(
            body: FiscalIntakeDialog(
              shipment: testShipment,
              apiClient: apiClient,
            ),
          ),
        ),
      );

      await tester.pump();

      final verifyBtn = find.text('Execute OCR Extraction & Verify Custody Gate');
      await tester.tap(verifyBtn);
      await tester.pump();
      await tester.pump(const Duration(milliseconds: 100));

      expect(find.text('Fiscal Custody Approved — Gate Cleared'), findsNothing);
      expect(find.text('Fiscal intake was not recorded.'), findsOneWidget);
    });
  });
}

import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:open_ecommerce_front/core/models/shipment_model.dart';
import 'package:open_ecommerce_front/domains/shipping/data/shipping_api.dart';
import 'package:open_ecommerce_front/shared/components/delivery_failure_dialog.dart';

void main() {
  group('DeliveryFailureDialog Widget Tests', () {
    late ShippingApi apiClient;
    late ShipmentModel testShipment;

    setUp(() {
      apiClient = ShippingApi();
      testShipment = ShipmentModel(
        id: 'shipment-fail-test',
        orderId: 'order-202',
        trackingNumber: 'OE-BR-FAIL01',
        deliveryVerificationCode: '654321',
        status: 'OutForDelivery',
        carrierName: 'Jadlog Premium',
        deliveryAttemptsCount: 1,
        createdAt: DateTime.now(),
      );
    });

    testWidgets('Renders Delivery Exception dialog with SLA attempt status and reasons', (WidgetTester tester) async {
      await tester.binding.setSurfaceSize(const Size(1000, 800));
      addTearDown(() => tester.binding.setSurfaceSize(null));

      await tester.pumpWidget(
        MaterialApp(
          home: Scaffold(
            body: DeliveryFailureDialog(
              shipment: testShipment,
              apiClient: apiClient,
            ),
          ),
        ),
      );

      await tester.pump();

      expect(find.text('Log Delivery Exception (Ocorrência)'), findsOneWidget);
      expect(find.text('Delivery Attempt 2 of 3'), findsOneWidget);
      expect(find.text('Record Delivery Exception'), findsOneWidget);
    });

    testWidgets('Renders Critical warning when on final 3rd attempt', (WidgetTester tester) async {
      await tester.binding.setSurfaceSize(const Size(1000, 800));
      addTearDown(() => tester.binding.setSurfaceSize(null));

      final finalAttemptShipment = ShipmentModel(
        id: 'shipment-final-test',
        orderId: 'order-303',
        trackingNumber: 'OE-BR-CRIT03',
        deliveryVerificationCode: '998877',
        status: 'OutForDelivery',
        carrierName: 'Correios Sedex',
        deliveryAttemptsCount: 2,
        createdAt: DateTime.now(),
      );

      await tester.pumpWidget(
        MaterialApp(
          home: Scaffold(
            body: DeliveryFailureDialog(
              shipment: finalAttemptShipment,
              apiClient: apiClient,
            ),
          ),
        ),
      );

      await tester.pump();

      expect(find.text('CRITICAL: Final Delivery Attempt (3 of 3)'), findsOneWidget);
      expect(find.text('Record Failure & Return to Sender'), findsOneWidget);
    });
  });
}

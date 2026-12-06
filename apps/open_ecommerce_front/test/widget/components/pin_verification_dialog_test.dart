import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:open_ecommerce_front/core/models/shipment_model.dart';
import 'package:open_ecommerce_front/shared/components/pin_verification_dialog.dart';

void main() {
  group('PinVerificationDialog Widget Tests', () {
    late ShipmentModel testShipment;

    setUp(() {
      testShipment = ShipmentModel(
        id: 'shipment-abc',
        orderId: 'order-123',
        trackingNumber: 'OE-BR-112233',
        deliveryVerificationCode: '123456',
        status: 'OutForDelivery',
        carrierName: 'FastCourier',
        createdAt: DateTime.now(),
      );
    });

    testWidgets('Shows error when user enters less than 6 digits', (WidgetTester tester) async {
      await tester.pumpWidget(
        MaterialApp(
          home: Scaffold(
            body: PinVerificationDialog(
              shipment: testShipment,
              onDelivered: () {},
            ),
          ),
        ),
      );

      expect(find.text('Delivery Handover PIN'), findsOneWidget);

      // Enter short PIN (3 digits)
      final pinField = find.byType(TextField).first;
      await tester.enterText(pinField, '123');

      // Tap confirm button
      final confirmButton = find.text('Confirm Delivery');
      await tester.tap(confirmButton);
      await tester.pump();

      expect(find.text('Please enter all 6 digits of the client PIN.'), findsOneWidget);
    });

    testWidgets('Does not complete delivery when the API is unreachable', (WidgetTester tester) async {
      bool deliveredCalled = false;

      await tester.pumpWidget(
        MaterialApp(
          home: Scaffold(
            body: PinVerificationDialog(
              shipment: testShipment,
              onDelivered: () {
                deliveredCalled = true;
              },
            ),
          ),
        ),
      );

      // Enter valid 6 digits
      final pinField = find.byType(TextField).first;
      await tester.enterText(pinField, '123456');

      // Tap confirm
      final confirmButton = find.text('Confirm Delivery');
      await tester.tap(confirmButton);
      await tester.pump();
      await tester.pump(const Duration(milliseconds: 100));

      expect(deliveredCalled, isFalse);
    });
  });
}

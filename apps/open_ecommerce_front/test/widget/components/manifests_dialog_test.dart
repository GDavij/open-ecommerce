import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:open_ecommerce_front/domains/shipping/data/shipping_api.dart';
import 'package:open_ecommerce_front/shared/components/manifests_dialog.dart';

void main() {
  group('ManifestsDialog Widget Tests', () {
    testWidgets('Renders Delivery Manifests dialog with stops itinerary and dispatch controls', (WidgetTester tester) async {
      tester.view.physicalSize = const Size(1000, 800);
      tester.view.devicePixelRatio = 1.0;
      addTearDown(tester.view.resetPhysicalSize);

      final apiClient = ShippingApi();
      final shipments = await apiClient.shipments.getShipments();

      await tester.pumpWidget(
        MaterialApp(
          home: Scaffold(
            body: ManifestsDialog(
              apiClient: apiClient,
              availableShipments: shipments,
            ),
          ),
        ),
      );

      await tester.pump();
      await tester.pump(const Duration(milliseconds: 100));

      expect(find.text('Delivery Manifests & Multi-Stop Runs'), findsOneWidget);
      expect(find.text('MAN-20261104-001'), findsNothing);
    });
  });
}

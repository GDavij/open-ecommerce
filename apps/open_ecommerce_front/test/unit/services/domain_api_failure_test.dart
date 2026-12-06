import 'package:flutter_test/flutter_test.dart';
import 'package:open_ecommerce_front/core/network/api_transport.dart';
import 'package:open_ecommerce_front/domains/shipping/data/shipping_api.dart';
import 'package:open_ecommerce_front/domains/invoicing/data/invoicing_api.dart';

void main() {
  group('Domain API failure behaviour', () {
    late ApiTransport transport;
    late ShippingApi shipping;
    late InvoicingApi invoicing;

    setUp(() {
      transport = ApiTransport(baseUrl: 'http://non-existent-api:9999');
      shipping = ShippingApi(transport: transport);
      invoicing = InvoicingApi(transport: transport);
    });

    test('getShipments stays empty when the API is unreachable', () async {
      final shipments = await shipping.shipments.getShipments();
      expect(shipments, isEmpty);
    });

    test(
      'getShipmentTracking returns null when the API is unreachable',
      () async {
        final shipment = await shipping.shipments.getShipmentTracking(
          'OE-BR-9B3E2F41',
        );
        expect(shipment, isNull);
      },
    );

    test(
      'verifyAndDeliver does not report delivery when the API is unreachable',
      () async {
        final success = await shipping.shipments.verifyAndDeliver(
          'shipment-123',
          '123456',
          'Delivered to reception',
        );
        expect(success, isFalse);

        final failed = await shipping.shipments.verifyAndDeliver(
          'shipment-123',
          '12',
          'Invalid PIN length',
        );
        expect(failed, isFalse);
      },
    );

    test('getInvoices stays empty when the API is unreachable', () async {
      final invoices = await invoicing.invoices.getInvoices();
      expect(invoices, isEmpty);
    });

    test('getTaxRates stays empty when the API is unreachable', () async {
      final rates = await invoicing.taxRates.getTaxRates(year: 2026);
      expect(rates, isEmpty);
    });
  });
}

import 'package:flutter_test/flutter_test.dart';
import 'package:open_ecommerce_front/core/models/invoice_model.dart';

void main() {
  group('InvoiceModel Unit Tests', () {
    final validJson = {
      'id': 'inv-1001',
      'orderId': 'ord-555',
      'series': 1,
      'invoiceNumber': 4200,
      'accessKey': '35261100000000000000550010000042001000000001',
      'sefazProtocol': '135260000000001',
      'status': 'Authorized',
      'totalAmount': 1500.00,
      'totalTaxAmount': 270.00,
      'originState': 'SP',
      'destinationState': 'RJ',
      'customerTaxId': '123.456.789-00',
      'customerName': 'Empresa Exemplo Ltda',
      'issuedAt': '2026-11-04T10:00:00.000Z',
      'authorizedAt': '2026-11-04T10:05:00.000Z',
      'taxBreakdown': {
        'icmsTotal': 180.00,
        'pisTotal': 24.75,
        'cofinsTotal': 114.00,
        'difalTotal': 30.00,
        'totalTaxes': 348.75,
        'effectiveRate': 0.18,
      },
      'items': [
        {
          'id': 'item-001',
          'productName': 'Enterprise Server Unit',
          'ncm': '8471.50.10',
          'quantity': 2,
          'unitPrice': 750.00,
          'totalPrice': 1500.00,
          'icmsRate': 0.18,
        }
      ]
    };

    test('fromJson deserializes complete fiscal invoice model', () {
      final invoice = InvoiceModel.fromJson(validJson);

      expect(invoice.id, equals('inv-1001'));
      expect(invoice.orderId, equals('ord-555'));
      expect(invoice.series, equals(1));
      expect(invoice.invoiceNumber, equals(4200));
      expect(invoice.number, equals(4200));
      expect(invoice.accessKey, equals('35261100000000000000550010000042001000000001'));
      expect(invoice.sefazProtocol, equals('135260000000001'));
      expect(invoice.status, equals('Authorized'));
      expect(invoice.totalAmount, equals(1500.00));
      expect(invoice.originState, equals('SP'));
      expect(invoice.destinationState, equals('RJ'));
      expect(invoice.recipientName, equals('Empresa Exemplo Ltda'));
      expect(invoice.recipientTaxId, equals('123.456.789-00'));
      expect(invoice.items.length, equals(1));
      expect(invoice.items.first.productName, equals('Enterprise Server Unit'));
      expect(invoice.items.first.ncm, equals('8471.50.10'));
      expect(invoice.items.first.cfop, equals('5102'));
    });

    test('TaxBreakdownModel parses ICMS, PIS, COFINS and DIFAL correctly', () {
      final breakdown = TaxBreakdownModel.fromJson(validJson['taxBreakdown'] as Map<String, dynamic>);

      expect(breakdown.icmsTotal, equals(180.00));
      expect(breakdown.icmsAmount, equals(180.00));
      expect(breakdown.pisTotal, equals(24.75));
      expect(breakdown.pisAmount, equals(24.75));
      expect(breakdown.cofinsTotal, equals(114.00));
      expect(breakdown.difalTotal, equals(30.00));
      expect(breakdown.totalTaxes, equals(348.75));
      expect(breakdown.effectiveRate, equals(0.18));
      expect(breakdown.icmsRate, equals(0.18));
    });

    test('InvoiceItemModel fallback getters format SKU and description', () {
      final item = InvoiceItemModel(
        id: '1234567890abcdef',
        productName: 'Cloud Telemetry Node',
        ncm: '8517.62.94',
        quantity: 5,
        unitPrice: 100.0,
        totalPrice: 500.0,
        icmsRate: 0.12,
      );

      expect(item.description, equals('Cloud Telemetry Node'));
      expect(item.sku, equals('12345678')); // 8 chars substring
      expect(item.cfop, equals('5102'));
    });
  });
}

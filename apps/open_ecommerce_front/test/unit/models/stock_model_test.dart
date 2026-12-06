import 'package:flutter_test/flutter_test.dart';
import 'package:open_ecommerce_front/core/models/stock_model.dart';

void main() {
  group('StockProductModel Unit Tests', () {
    test('fromJson deserializes complete product payload correctly', () {
      final json = {
        'id': 'prod-001',
        'name': 'MacBook Pro M3 Max 36GB Space Black',
        'description': '16-inch Liquid Retina XDR',
        'sku': 'MBP-M3-36G-BLK',
        'ean': '7891000000018',
        'price': 22890.00,
        'stockUnitCount': 42,
        'reservedUnitCount': 2,
        'availableStock': 40,
        'brand': 'Apple Inc.',
        'supplier': 'Zebra Latin America',
      };

      final model = StockProductModel.fromJson(json);

      expect(model.id, equals('prod-001'));
      expect(model.name, equals('MacBook Pro M3 Max 36GB Space Black'));
      expect(model.sku, equals('MBP-M3-36G-BLK'));
      expect(model.ean, equals('7891000000018'));
      expect(model.price, equals(22890.00));
      expect(model.stockUnitCount, equals(42));
      expect(model.reservedUnitCount, equals(2));
      expect(model.availableStock, equals(40));
      expect(model.brand, equals('Apple Inc.'));
      expect(model.supplier, equals('Zebra Latin America'));
    });

    test('toJson serializes correctly', () {
      const model = StockProductModel(
        id: 'prod-002',
        name: 'Zebra TC52x Scanner',
        ean: '7891000000025',
        price: 4200.0,
        stockUnitCount: 150,
        reservedUnitCount: 8,
        availableStock: 142,
        brand: 'Zebra Technologies',
      );

      final json = model.toJson();
      expect(json['id'], equals('prod-002'));
      expect(json['name'], equals('Zebra TC52x Scanner'));
      expect(json['brand'], equals('Zebra Technologies'));
      expect(json['availableStock'], equals(142));
    });
  });

  group('StockCatalogSummaryModel Unit Tests', () {
    test('fromJson deserializes catalog summary with aggregations', () {
      final json = {
        'products': [
          {
            'id': 'p1',
            'name': 'Item A',
            'ean': '111',
            'price': 100.0,
            'stockUnitCount': 50,
            'reservedUnitCount': 5,
            'availableStock': 45,
            'brand': 'Brand A',
          },
        ],
        'restockOrders': [
          {
            'id': 'ro-1',
            'status': 'ApprovedForFulfillment',
            'totalExpectedCost': 5000.0,
            'createdAt': '2026-11-06T10:00:00Z',
            'itemsCount': 2,
          },
        ],
        'totalInventoryUnits': 50,
        'totalReservedUnits': 5,
        'totalAvailableUnits': 45,
        'totalCatalogValueBrl': 5000.0,
      };

      final summary = StockCatalogSummaryModel.fromJson(json);

      expect(summary.products.length, equals(1));
      expect(summary.restockOrders.length, equals(1));
      expect(summary.totalInventoryUnits, equals(50));
      expect(summary.totalReservedUnits, equals(5));
      expect(summary.totalAvailableUnits, equals(45));
      expect(summary.totalCatalogValueBrl, equals(5000.0));
      expect(summary.restockOrders.first.status, equals('ApprovedForFulfillment'));
    });
  });
}

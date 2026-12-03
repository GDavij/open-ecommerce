import 'package:flutter_test/flutter_test.dart';
import 'package:open_ecommerce_front/core/models/order_model.dart';
import 'package:open_ecommerce_front/core/models/finance_model.dart';

void main() {
  group('Order & Finance Models Unit Tests', () {
    test('OrderModel deserializes and computes VIP status', () {
      final json = {
        'id': 'ord-123',
        'orderNumber': 'OE-ORD-12345',
        'customerName': 'Carlos Alberto',
        'customerEmail': 'carlos@test.com',
        'totalAmount': 15000.0,
        'status': 'STOCK_RESERVED',
        'items': [
          {
            'id': 'it-1',
            'sku': 'SKU-TEST',
            'productName': 'Test Server',
            'unitPrice': 15000.0,
            'quantity': 1,
            'totalPrice': 15000.0,
          }
        ],
      };

      final order = OrderModel.fromJson(json);
      expect(order.orderNumber, 'OE-ORD-12345');
      expect(order.isVip, isTrue); // totalAmount >= 10000
      expect(order.sagaStep, SagaStep.stockReserved);
      expect(order.items.length, 1);
      expect(order.items.first.sku, 'SKU-TEST');
    });

    test('DepartmentBudgetModel calculates utilization ratio correctly', () {
      final budget = DepartmentBudgetModel.fromJson({
        'sector': 'StockProcurement',
        'allocatedAmount': 100000.0,
        'committedAmount': 20000.0,
        'spentAmount': 60000.0,
        'remainingAmount': 20000.0,
      });

      expect(budget.utilizationRatio, 0.8);
      expect(budget.remainingAmount, 20000.0);
    });

    test('RestockOrderSummaryModel status flags evaluate properly', () {
      final pending = RestockOrderSummaryModel.fromJson({
        'id': 'ro-1',
        'status': 'PENDING_AUTHORIZATION',
      });
      expect(pending.isPending, isTrue);
      expect(pending.isApproved, isFalse);

      final approved = RestockOrderSummaryModel.fromJson({
        'id': 'ro-2',
        'status': 'AUTHORIZED',
      });
      expect(approved.isApproved, isTrue);
      expect(approved.isPending, isFalse);
    });
  });
}

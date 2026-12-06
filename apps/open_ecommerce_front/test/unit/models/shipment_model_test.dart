import 'package:flutter_test/flutter_test.dart';
import 'package:open_ecommerce_front/core/models/shipment_model.dart';

void main() {
  group('ShipmentModel Unit Tests', () {
    final validJson = {
      'id': 'shipment-123',
      'orderId': 'order-456',
      'trackingNumber': 'OE-BR-998877',
      'deliveryVerificationCode': '842915',
      'status': 'OutForDelivery',
      'carrierName': 'Loggi Express',
      'courierId': 'courier-01',
      'estimatedDeliveryTime': '2026-11-04T18:00:00.000Z',
      'deliveredAt': null,
      'createdAt': '2026-11-04T08:00:00.000Z',
      'routeHistory': [
        {
          'id': 'wp-1',
          'latitude': -23.55052,
          'longitude': -46.633308,
          'speed': 42.5,
          'heading': 180.0,
          'recordedAt': '2026-11-04T10:30:00.000Z',
        }
      ]
    };

    test('fromJson deserializes complete payload correctly', () {
      final shipment = ShipmentModel.fromJson(validJson);

      expect(shipment.id, equals('shipment-123'));
      expect(shipment.orderId, equals('order-456'));
      expect(shipment.trackingNumber, equals('OE-BR-998877'));
      expect(shipment.deliveryVerificationCode, equals('842915'));
      expect(shipment.status, equals('OutForDelivery'));
      expect(shipment.carrierName, equals('Loggi Express'));
      expect(shipment.courierId, equals('courier-01'));
      expect(shipment.fiscalIntakeStatus, equals('Pending'));
      expect(shipment.deliveryAttemptsCount, equals(0));
      expect(shipment.routeHistory.length, equals(1));
      expect(shipment.routeHistory.first.latitude, equals(-23.55052));
      expect(shipment.routeHistory.first.speed, equals(42.5));
    });

    test('fromJson handles empty and null fields with safe defaults', () {
      final minimalJson = <String, dynamic>{};
      final shipment = ShipmentModel.fromJson(minimalJson);

      expect(shipment.id, isEmpty);
      expect(shipment.status, equals('Preparing'));
      expect(shipment.carrierName, isEmpty);
      expect(shipment.routeHistory, isEmpty);
      expect(shipment.deliveredAt, isNull);
    });

    test('WaypointModel parses coordinates and calculates numeric types', () {
      final waypointJson = {
        'id': 'wp-99',
        'latitude': -25.4284,
        'longitude': -49.2733,
        'speed': 60,
        'heading': 90,
        'recordedAt': '2026-11-04T12:00:00.000Z',
      };

      final wp = WaypointModel.fromJson(waypointJson);
      expect(wp.id, equals('wp-99'));
      expect(wp.latitude, equals(-25.4284));
      expect(wp.longitude, equals(-49.2733));
      expect(wp.speed, equals(60.0));
      expect(wp.heading, equals(90.0));
    });
  });
}

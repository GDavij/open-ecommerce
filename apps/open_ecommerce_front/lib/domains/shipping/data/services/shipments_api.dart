import 'dart:convert';

import 'package:open_ecommerce_front/core/network/api_service.dart';
import 'package:open_ecommerce_front/core/models/shipment_model.dart';
import 'package:open_ecommerce_front/core/models/fiscal_intake_model.dart';

class ShipmentsApi extends ApiService {
  ShipmentsApi({super.transport});

  Future<List<ShipmentModel>> getShipments() async {
    try {
      final response = await transport.get(
        Uri.parse('$baseUrl/api/shipping/v1/Shipments'),
      );
      if (response.statusCode == 200) {
        final List<dynamic> list = jsonDecode(response.body);
        return list
            .map((e) => ShipmentModel.fromJson(e as Map<String, dynamic>))
            .toList();
      }
    } catch (_) {}
    return [];
  }

  Future<bool> recordWaypoint({
    required String shipmentId,
    required double latitude,
    required double longitude,
    double? speed,
    double? heading,
  }) async {
    try {
      final response = await transport.post(
        Uri.parse('$baseUrl/api/shipping/v1/Shipments/$shipmentId/waypoints'),
        headers: {'Content-Type': 'application/json'},
        body: jsonEncode({
          'shipmentId': shipmentId,
          'latitude': latitude,
          'longitude': longitude,
          'speed': speed,
          'heading': heading,
        }),
      );
      return response.statusCode == 200;
    } catch (_) {
      return false;
    }
  }

  Future<ShipmentModel?> getShipmentTracking(String trackingNumber) async {
    try {
      final response = await transport.get(
        Uri.parse('$baseUrl/api/shipping/v1/Shipments/$trackingNumber'),
      );
      if (response.statusCode == 200) {
        return ShipmentModel.fromJson(jsonDecode(response.body));
      }
    } catch (_) {}
    return null;
  }

  Future<bool> verifyAndDeliver(
    String shipmentId,
    String verificationPin,
    String? notes,
  ) async {
    if (verificationPin.length != 6) return false;
    try {
      final response = await transport.post(
        Uri.parse('$baseUrl/api/shipping/v1/Shipments/$shipmentId/deliver'),
        headers: {'Content-Type': 'application/json'},
        body: jsonEncode({
          'shipmentId': shipmentId,
          'verificationCode': verificationPin,
          'deliveryNotes': notes,
        }),
      );
      if (response.statusCode == 200) {
        return true;
      }
    } catch (_) {}
    return false;
  }

  Future<FiscalIntakeResultModel?> verifyShipmentFiscalIntake(
    String shipmentId,
    String danfeDocumentContent, {
    String providerName = 'AwsTextract',
  }) async {
    try {
      final response = await transport.post(
        Uri.parse(
          '$baseUrl/api/shipping/v1/Shipments/$shipmentId/fiscal-intake',
        ),
        headers: {'Content-Type': 'application/json'},
        body: jsonEncode({
          'shipmentId': shipmentId,
          'danfeDocumentContent': danfeDocumentContent,
          'providerName': providerName,
        }),
      );
      if (response.statusCode == 200) {
        return FiscalIntakeResultModel.fromJson(jsonDecode(response.body));
      }
    } catch (_) {}
    return null;
  }

  Future<ShipmentModel?> recordDeliveryFailure(
    String shipmentId,
    String reason,
    String? notes,
  ) async {
    try {
      final response = await transport.post(
        Uri.parse('$baseUrl/api/shipping/v1/Shipments/$shipmentId/failure'),
        headers: {'Content-Type': 'application/json'},
        body: jsonEncode({
          'shipmentId': shipmentId,
          'reason': reason,
          'notes': notes,
        }),
      );
      if (response.statusCode == 200) {
        return ShipmentModel.fromJson(jsonDecode(response.body));
      }
    } catch (_) {}
    return null;
  }
}

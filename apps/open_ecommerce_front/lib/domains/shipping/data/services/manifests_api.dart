import 'dart:convert';

import 'package:open_ecommerce_front/core/network/api_service.dart';
import 'package:open_ecommerce_front/core/models/manifest_model.dart';

class ManifestsApi extends ApiService {
  ManifestsApi({super.transport});

  Future<List<DeliveryManifestModel>> getDeliveryManifests({
    String? courierId,
    String? status,
  }) async {
    try {
      final queryParams = <String, String>{};
      if (courierId != null) queryParams['courierId'] = courierId;
      if (status != null) queryParams['status'] = status;

      final uri = Uri.parse(
        '$baseUrl/api/shipping/v1/Manifests',
      ).replace(queryParameters: queryParams.isNotEmpty ? queryParams : null);
      final response = await transport.get(uri);
      if (response.statusCode == 200) {
        final List<dynamic> list = jsonDecode(response.body);
        return list
            .map(
              (e) => DeliveryManifestModel.fromJson(e as Map<String, dynamic>),
            )
            .toList();
      }
    } catch (_) {}
    return [];
  }

  Future<DeliveryManifestModel?> getDeliveryManifest(String id) async {
    try {
      final response = await transport.get(
        Uri.parse('$baseUrl/api/shipping/v1/Manifests/$id'),
      );
      if (response.statusCode == 200) {
        return DeliveryManifestModel.fromJson(jsonDecode(response.body));
      }
    } catch (_) {}
    return null;
  }

  Future<DeliveryManifestModel?> createDeliveryManifest({
    required String courierId,
    required List<String> shipmentIds,
    String? notes,
  }) async {
    try {
      final response = await transport.post(
        Uri.parse('$baseUrl/api/shipping/v1/Manifests'),
        headers: {'Content-Type': 'application/json'},
        body: jsonEncode({
          'courierId': courierId,
          'shipmentIds': shipmentIds,
          'notes': notes,
        }),
      );
      if (response.statusCode == 201 || response.statusCode == 200) {
        return DeliveryManifestModel.fromJson(jsonDecode(response.body));
      }
    } catch (_) {}
    return null;
  }

  Future<DeliveryManifestModel?> dispatchDeliveryManifest(String id) async {
    try {
      final response = await transport.post(
        Uri.parse('$baseUrl/api/shipping/v1/Manifests/$id/dispatch'),
      );
      if (response.statusCode == 200) {
        return DeliveryManifestModel.fromJson(jsonDecode(response.body));
      }
    } catch (_) {}
    return null;
  }

  Future<DeliveryManifestModel?> completeManifestStop(
    String manifestId,
    String shipmentId,
  ) async {
    try {
      final response = await transport.post(
        Uri.parse(
          '$baseUrl/api/shipping/v1/Manifests/$manifestId/stops/$shipmentId/complete',
        ),
      );
      if (response.statusCode == 200) {
        return DeliveryManifestModel.fromJson(jsonDecode(response.body));
      }
    } catch (_) {}
    return null;
  }
}

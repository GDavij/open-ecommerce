import 'dart:convert';

import 'package:open_ecommerce_front/core/network/api_service.dart';
import 'package:open_ecommerce_front/core/models/logistics_hub_model.dart';

class LogisticsHubsApi extends ApiService {
  LogisticsHubsApi({super.transport});

  Future<List<LogisticsHubModel>> getLogisticsHubs({
    String? type,
    String? status,
  }) async {
    try {
      final queryParams = <String, String>{};
      if (type != null) queryParams['type'] = type;
      if (status != null) queryParams['status'] = status;
      final uri = Uri.parse('$baseUrl/api/shipping/v1/Hubs')
          .replace(queryParameters: queryParams.isEmpty ? null : queryParams);
      final response = await transport.get(uri);
      if (response.statusCode == 200) {
        final List<dynamic> list = jsonDecode(response.body);
        return list
            .map((e) => LogisticsHubModel.fromJson(e as Map<String, dynamic>))
            .toList();
      }
    } catch (_) {}
    return [];
  }

  Future<LogisticsHubModel?> createLogisticsHub(
    Map<String, dynamic> data,
  ) async {
    try {
      final response = await transport.post(
        Uri.parse('$baseUrl/api/shipping/v1/Hubs'),
        headers: {'Content-Type': 'application/json'},
        body: jsonEncode(data),
      );
      if (response.statusCode == 201 || response.statusCode == 200) {
        return LogisticsHubModel.fromJson(jsonDecode(response.body));
      }
    } catch (_) {}
    return null;
  }

  Future<LogisticsHubModel?> updateLogisticsHubMetrics(
    String id,
    Map<String, dynamic> metrics,
  ) async {
    try {
      final response = await transport.put(
        Uri.parse('$baseUrl/api/shipping/v1/Hubs/$id'),
        headers: {'Content-Type': 'application/json'},
        body: jsonEncode(metrics),
      );
      if (response.statusCode == 200) {
        return LogisticsHubModel.fromJson(jsonDecode(response.body));
      }
    } catch (_) {}
    return null;
  }

  Future<Map<String, dynamic>?> dispatchDroneFromHub(String id) async {
    try {
      final response = await transport.post(
        Uri.parse('$baseUrl/api/shipping/v1/Hubs/$id/dispatch-drone'),
      );
      if (response.statusCode == 200) {
        return jsonDecode(response.body) as Map<String, dynamic>;
      }
    } catch (_) {}
    return null;
  }
}

import 'dart:convert';

import 'package:open_ecommerce_front/core/network/api_service.dart';
import 'package:open_ecommerce_front/core/models/saas_models.dart';

class WebhooksApi extends ApiService {
  WebhooksApi({super.transport});

  Future<List<WebhookEndpointModel>> getWebhooks() async {
    try {
      final res = await transport.get(
        Uri.parse('$baseUrl/api/developer/v1/Webhooks'),
      );
      if (res.statusCode == 200) {
        final List<dynamic> list = jsonDecode(res.body);
        return list
            .map(
              (e) => WebhookEndpointModel.fromJson(e as Map<String, dynamic>),
            )
            .toList();
      }
    } catch (_) {}
    return [];
  }

  Future<WebhookEndpointModel?> createWebhook(
    String url,
    List<String> events,
  ) async {
    try {
      final res = await transport.post(
        Uri.parse('$baseUrl/api/developer/v1/Webhooks'),
        headers: {'Content-Type': 'application/json'},
        body: jsonEncode({'url': url, 'events': events}),
      );
      if (res.statusCode == 200) {
        return WebhookEndpointModel.fromJson(jsonDecode(res.body));
      }
    } catch (_) {}
    return null;
  }

  Future<bool> deleteWebhook(String id) async {
    try {
      final res = await transport.delete(
        Uri.parse('$baseUrl/api/developer/v1/Webhooks/$id'),
      );
      return res.statusCode == 200;
    } catch (_) {
      return false;
    }
  }

  Future<WebhookDeliveryLogModel?> testWebhook(String id, String event) async {
    try {
      final res = await transport.post(
        Uri.parse('$baseUrl/api/developer/v1/Webhooks/$id/test'),
        headers: {'Content-Type': 'application/json'},
        body: jsonEncode({'event': event}),
      );
      if (res.statusCode == 200) {
        return WebhookDeliveryLogModel.fromJson(jsonDecode(res.body));
      }
    } catch (_) {}
    return null;
  }

  Future<List<WebhookDeliveryLogModel>> getWebhookDeliveryLogs(
    String id,
  ) async {
    try {
      final res = await transport.get(
        Uri.parse('$baseUrl/api/developer/v1/Webhooks/$id/deliveries'),
      );
      if (res.statusCode == 200) {
        final List<dynamic> list = jsonDecode(res.body);
        return list
            .map(
              (e) =>
                  WebhookDeliveryLogModel.fromJson(e as Map<String, dynamic>),
            )
            .toList();
      }
    } catch (_) {}
    return [];
  }
}

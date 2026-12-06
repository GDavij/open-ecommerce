import 'dart:convert';

import 'package:open_ecommerce_front/core/network/api_service.dart';

class DeviceSubscriptionsApi extends ApiService {
  DeviceSubscriptionsApi({super.transport});

  Future<String?> vapidPublicKey() async {
    try {
      final response = await transport.get(
        Uri.parse(
          '$baseUrl/api/shipping/v1/device-subscriptions/vapid-public-key',
        ),
      );
      if (response.statusCode != 200) return null;
      final body = jsonDecode(response.body);
      if (body is Map<String, dynamic>) return body['publicKey'] as String?;
    } catch (_) {}
    return null;
  }

  Future<bool> registerDeviceSubscription({
    required String endpoint,
    required String p256dh,
    required String auth,
    required String trackingNumber,
  }) async {
    try {
      final response = await transport.post(
        Uri.parse('$baseUrl/api/shipping/v1/device-subscriptions'),
        headers: {'Content-Type': 'application/json'},
        body: jsonEncode({
          'endpoint': endpoint,
          'p256dh': p256dh,
          'auth': auth,
          'trackingNumber': trackingNumber,
        }),
      );
      return response.statusCode == 201;
    } catch (_) {
      return false;
    }
  }
}

import 'dart:convert';

import 'package:open_ecommerce_front/core/network/api_service.dart';

class CustomerTrackingApi extends ApiService {
  CustomerTrackingApi({super.transport});

  Future<Map<String, dynamic>?> getCustomerTracking(String tracking) async {
    try {
      final response = await transport.get(
        Uri.parse(
          '$baseUrl/api/storefront/v1/Tracking/${Uri.encodeComponent(tracking)}',
        ),
      );
      if (response.statusCode == 200) {
        return jsonDecode(response.body) as Map<String, dynamic>;
      }
    } catch (_) {}
    return null;
  }
}

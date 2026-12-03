import 'dart:convert';

import 'package:open_ecommerce_front/core/network/api_service.dart';

class OverviewApi extends ApiService {
  OverviewApi({super.transport});

  Future<Map<String, dynamic>?> getExecutiveOverview() async {
    try {
      final response = await transport.get(
        Uri.parse('$baseUrl/api/dashboard/v1/Overview'),
      );
      if (response.statusCode == 200) {
        return jsonDecode(response.body) as Map<String, dynamic>;
      }
    } catch (_) {}
    return null;
  }
}

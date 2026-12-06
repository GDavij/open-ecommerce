import 'dart:convert';

import 'package:open_ecommerce_front/core/network/api_service.dart';

class DatabaseApi extends ApiService {
  DatabaseApi({super.transport});

  Future<bool> seedEnterpriseData() async {
    try {
      final response = await transport.post(
        Uri.parse('$baseUrl/api/system/v1/Database/seed'),
      );
      return response.statusCode == 200;
    } catch (_) {
      return false;
    }
  }

  Future<bool> resetDatabase() async {
    try {
      final response = await transport.post(
        Uri.parse('$baseUrl/api/system/v1/Database/reset'),
      );
      return response.statusCode == 200;
    } catch (_) {
      return false;
    }
  }

  Future<Map<String, dynamic>?> getDatabaseStatus() async {
    try {
      final response = await transport.get(
        Uri.parse('$baseUrl/api/system/v1/Database/status'),
      );
      if (response.statusCode == 200) {
        return jsonDecode(response.body) as Map<String, dynamic>;
      }
    } catch (_) {}
    return null;
  }
}

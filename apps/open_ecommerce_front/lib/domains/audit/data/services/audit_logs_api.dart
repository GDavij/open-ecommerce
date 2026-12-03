import 'dart:convert';

import 'package:open_ecommerce_front/core/network/api_service.dart';

class AuditLogsApi extends ApiService {
  AuditLogsApi({super.transport});

  Future<List<Map<String, dynamic>>> getAuditLogs() async {
    try {
      final response = await transport.get(
        Uri.parse('$baseUrl/api/audit/v1/AuditLogs?page=1&pageSize=50'),
      );
      if (response.statusCode == 200) {
        final body = jsonDecode(response.body);
        if (body is Map<String, dynamic> && body['page'] is List) {
          return (body['page'] as List).cast<Map<String, dynamic>>();
        }
        if (body is List) {
          return body.cast<Map<String, dynamic>>();
        }
      }
    } catch (_) {}
    return [];
  }
}

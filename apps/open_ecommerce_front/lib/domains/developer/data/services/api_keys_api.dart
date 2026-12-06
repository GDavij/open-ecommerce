import 'dart:convert';

import 'package:open_ecommerce_front/core/network/api_service.dart';
import 'package:open_ecommerce_front/core/models/saas_models.dart';

class ApiKeysApi extends ApiService {
  ApiKeysApi({super.transport});

  Future<List<ApiKeyModel>> getApiKeys() async {
    try {
      final res = await transport.get(
        Uri.parse('$baseUrl/api/developer/v1/ApiKeys'),
      );
      if (res.statusCode == 200) {
        final List<dynamic> list = jsonDecode(res.body);
        return list
            .map((e) => ApiKeyModel.fromJson(e as Map<String, dynamic>))
            .toList();
      }
    } catch (_) {}
    return [];
  }

  Future<Map<String, dynamic>?> createApiKey(
    String name,
    List<String> scopes,
  ) async {
    try {
      final res = await transport.post(
        Uri.parse('$baseUrl/api/developer/v1/ApiKeys'),
        headers: {'Content-Type': 'application/json'},
        body: jsonEncode({'name': name, 'scopes': scopes}),
      );
      if (res.statusCode == 200) {
        final data = jsonDecode(res.body) as Map<String, dynamic>;
        return {
          'keyInfo': ApiKeyModel.fromJson(
            data['keyInfo'] as Map<String, dynamic>,
          ),
          'rawSecret': data['rawSecret'] as String,
        };
      }
    } catch (_) {}
    return null;
  }

  Future<bool> revokeApiKey(String id) async {
    try {
      final res = await transport.delete(
        Uri.parse('$baseUrl/api/developer/v1/ApiKeys/$id'),
      );
      return res.statusCode == 200;
    } catch (_) {
      return false;
    }
  }
}

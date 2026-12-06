import 'dart:convert';

import 'package:open_ecommerce_front/core/network/api_service.dart';
import 'package:open_ecommerce_front/core/models/saas_models.dart';

class TenantsApi extends ApiService {
  TenantsApi({super.transport});

  Future<List<TenantModel>> getTenants() async {
    try {
      final res = await transport.get(
        Uri.parse('$baseUrl/api/system/v1/Tenants'),
      );
      if (res.statusCode == 200) {
        final List<dynamic> list = jsonDecode(res.body);
        return list
            .map((e) => TenantModel.fromJson(e as Map<String, dynamic>))
            .toList();
      }
    } catch (_) {}
    return [];
  }

  Future<TenantModel?> getCurrentTenant() async {
    try {
      final res = await transport.get(
        Uri.parse('$baseUrl/api/system/v1/Tenants/current'),
      );
      if (res.statusCode == 200) {
        return TenantModel.fromJson(jsonDecode(res.body));
      }
    } catch (_) {}
    return null;
  }

  Future<TenantModel?> switchTenant(String tenantId) async {
    try {
      final res = await transport.post(
        Uri.parse('$baseUrl/api/system/v1/Tenants/$tenantId/select'),
      );
      if (res.statusCode == 200) {
        return TenantModel.fromJson(jsonDecode(res.body));
      }
    } catch (_) {}
    return null;
  }

  Future<TenantModel?> createTenant({
    required String name,
    required String slug,
    String tierName = 'Starter',
  }) async {
    try {
      final res = await transport.post(
        Uri.parse('$baseUrl/api/system/v1/Tenants'),
        headers: {'Content-Type': 'application/json'},
        body: jsonEncode({'name': name, 'slug': slug, 'tierName': tierName}),
      );
      if (res.statusCode == 201 || res.statusCode == 200) {
        return TenantModel.fromJson(jsonDecode(res.body));
      }
    } catch (_) {}
    return null;
  }

  Future<bool> setTenantStatus(String tenantId, {required bool active}) async {
    try {
      final res = await transport.post(
        Uri.parse('$baseUrl/api/system/v1/Tenants/$tenantId/status'),
        headers: {'Content-Type': 'application/json'},
        body: jsonEncode({'active': active}),
      );
      return res.statusCode == 200;
    } catch (_) {
      return false;
    }
  }
}

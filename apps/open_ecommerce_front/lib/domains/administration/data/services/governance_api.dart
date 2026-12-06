import 'dart:convert';

import 'package:open_ecommerce_front/core/network/api_service.dart';

class GovernanceApi extends ApiService {
  GovernanceApi({super.transport});

  // --- Accounts & Roles (UserAccess) ---

  Future<List<Map<String, dynamic>>> getAccounts({
    String? accountType,
    bool? activeOnly,
    String? searchTerm,
  }) async {
    try {
      final query = <String, String>{};
      if (accountType != null && accountType.isNotEmpty) {
        query['accountType'] = accountType;
      }
      if (activeOnly != null) query['activeOnly'] = activeOnly.toString();
      if (searchTerm != null && searchTerm.isNotEmpty) {
        query['searchTerm'] = searchTerm;
      }
      final uri = Uri.parse('$baseUrl/api/user-access/v1/Accounts')
          .replace(queryParameters: query.isEmpty ? null : query);
      final res = await transport.get(uri);
      if (res.statusCode == 200) {
        return List<Map<String, dynamic>>.from(jsonDecode(res.body) as List);
      }
    } catch (_) {}
    return [];
  }

  Future<bool> updateAccountRole(
    String accountId, {
    required String role,
    List<String>? sectors,
  }) async {
    try {
      final res = await transport.put(
        Uri.parse('$baseUrl/api/user-access/v1/Accounts/$accountId/role'),
        headers: {'Content-Type': 'application/json'},
        body: jsonEncode({
          'role': role,
          'sectors': ?sectors,
        }),
      );
      return res.statusCode == 200;
    } catch (_) {
      return false;
    }
  }

  Future<bool> setAccountStatus(String accountId, {required bool active}) async {
    try {
      final res = await transport.post(
        Uri.parse('$baseUrl/api/user-access/v1/Accounts/$accountId/status'),
        headers: {'Content-Type': 'application/json'},
        body: jsonEncode({'active': active}),
      );
      return res.statusCode == 200;
    } catch (_) {
      return false;
    }
  }

  // --- Collaborators Governance ---

  Future<List<Map<String, dynamic>>> getCollaborators({
    String? searchTerm,
    bool? isDeleted,
  }) async {
    try {
      final query = <String, String>{};
      if (searchTerm != null && searchTerm.isNotEmpty) {
        query['searchTerm'] = searchTerm;
      }
      if (isDeleted != null) query['isDeleted'] = isDeleted.toString();
      final uri = Uri.parse('$baseUrl/api/system/v1/Governance/collaborators')
          .replace(queryParameters: query.isEmpty ? null : query);
      final res = await transport.get(uri);
      if (res.statusCode == 200) {
        return List<Map<String, dynamic>>.from(jsonDecode(res.body) as List);
      }
    } catch (_) {}
    return [];
  }

  Future<bool> updateCollaborator(
    String id,
    Map<String, dynamic> body,
  ) async {
    try {
      final res = await transport.put(
        Uri.parse('$baseUrl/api/system/v1/Governance/collaborators/$id'),
        headers: {'Content-Type': 'application/json'},
        body: jsonEncode(body),
      );
      return res.statusCode == 200;
    } catch (_) {
      return false;
    }
  }

  Future<bool> setCollaboratorStatus(String id, {required bool active}) async {
    try {
      final res = await transport.post(
        Uri.parse('$baseUrl/api/system/v1/Governance/collaborators/$id/status'),
        headers: {'Content-Type': 'application/json'},
        body: jsonEncode({'active': active}),
      );
      return res.statusCode == 200;
    } catch (_) {
      return false;
    }
  }

  // --- Branches / Hubs Governance ---

  Future<List<Map<String, dynamic>>> getHubs({
    String? type,
    String? status,
  }) async {
    try {
      final query = <String, String>{};
      if (type != null && type.isNotEmpty) query['type'] = type;
      if (status != null && status.isNotEmpty) query['status'] = status;
      final uri = Uri.parse('$baseUrl/api/system/v1/Governance/hubs')
          .replace(queryParameters: query.isEmpty ? null : query);
      final res = await transport.get(uri);
      if (res.statusCode == 200) {
        return List<Map<String, dynamic>>.from(jsonDecode(res.body) as List);
      }
    } catch (_) {}
    return [];
  }

  Future<bool> createHub(Map<String, dynamic> body) async {
    try {
      final res = await transport.post(
        Uri.parse('$baseUrl/api/system/v1/Governance/hubs'),
        headers: {'Content-Type': 'application/json'},
        body: jsonEncode(body),
      );
      return res.statusCode == 201 || res.statusCode == 200;
    } catch (_) {
      return false;
    }
  }

  Future<bool> updateHub(String id, Map<String, dynamic> body) async {
    try {
      final res = await transport.put(
        Uri.parse('$baseUrl/api/system/v1/Governance/hubs/$id'),
        headers: {'Content-Type': 'application/json'},
        body: jsonEncode(body),
      );
      return res.statusCode == 200;
    } catch (_) {
      return false;
    }
  }

  Future<bool> setHubStatus(String id, {required bool active}) async {
    try {
      final res = await transport.post(
        Uri.parse('$baseUrl/api/system/v1/Governance/hubs/$id/status'),
        headers: {'Content-Type': 'application/json'},
        body: jsonEncode({'active': active}),
      );
      return res.statusCode == 200;
    } catch (_) {
      return false;
    }
  }

  // --- Customer / Registration Governance ---

  Future<List<Map<String, dynamic>>> getCustomers({
    String? searchTerm,
  }) async {
    try {
      final query = <String, String>{};
      if (searchTerm != null && searchTerm.isNotEmpty) {
        query['searchTerm'] = searchTerm;
      }
      final uri = Uri.parse('$baseUrl/api/system/v1/Governance/customers')
          .replace(queryParameters: query.isEmpty ? null : query);
      final res = await transport.get(uri);
      if (res.statusCode == 200) {
        return List<Map<String, dynamic>>.from(jsonDecode(res.body) as List);
      }
    } catch (_) {}
    return [];
  }

  Future<bool> setCustomerStatus(String id, {required bool active}) async {
    try {
      final res = await transport.post(
        Uri.parse('$baseUrl/api/system/v1/Governance/customers/$id/status'),
        headers: {'Content-Type': 'application/json'},
        body: jsonEncode({'active': active}),
      );
      return res.statusCode == 200;
    } catch (_) {
      return false;
    }
  }
}

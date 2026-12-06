import 'dart:convert';

import 'package:open_ecommerce_front/core/network/api_service.dart';
import 'package:open_ecommerce_front/core/models/finance_model.dart';

class RestockOrdersApi extends ApiService {
  RestockOrdersApi({super.transport});

  Future<List<RestockOrderSummaryModel>> getRestockOrders() async {
    try {
      final response = await transport.get(
        Uri.parse('$baseUrl/api/showcase/v1/restock-orders'),
      );
      if (response.statusCode == 200) {
        final dynamic data = jsonDecode(response.body);
        if (data is List) {
          return data
              .map(
                (e) => RestockOrderSummaryModel.fromJson(
                  e as Map<String, dynamic>,
                ),
              )
              .toList();
        }
      }
    } catch (_) {}
    return [];
  }

  Future<Map<String, dynamic>?> createRestockOrderRequisition({
    required String supplierName,
    required String supplierCnpj,
    required double estimatedAmount,
    required String justification,
    required int totalItems,
    required String state,
    required String zipCode,
    required String neighbourhood,
    required String street,
  }) async {
    try {
      final response = await transport.post(
        Uri.parse('$baseUrl/api/showcase/v1/restock-orders'),
        headers: {'Content-Type': 'application/json'},
        body: jsonEncode({
          'supplierName': supplierName,
          'supplierCnpj': supplierCnpj,
          'estimatedAmount': estimatedAmount,
          'justification': justification,
          'totalItems': totalItems,
          'state': state,
          'zipCode': zipCode,
          'neighbourhood': neighbourhood,
          'street': street,
        }),
      );
      final dynamic body = response.body.isEmpty
          ? null
          : jsonDecode(response.body);
      if (response.statusCode == 200 && body is Map<String, dynamic>) {
        return body;
      }
      if (body is Map<String, dynamic>) {
        return {
          'success': false,
          'message':
              body['message']?.toString() ??
              'Restock requisition was not saved.',
        };
      }
    } catch (_) {}
    return null;
  }
}

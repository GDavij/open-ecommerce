import 'dart:convert';

import 'package:open_ecommerce_front/core/network/api_service.dart';

class FinanceAuthorizationsApi extends ApiService {
  FinanceAuthorizationsApi({super.transport});

  Future<bool> approveRestockOrder(
    String restockOrderId,
    String authorizerId,
    String? notes,
  ) async {
    try {
      final response = await transport.post(
        Uri.parse(
          '$baseUrl/api/finance/v1/FinanceAuthorizations/$restockOrderId/approve',
        ),
        headers: {'Content-Type': 'application/json'},
        body: jsonEncode({
          'restockOrderId': restockOrderId,
          'authorizerId': authorizerId,
          'notes': notes,
        }),
      );
      return response.statusCode == 200;
    } catch (_) {
      return false;
    }
  }

  Future<bool> denyRestockOrder(
    String restockOrderId,
    String authorizerId,
    String justification,
  ) async {
    try {
      final response = await transport.post(
        Uri.parse(
          '$baseUrl/api/finance/v1/FinanceAuthorizations/$restockOrderId/deny',
        ),
        headers: {'Content-Type': 'application/json'},
        body: jsonEncode({
          'restockOrderId': restockOrderId,
          'authorizerId': authorizerId,
          'justification': justification,
        }),
      );
      return response.statusCode == 200;
    } catch (_) {
      return false;
    }
  }
}

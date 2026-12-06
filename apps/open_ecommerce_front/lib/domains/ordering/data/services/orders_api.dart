import 'dart:convert';

import 'package:open_ecommerce_front/core/network/api_service.dart';
import 'package:open_ecommerce_front/core/models/order_model.dart';

class OrdersApi extends ApiService {
  OrdersApi({super.transport});

  Future<List<OrderModel>> getOrders() async {
    try {
      final response = await transport.get(
        Uri.parse('$baseUrl/api/ordering/v1/Orders'),
      );
      if (response.statusCode == 200) {
        final List<dynamic> list = jsonDecode(response.body);
        return list
            .map((e) => OrderModel.fromJson(e as Map<String, dynamic>))
            .toList();
      }
    } catch (_) {}
    return [];
  }

  Future<bool> cancelOrder(
    String orderId,
    String? reason, {
    String? customerId,
  }) async {
    try {
      final response = await transport.post(
        Uri.parse('$baseUrl/api/ordering/v1/Orders/$orderId/cancel'),
        headers: {'Content-Type': 'application/json'},
        body: jsonEncode({
          'orderId': orderId,
          'customerId': customerId ?? '',
          'reason': reason ?? 'Customer requested cancellation',
        }),
      );
      return response.statusCode == 200;
    } catch (_) {
      return false;
    }
  }
}

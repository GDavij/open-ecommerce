import 'dart:convert';

import 'package:open_ecommerce_front/core/network/api_service.dart';
import 'package:open_ecommerce_front/core/models/saas_models.dart';

class CheckoutApi extends ApiService {
  CheckoutApi({super.transport});

  Future<StorefrontCheckoutResponseModel?> storefrontCheckout(
    Map<String, dynamic> data,
  ) async {
    try {
      final res = await transport.post(
        Uri.parse('$baseUrl/api/storefront/v1/Checkout'),
        headers: {'Content-Type': 'application/json'},
        body: jsonEncode(data),
      );
      if (res.statusCode == 200) {
        return StorefrontCheckoutResponseModel.fromJson(jsonDecode(res.body));
      }
    } catch (_) {}
    return null;
  }
}

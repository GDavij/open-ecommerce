import 'dart:convert';

import 'package:open_ecommerce_front/core/network/api_service.dart';
import 'package:open_ecommerce_front/core/models/saas_models.dart';

class ShippingQuotesApi extends ApiService {
  ShippingQuotesApi({super.transport});

  Future<List<CarrierRateQuoteModel>> calculateShippingQuotes(
    String cep,
    String state,
    double weightKg,
    double declaredValueBrl,
  ) async {
    try {
      final res = await transport.post(
        Uri.parse('$baseUrl/api/storefront/v1/ShippingQuote'),
        headers: {'Content-Type': 'application/json'},
        body: jsonEncode({
          'destinationCep': cep,
          'destinationState': state,
          'totalWeightKg': weightKg,
          'totalDeclaredValueBrl': declaredValueBrl,
        }),
      );
      if (res.statusCode == 200) {
        final List<dynamic> list = jsonDecode(res.body);
        return list
            .map(
              (e) => CarrierRateQuoteModel.fromJson(e as Map<String, dynamic>),
            )
            .toList();
      }
    } catch (_) {}
    return [];
  }
}

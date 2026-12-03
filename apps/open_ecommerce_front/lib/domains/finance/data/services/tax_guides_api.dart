import 'dart:convert';

import 'package:open_ecommerce_front/core/network/api_service.dart';
import 'package:open_ecommerce_front/core/models/finance_model.dart';

class TaxGuidesApi extends ApiService {
  TaxGuidesApi({super.transport});

  Future<List<TaxSettlementGuideModel>> getTaxSettlementGuides() async {
    try {
      final response = await transport.get(
        Uri.parse('$baseUrl/api/finance/v1/TaxGuides'),
      );
      if (response.statusCode == 200) {
        final List<dynamic> list = jsonDecode(response.body);
        return list
            .map(
              (e) =>
                  TaxSettlementGuideModel.fromJson(e as Map<String, dynamic>),
            )
            .toList();
      }
    } catch (_) {}
    return [];
  }

  Future<bool> settleTaxGuide(String guideId) async {
    try {
      final response = await transport.post(
        Uri.parse('$baseUrl/api/finance/v1/TaxGuides/$guideId/settle'),
      );
      return response.statusCode == 200;
    } catch (_) {
      return false;
    }
  }

  Future<bool> openTaxGuide({
    required String taxType,
    required String description,
    required double amount,
  }) async {
    try {
      final response = await transport.post(
        Uri.parse('$baseUrl/api/finance/v1/TaxGuides'),
        headers: {'Content-Type': 'application/json'},
        body: jsonEncode({
          'taxType': taxType,
          'description': description,
          'amount': amount,
        }),
      );
      return response.statusCode == 200;
    } catch (_) {
      return false;
    }
  }
}

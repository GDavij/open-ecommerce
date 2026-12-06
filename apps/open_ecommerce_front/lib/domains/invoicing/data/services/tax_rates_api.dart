import 'dart:convert';

import 'package:open_ecommerce_front/core/network/api_service.dart';
import 'package:open_ecommerce_front/core/models/tax_rate_model.dart';

class TaxRatesApi extends ApiService {
  TaxRatesApi({super.transport});

  Future<List<StateTaxRateModel>> getTaxRates({int? year}) async {
    final targetYear = year ?? DateTime.now().year;
    try {
      final response = await transport.get(
        Uri.parse('$baseUrl/api/invoicing/v1/TaxRates?year=$targetYear'),
      );
      if (response.statusCode == 200) {
        final List<dynamic> list = jsonDecode(response.body);
        return list
            .map((e) => StateTaxRateModel.fromJson(e as Map<String, dynamic>))
            .toList();
      }
    } catch (_) {}
    return [];
  }

  Future<List<StateTaxRateModel>> syncAnnualTaxRates(int year) async {
    try {
      final response = await transport.post(
        Uri.parse('$baseUrl/api/invoicing/v1/TaxRates/sync?year=$year'),
      );
      if (response.statusCode == 200) {
        final List<dynamic> list = jsonDecode(response.body);
        return list
            .map((e) => StateTaxRateModel.fromJson(e as Map<String, dynamic>))
            .toList();
      }
    } catch (_) {}
    return [];
  }
}

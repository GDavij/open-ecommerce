import 'dart:convert';

import 'package:open_ecommerce_front/core/network/api_service.dart';
import 'package:open_ecommerce_front/core/models/stock_model.dart';

class StorefrontCatalogApi extends ApiService {
  StorefrontCatalogApi({super.transport});

  Future<StockCatalogSummaryModel?> getStorefrontCatalog() async {
    try {
      final response = await transport.get(
        Uri.parse('$baseUrl/api/storefront/v1/Catalog'),
      );
      if (response.statusCode == 200) {
        return StockCatalogSummaryModel.fromJson(jsonDecode(response.body));
      }
    } catch (_) {}
    return null;
  }
}

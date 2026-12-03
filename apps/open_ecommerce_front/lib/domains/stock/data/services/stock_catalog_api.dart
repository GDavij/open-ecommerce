import 'dart:convert';

import 'package:open_ecommerce_front/core/network/api_service.dart';
import 'package:open_ecommerce_front/core/models/stock_model.dart';

class StockCatalogApi extends ApiService {
  StockCatalogApi({super.transport});

  Future<StockCatalogSummaryModel?> getStockCatalog() async {
    try {
      final response = await transport.get(
        Uri.parse('$baseUrl/api/stock/v1/Catalog'),
      );
      if (response.statusCode == 200) {
        return StockCatalogSummaryModel.fromJson(jsonDecode(response.body));
      }
    } catch (_) {}
    return null;
  }

  Future<StockCatalogSummaryModel?> adjustStock(
    String productId,
    int delta, {
    String? reason,
  }) async {
    try {
      final response = await transport.post(
        Uri.parse('$baseUrl/api/stock/v1/Catalog/$productId/adjust-stock'),
        headers: {'Content-Type': 'application/json'},
        body: jsonEncode({
          'delta': delta,
          'reason': reason ?? 'Manual stock adjustment',
        }),
      );
      if (response.statusCode == 200) {
        return StockCatalogSummaryModel.fromJson(jsonDecode(response.body));
      }
    } catch (_) {}
    return null;
  }
}

import 'dart:convert';

import 'package:open_ecommerce_front/core/network/api_service.dart';
import 'package:open_ecommerce_front/core/models/finance_model.dart';

class FinanceBudgetsApi extends ApiService {
  FinanceBudgetsApi({super.transport});

  Future<List<DepartmentBudgetModel>> getDepartmentBudgets() async {
    try {
      final response = await transport.get(
        Uri.parse('$baseUrl/api/finance/v1/FinanceBudgets'),
      );
      if (response.statusCode == 200) {
        final dynamic data = jsonDecode(response.body);
        if (data is List) {
          return data
              .map(
                (e) =>
                    DepartmentBudgetModel.fromJson(e as Map<String, dynamic>),
              )
              .toList();
        } else if (data is Map<String, dynamic>) {
          return [DepartmentBudgetModel.fromJson(data)];
        }
      }
    } catch (_) {}
    return [];
  }
}

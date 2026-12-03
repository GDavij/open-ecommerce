import 'dart:convert';

import 'package:open_ecommerce_front/core/network/api_service.dart';
import 'package:open_ecommerce_front/core/models/finance_model.dart';

class TreasuryApi extends ApiService {
  TreasuryApi({super.transport});

  Future<CashFlowProjectionModel> getCashFlowProjections() async {
    try {
      final response = await transport.get(
        Uri.parse('$baseUrl/api/finance/v1/Treasury'),
      );
      if (response.statusCode == 200) {
        return CashFlowProjectionModel.fromJson(
          jsonDecode(response.body) as Map<String, dynamic>,
        );
      }
    } catch (_) {}
    return const CashFlowProjectionModel(
      projected30DayInflow: 0,
      projected30DayOutflow: 0,
      netCashFlow: 0,
      cashRunwayDays: 0,
      liquidityRatio: 0,
      dailyEntries: [],
    );
  }
}

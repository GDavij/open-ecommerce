import 'dart:convert';

import 'package:open_ecommerce_front/core/network/api_service.dart';
import 'package:open_ecommerce_front/core/models/saas_models.dart';

class SubscriptionsApi extends ApiService {
  SubscriptionsApi({super.transport});

  Future<SaasSubscriptionModel?> getSubscriptionStatus() async {
    try {
      final res = await transport.get(
        Uri.parse('$baseUrl/api/saas/v1/Subscriptions/current'),
      );
      if (res.statusCode == 200) {
        return SaasSubscriptionModel.fromJson(jsonDecode(res.body));
      }
    } catch (_) {}
    return null;
  }

  Future<List<SaasPlanModel>> getSaasPlans() async {
    try {
      final res = await transport.get(
        Uri.parse('$baseUrl/api/saas/v1/Subscriptions/plans'),
      );
      if (res.statusCode == 200) {
        final List<dynamic> list = jsonDecode(res.body);
        return list
            .map((e) => SaasPlanModel.fromJson(e as Map<String, dynamic>))
            .toList();
      }
    } catch (_) {}
    return [];
  }

  Future<SaasSubscriptionModel?> upgradeSaasPlan(int tier) async {
    try {
      final res = await transport.post(
        Uri.parse('$baseUrl/api/saas/v1/Subscriptions/upgrade'),
        headers: {'Content-Type': 'application/json'},
        body: jsonEncode({'tier': tier}),
      );
      if (res.statusCode == 200) {
        return SaasSubscriptionModel.fromJson(jsonDecode(res.body));
      }
    } catch (_) {}
    return null;
  }
}

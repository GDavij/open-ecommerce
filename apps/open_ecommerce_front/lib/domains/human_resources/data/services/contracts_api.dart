import 'dart:convert';

import 'package:open_ecommerce_front/core/network/api_service.dart';
import 'package:open_ecommerce_front/core/models/hr_model.dart';

class ContractsApi extends ApiService {
  ContractsApi({super.transport});

  Future<List<ContractModel>> getContracts() async {
    try {
      final response = await transport.get(
        Uri.parse('$baseUrl/api/showcase/v1/contracts'),
      );
      if (response.statusCode == 200) {
        final List<dynamic> list = jsonDecode(response.body);
        return list
            .map((e) => _contractFromModule(e as Map<String, dynamic>))
            .toList();
      }
    } catch (_) {}
    return [];
  }

  ContractModel _contractFromModule(Map<String, dynamic> json) {
    final broken = json['broken'] == true;
    final expired = json['expired'] == true;
    return ContractModel(
      id: (json['id'] ?? '').toString(),
      collaboratorId: (json['collaboratorId'] ?? '').toString(),
      collaboratorName: (json['collaboratorName'] ?? '').toString(),
      roleTitle: (json['name'] ?? '').toString(),
      contractType: (json['sector'] ?? '').toString(),
      monthlyBaseSalary: 0,
      weeklyHours: 0,
      status: broken ? 'TERMINATED' : (expired ? 'SUSPENDED' : 'ACTIVE'),
      startDate: (json['startDate'] ?? '').toString(),
      inssDeduction: 0,
      irrfDeduction: 0,
      fgtsAmount: 0,
    );
  }

  Future<bool> settlePayroll() async {
    return false;
  }
}

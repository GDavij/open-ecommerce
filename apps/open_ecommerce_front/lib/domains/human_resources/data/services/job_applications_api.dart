import 'dart:convert';

import 'package:open_ecommerce_front/core/network/api_service.dart';
import 'package:open_ecommerce_front/core/models/hr_model.dart';

class JobApplicationsApi extends ApiService {
  JobApplicationsApi({super.transport});

  Future<List<JobApplicationModel>> getJobApplications() async {
    try {
      final response = await transport.get(
        Uri.parse('$baseUrl/api/showcase/v1/applications'),
      );
      if (response.statusCode == 200) {
        final List<dynamic> list = jsonDecode(response.body);
        return list
            .map((e) => _applicationFromModule(e as Map<String, dynamic>))
            .toList();
      }
    } catch (_) {}
    return [];
  }

  JobApplicationModel _applicationFromModule(Map<String, dynamic> json) {
    final step = (json['processStep'] ?? '').toString();
    final stage = switch (step) {
      'Analysis' => 'SCREENING',
      'Interview' => 'TECH_INTERVIEW',
      'Hired' => 'HIRED',
      _ => 'APPLIED',
    };
    return JobApplicationModel(
      id: (json['id'] ?? '').toString(),
      candidateName: (json['fullName'] ?? '').toString(),
      email: (json['email'] ?? '').toString(),
      phone: (json['phone'] ?? '').toString(),
      positionApplied: (json['sector'] ?? '').toString(),
      department: (json['sector'] ?? '').toString(),
      stage: stage,
      appliedDate: (json['sentAt'] ?? '').toString(),
      expectedSalary: 0,
      matchScore: 0,
    );
  }

  Future<bool> updateJobApplicationStage(
    String applicationId,
    String newStage,
  ) async {
    return false;
  }
}

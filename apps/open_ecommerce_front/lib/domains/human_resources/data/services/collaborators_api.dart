import 'dart:convert';

import 'package:open_ecommerce_front/core/network/api_service.dart';
import 'package:open_ecommerce_front/core/models/hr_model.dart';

class CollaboratorsApi extends ApiService {
  CollaboratorsApi({super.transport});

  Future<bool> createDriver({
    required String firstName,
    required String lastName,
    required String email,
    required String phone,
    required int age,
    required String password,
    required double monthlySalary,
  }) async {
    try {
      final response = await transport.post(
        Uri.parse('$baseUrl/api/human-resources/v1/Collaborators'),
        headers: {'Content-Type': 'application/json'},
        body: jsonEncode(
          driverCreateBody(
            firstName: firstName,
            lastName: lastName,
            email: email,
            phone: phone,
            age: age,
            password: password,
            monthlySalary: monthlySalary,
          ),
        ),
      );
      return response.statusCode >= 200 && response.statusCode < 300;
    } catch (_) {
      return false;
    }
  }

  Future<List<CollaboratorModel>> getCollaborators({
    String? department,
    String? status,
  }) async {
    try {
      final response = await transport.get(
        Uri.parse('$baseUrl/api/showcase/v1/staff'),
      );
      if (response.statusCode == 200) {
        final List<dynamic> list = jsonDecode(response.body);
        final people = list
            .map((e) => _collaboratorFromModule(e as Map<String, dynamic>))
            .where((c) {
              if (department != null &&
                  department.isNotEmpty &&
                  department != 'ALL' &&
                  c.department != department) {
                return false;
              }
              if (status != null &&
                  status.isNotEmpty &&
                  status != 'ALL' &&
                  c.status != status) {
                return false;
              }
              return true;
            })
            .toList();
        return people;
      }
    } catch (_) {}
    return [];
  }

  CollaboratorModel _collaboratorFromModule(Map<String, dynamic> json) {
    final name = (json['fullName'] ?? json['name'] ?? '').toString();
    final deleted = json['deleted'] == true;
    return CollaboratorModel(
      id: (json['id'] ?? '').toString(),
      name: name,
      cpf: '',
      email: (json['email'] ?? '').toString(),
      phone: (json['phone'] ?? '').toString(),
      roleTitle: (json['description'] ?? '').toString(),
      department: 'Staff',
      hireDate: '',
      status: deleted ? 'TERMINATED' : 'ACTIVE',
      contractType: '',
      avatarInitials: name.isEmpty
          ? 'CO'
          : name
                .trim()
                .split(' ')
                .map((p) => p.isEmpty ? '' : p[0])
                .take(2)
                .join()
                .toUpperCase(),
    );
  }

  Future<bool> updateCollaboratorStatus(
    String collaboratorId,
    String newStatus,
  ) async {
    return false;
  }
}

Map<String, Object?> driverCreateBody({
  required String firstName,
  required String lastName,
  required String email,
  required String phone,
  required int age,
  required String password,
  required double monthlySalary,
  DateTime? start,
}) {
  final contractStart = start ?? DateTime.now().toUtc();
  final contractEnd = DateTime.utc(
    contractStart.year + 1,
    contractStart.month,
    contractStart.day,
  );
  return {
    'firstName': firstName,
    'lastName': lastName,
    'description': 'Driver',
    'age': age,
    'email': email,
    'phone': phone,
    'password': password,
    'role': 'Driver',
    'contracts': [
      {
        'name': 'Driver',
        'sector': 1,
        'contributionsYears': <Object?>[],
        'startDate': contractStart.toIso8601String(),
        'endDate': contractEnd.toIso8601String(),
        'monthlySalary': monthlySalary,
        'broken': false,
      },
    ],
    'socialLinks': <Object?>[],
    'addresses': <Object?>[],
  };
}

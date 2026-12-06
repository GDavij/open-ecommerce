import 'dart:convert';

import 'package:open_ecommerce_front/core/network/api_service.dart';
import 'package:open_ecommerce_front/core/models/hr_model.dart';

class CouriersApi extends ApiService {
  CouriersApi({super.transport});

  Future<List<DriverShiftModel>> getDriverShifts() async {
    try {
      final response = await transport.get(
        Uri.parse('$baseUrl/api/showcase/v1/couriers'),
      );
      if (response.statusCode == 200) {
        final List<dynamic> list = jsonDecode(response.body);
        return list
            .map((e) => _courierFromModule(e as Map<String, dynamic>))
            .toList();
      }
    } catch (_) {}
    return [];
  }

  DriverShiftModel _courierFromModule(Map<String, dynamic> json) {
    final active = json['isActive'] == true;
    return DriverShiftModel(
      id: (json['id'] ?? '').toString(),
      driverId: (json['id'] ?? '').toString(),
      driverName: (json['name'] ?? '').toString(),
      vehiclePlate: (json['vehiclePlate'] ?? '').toString(),
      vehicleModel: '',
      shiftType: '',
      scheduledStart: '',
      scheduledEnd: '',
      status: active ? 'ON_DUTY' : 'OFF_DUTY',
      overtimeHours: 0,
      cnhCategory: '',
      cnhExpiration: '',
      cnhValid: false,
    );
  }

  Future<bool> toggleDriverDutyStatus(String shiftId) async {
    return setCourierActive(shiftId, true);
  }

  Future<bool> setCourierActive(String courierId, bool active) async {
    try {
      final response = await transport.post(
        Uri.parse('$baseUrl/api/showcase/v1/couriers/$courierId/active'),
        headers: {'Content-Type': 'application/json'},
        body: jsonEncode({'active': active}),
      );
      return response.statusCode == 200;
    } catch (_) {
      return false;
    }
  }
}

import 'package:flutter_test/flutter_test.dart';
import 'package:open_ecommerce_front/domains/human_resources/data/services/collaborators_api.dart';

void main() {
  test('driver create body satisfies the staff record and sets the Driver role', () {
    final body = driverCreateBody(
      firstName: 'Ana',
      lastName: 'Lima',
      email: 'ana@example.com',
      phone: '11999999999',
      age: 28,
      password: 'local-only',
      monthlySalary: 1500,
      start: DateTime.utc(2026, 11, 18),
    );

    expect(body['role'], 'Driver');
    expect(body['age'], 28);
    final contracts = body['contracts'] as List<Object?>;
    final contract = contracts.single as Map<String, Object?>;
    expect(contract['sector'], 1);
    expect(contract['monthlySalary'], 1500);
    expect(contract['contributionsYears'], isEmpty);
    expect(body['addresses'], isEmpty);
  });
}

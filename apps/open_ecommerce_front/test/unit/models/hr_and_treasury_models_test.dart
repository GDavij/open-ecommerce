import 'package:flutter_test/flutter_test.dart';
import 'package:open_ecommerce_front/core/models/hr_model.dart';
import 'package:open_ecommerce_front/core/models/finance_model.dart';

void main() {
  group('Human Resources & Treasury Models Unit Tests', () {
    test('CollaboratorModel deserializes and computes status flags correctly', () {
      final json = {
        'id': 'col-01',
        'name': 'Gabriel Medina',
        'cpf': '042.891.228-90',
        'email': 'gabriel.medina@openecommerce.io',
        'phone': '+55 11 98844-1290',
        'roleTitle': 'Chief Software Architect',
        'department': 'Engineering',
        'hireDate': '2023-02-01',
        'status': 'ACTIVE',
        'contractType': 'CLT',
        'avatarInitials': 'GM',
      };

      final col = CollaboratorModel.fromJson(json);

      expect(col.id, 'col-01');
      expect(col.name, 'Gabriel Medina');
      expect(col.isActive, isTrue);
      expect(col.isOnLeave, isFalse);
      expect(col.contractType, 'CLT');
      expect(col.toJson()['roleTitle'], 'Chief Software Architect');
    });

    test('ContractModel calculates net salary and company labor cost accurately', () {
      final json = {
        'id': 'ct-01',
        'collaboratorId': 'col-01',
        'collaboratorName': 'Gabriel Medina',
        'roleTitle': 'Chief Software Architect',
        'contractType': 'CLT',
        'monthlyBaseSalary': 28500.00,
        'weeklyHours': 40,
        'status': 'ACTIVE',
        'startDate': '2023-02-01',
        'inssDeduction': 908.86,
        'irrfDeduction': 6712.40,
        'fgtsAmount': 2280.00,
      };

      final ct = ContractModel.fromJson(json);

      expect(ct.monthlyBaseSalary, 28500.00);
      expect(ct.netSalary, closeTo(20878.74, 0.01));
      // Total company cost includes base + FGTS + 28% charges
      expect(ct.totalCompanyCost, closeTo(38760.00, 0.01));
    });

    test('DriverShiftModel computes on-duty and license status properly', () {
      final json = {
        'id': 'sh-01',
        'driverId': 'col-04',
        'driverName': 'Carlos Lima',
        'vehiclePlate': 'BRA-2E19',
        'vehicleModel': 'Mercedes-Benz Sprinter 416',
        'shiftType': 'MORNING',
        'scheduledStart': '07:30',
        'scheduledEnd': '16:30',
        'status': 'IN_TRANSIT',
        'overtimeHours': 1.5,
        'cnhCategory': 'D',
        'cnhExpiration': '2028-09-14',
        'cnhValid': true,
      };

      final shift = DriverShiftModel.fromJson(json);

      expect(shift.driverName, 'Carlos Lima');
      expect(shift.isOnDuty, isTrue);
      expect(shift.cnhValid, isTrue);
      expect(shift.overtimeHours, 1.5);
    });

    test('CashFlowProjectionModel and TaxSettlementGuideModel deserialize cleanly', () {
      final cfJson = {
        'projected30DayInflow': 1842000.00,
        'projected30DayOutflow': 1215400.00,
        'netCashFlow': 626600.00,
        'cashRunwayDays': 114,
        'liquidityRatio': 1.51,
        'dailyEntries': [
          {
            'date': '2026-11-06',
            'inflowAmount': 68500.00,
            'inflowDescription': 'Gateway Batch',
            'outflowAmount': 18400.00,
            'outflowDescription': 'Fuel Voucher',
            'netDay': 50100.00,
            'cumulativeBalance': 1250100.00,
          }
        ],
      };

      final cf = CashFlowProjectionModel.fromJson(cfJson);

      expect(cf.projected30DayInflow, 1842000.00);
      expect(cf.netCashFlow, 626600.00);
      expect(cf.cashRunwayDays, 114);
      expect(cf.dailyEntries.length, 1);
      expect(cf.dailyEntries.first.netDay, 50100.00);

      final taxJson = {
        'id': 'tax-01',
        'guideCode': 'GNRE-2026-SP-RJ-091',
        'taxType': 'GNRE_DIFAL',
        'description': 'Guia GNRE DIFAL SP->RJ',
        'competenceMonth': '11/2026',
        'dueDate': '2026-11-15',
        'amount': 14850.00,
        'status': 'OPEN',
        'authProtocol': '',
        'barcode': '85830000001-4',
      };

      final tax = TaxSettlementGuideModel.fromJson(taxJson);

      expect(tax.guideCode, 'GNRE-2026-SP-RJ-091');
      expect(tax.amount, 14850.00);
      expect(tax.isPaid, isFalse);
    });
  });
}

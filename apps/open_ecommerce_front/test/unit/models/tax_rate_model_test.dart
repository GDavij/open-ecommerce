import 'package:flutter_test/flutter_test.dart';
import 'package:open_ecommerce_front/core/models/tax_rate_model.dart';

void main() {
  group('StateTaxRateModel Unit Tests', () {
    final validJson = {
      'id': 'rate-sp-2026',
      'stateCode': 'SP',
      'standardIcmsRate': 0.18,
      'interstateRate': 0.12,
      'fecpRate': 0.0,
      'pisRate': 0.0165,
      'cofinsRate': 0.076,
      'effectiveYear': 2026,
      'updatedAt': '2026-01-01T00:00:00.000Z',
    };

    test('fromJson deserializes state tax rate with Brazilian rates', () {
      final rate = StateTaxRateModel.fromJson(validJson);

      expect(rate.id, equals('rate-sp-2026'));
      expect(rate.stateCode, equals('SP'));
      expect(rate.standardIcmsRate, equals(0.18));
      expect(rate.internalIcmsRate, equals(0.18));
      expect(rate.interstateRate, equals(0.12));
      expect(rate.interstateIcmsRate, equals(0.12));
      expect(rate.fecpRate, equals(0.0));
      expect(rate.fcpRate, equals(0.0));
      expect(rate.pisRate, equals(0.0165));
      expect(rate.cofinsRate, equals(0.076));
      expect(rate.effectiveYear, equals(2026));
      expect(rate.isActive, isTrue);
    });

    test('stateName getter resolves Brazilian state names correctly', () {
      final sp = StateTaxRateModel.fromJson({...validJson, 'stateCode': 'SP'});
      final rj = StateTaxRateModel.fromJson({...validJson, 'stateCode': 'RJ'});
      final mg = StateTaxRateModel.fromJson({...validJson, 'stateCode': 'MG'});
      final other = StateTaxRateModel.fromJson({...validJson, 'stateCode': 'TO'});

      expect(sp.stateName, equals('São Paulo'));
      expect(rj.stateName, equals('Rio de Janeiro'));
      expect(mg.stateName, equals('Minas Gerais'));
      expect(other.stateName, equals('Estado TO'));
    });
  });
}

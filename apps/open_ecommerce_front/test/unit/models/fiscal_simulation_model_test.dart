import 'package:flutter_test/flutter_test.dart';
import 'package:open_ecommerce_front/core/models/fiscal_simulation_model.dart';

void main() {
  group('FiscalSimulationModel Unit Tests', () {
    test('ShipperDeclarationModel toJson encodes fields correctly', () {
      final shipper = ShipperDeclarationModel(
        shipperTaxId: '12.345.678/0001-95',
        companyName: 'Tech Distribuicao SP Ltda',
        originState: 'SP',
        originCity: 'São Paulo',
        originPostalCode: '01310-100',
        declaredItems: [
          DeclaredFiscalItemModel(
            productId: 'SKU-001',
            productName: 'Server Blade X',
            ncm: '8471.49.00',
            quantity: 2,
            unitPrice: 5000.0,
            totalPrice: 10000.0,
            weightKg: 12.5,
          ),
        ],
        totalDeclaredValue: 10000.0,
        declaredGrossWeightKg: 12.5,
        declaredCfop: '6102',
      );

      final json = shipper.toJson();

      expect(json['shipperTaxId'], equals('12.345.678/0001-95'));
      expect(json['originState'], equals('SP'));
      expect(json['declaredCfop'], equals('6102'));
      expect(json['totalDeclaredValue'], equals(10000.0));
      expect((json['declaredItems'] as List).length, equals(1));
    });

    test('ReceiverDeclarationModel toJson encodes fields correctly', () {
      final receiver = ReceiverDeclarationModel(
        receiverTaxId: '98.765.432/0001-10',
        customerName: 'Rio Retailer e Comercio S.A.',
        destinationState: 'RJ',
        destinationCity: 'Rio de Janeiro',
        destinationPostalCode: '20040-002',
        destinationAddress: 'Av. Rio Branco, 156',
        isFinalConsumer: false,
        isTaxContributor: true,
      );

      final json = receiver.toJson();

      expect(json['receiverTaxId'], equals('98.765.432/0001-10'));
      expect(json['destinationState'], equals('RJ'));
      expect(json['isFinalConsumer'], isFalse);
      expect(json['isTaxContributor'], isTrue);
    });

    test('MlFiscalValidationResultModel fromJson deserializes validation details', () {
      final json = {
        'isValid': true,
        'consistencyScore': 0.985,
        'riskLevel': 'LowRisk',
        'isInterstate': true,
        'recommendedCfop': '6108',
        'ncmClassificationScore': 0.95,
        'discrepancyFlags': ['Sample minor warning'],
        'recommendations': ['Declarations aligned with SEFAZ interstate matrix.'],
        'evaluatedAt': '2026-11-04T10:00:00.000Z',
      };

      final model = MlFiscalValidationResultModel.fromJson(json);

      expect(model.isValid, isTrue);
      expect(model.consistencyScore, equals(0.985));
      expect(model.riskLevel, equals('LowRisk'));
      expect(model.isInterstate, isTrue);
      expect(model.recommendedCfop, equals('6108'));
      expect(model.ncmClassificationScore, equals(0.95));
      expect(model.discrepancyFlags.length, equals(1));
      expect(model.recommendations.length, equals(1));
    });

    test('SimulatedFiscalInvoiceResponseModel fromJson deserializes full simulation', () {
      final json = {
        'simulationId': 'sim-1001',
        'accessKey': '35261112345678000195550010000010421008251582',
        'sefazMockProtocol': '13526009990142',
        'series': 1,
        'invoiceNumber': 900142,
        'originState': 'SP',
        'destinationState': 'RJ',
        'customerTaxId': '98.765.432/0001-10',
        'customerName': 'Rio Retailer e Comercio S.A.',
        'totalAmount': 4998.00,
        'totalTaxAmount': 1361.95,
        'taxBreakdown': {
          'icmsTotal': 599.76,
          'pisTotal': 82.47,
          'cofinsTotal': 379.85,
          'difalTotal': 299.88,
          'totalTaxes': 1361.95,
          'effectiveRate': 27.25,
        },
        'mlValidation': {
          'isValid': true,
          'consistencyScore': 0.99,
          'riskLevel': 'LowRisk',
          'isInterstate': true,
          'recommendedCfop': '6102',
          'ncmClassificationScore': 0.98,
          'discrepancyFlags': [],
          'recommendations': ['Aligned'],
          'evaluatedAt': '2026-11-04T10:00:00.000Z',
        },
        'simulatedAt': '2026-11-04T10:00:00.000Z',
        'xmlDigest': 'E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855',
      };

      final model = SimulatedFiscalInvoiceResponseModel.fromJson(json);

      expect(model.simulationId, equals('sim-1001'));
      expect(model.accessKey, equals('35261112345678000195550010000010421008251582'));
      expect(model.sefazMockProtocol, equals('13526009990142'));
      expect(model.series, equals(1));
      expect(model.invoiceNumber, equals(900142));
      expect(model.totalAmount, equals(4998.00));
      expect(model.taxBreakdown.icmsTotal, equals(599.76));
      expect(model.mlValidation.riskLevel, equals('LowRisk'));
      expect(model.xmlDigest, contains('E3B0C442'));
    });
  });
}

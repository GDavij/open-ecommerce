import 'invoice_model.dart';

class DeclaredFiscalItemModel {
  final String productId;
  final String productName;
  final String ncm;
  final int quantity;
  final double unitPrice;
  final double totalPrice;
  final double weightKg;

  DeclaredFiscalItemModel({
    required this.productId,
    required this.productName,
    required this.ncm,
    required this.quantity,
    required this.unitPrice,
    required this.totalPrice,
    required this.weightKg,
  });

  Map<String, dynamic> toJson() => {
        'productId': productId,
        'productName': productName,
        'ncm': ncm,
        'quantity': quantity,
        'unitPrice': unitPrice,
        'totalPrice': totalPrice,
        'weightKg': weightKg,
      };

  factory DeclaredFiscalItemModel.fromJson(Map<String, dynamic> json) {
    return DeclaredFiscalItemModel(
      productId: json['productId']?.toString() ?? '',
      productName: json['productName']?.toString() ?? '',
      ncm: json['ncm']?.toString() ?? '',
      quantity: json['quantity'] as int? ?? 1,
      unitPrice: (json['unitPrice'] as num?)?.toDouble() ?? 0.0,
      totalPrice: (json['totalPrice'] as num?)?.toDouble() ?? 0.0,
      weightKg: (json['weightKg'] as num?)?.toDouble() ?? 0.0,
    );
  }
}

class ShipperDeclarationModel {
  final String shipperTaxId;
  final String companyName;
  final String originState;
  final String originCity;
  final String originPostalCode;
  final List<DeclaredFiscalItemModel> declaredItems;
  final double totalDeclaredValue;
  final double declaredGrossWeightKg;
  final String declaredCfop;

  ShipperDeclarationModel({
    required this.shipperTaxId,
    required this.companyName,
    required this.originState,
    required this.originCity,
    required this.originPostalCode,
    required this.declaredItems,
    required this.totalDeclaredValue,
    required this.declaredGrossWeightKg,
    required this.declaredCfop,
  });

  Map<String, dynamic> toJson() => {
        'shipperTaxId': shipperTaxId,
        'companyName': companyName,
        'originState': originState,
        'originCity': originCity,
        'originPostalCode': originPostalCode,
        'declaredItems': declaredItems.map((i) => i.toJson()).toList(),
        'totalDeclaredValue': totalDeclaredValue,
        'declaredGrossWeightKg': declaredGrossWeightKg,
        'declaredCfop': declaredCfop,
      };
}

class ReceiverDeclarationModel {
  final String receiverTaxId;
  final String customerName;
  final String destinationState;
  final String destinationCity;
  final String destinationPostalCode;
  final String destinationAddress;
  final bool isFinalConsumer;
  final bool isTaxContributor;

  ReceiverDeclarationModel({
    required this.receiverTaxId,
    required this.customerName,
    required this.destinationState,
    required this.destinationCity,
    required this.destinationPostalCode,
    required this.destinationAddress,
    required this.isFinalConsumer,
    required this.isTaxContributor,
  });

  Map<String, dynamic> toJson() => {
        'receiverTaxId': receiverTaxId,
        'customerName': customerName,
        'destinationState': destinationState,
        'destinationCity': destinationCity,
        'destinationPostalCode': destinationPostalCode,
        'destinationAddress': destinationAddress,
        'isFinalConsumer': isFinalConsumer,
        'isTaxContributor': isTaxContributor,
      };
}

class MlFiscalValidationResultModel {
  final bool isValid;
  final double consistencyScore;
  final String riskLevel;
  final bool isInterstate;
  final String recommendedCfop;
  final double ncmClassificationScore;
  final List<String> discrepancyFlags;
  final List<String> recommendations;
  final DateTime evaluatedAt;

  MlFiscalValidationResultModel({
    required this.isValid,
    required this.consistencyScore,
    required this.riskLevel,
    required this.isInterstate,
    required this.recommendedCfop,
    required this.ncmClassificationScore,
    required this.discrepancyFlags,
    required this.recommendations,
    required this.evaluatedAt,
  });

  factory MlFiscalValidationResultModel.fromJson(Map<String, dynamic> json) {
    return MlFiscalValidationResultModel(
      isValid: json['isValid'] as bool? ?? true,
      consistencyScore: (json['consistencyScore'] as num?)?.toDouble() ?? 1.0,
      riskLevel: json['riskLevel']?.toString() ?? 'LowRisk',
      isInterstate: json['isInterstate'] as bool? ?? false,
      recommendedCfop: json['recommendedCfop']?.toString() ?? '5102',
      ncmClassificationScore: (json['ncmClassificationScore'] as num?)?.toDouble() ?? 0.95,
      discrepancyFlags: (json['discrepancyFlags'] as List<dynamic>?)?.map((e) => e.toString()).toList() ?? [],
      recommendations: (json['recommendations'] as List<dynamic>?)?.map((e) => e.toString()).toList() ?? [],
      evaluatedAt: json['evaluatedAt'] != null ? DateTime.parse(json['evaluatedAt']) : DateTime.now(),
    );
  }
}

class SimulatedFiscalInvoiceResponseModel {
  final String simulationId;
  final String accessKey;
  final String sefazMockProtocol;
  final int series;
  final int invoiceNumber;
  final String originState;
  final String destinationState;
  final String customerTaxId;
  final String customerName;
  final double totalAmount;
  final double totalTaxAmount;
  final TaxBreakdownModel taxBreakdown;
  final MlFiscalValidationResultModel mlValidation;
  final DateTime simulatedAt;
  final String xmlDigest;

  SimulatedFiscalInvoiceResponseModel({
    required this.simulationId,
    required this.accessKey,
    required this.sefazMockProtocol,
    required this.series,
    required this.invoiceNumber,
    required this.originState,
    required this.destinationState,
    required this.customerTaxId,
    required this.customerName,
    required this.totalAmount,
    required this.totalTaxAmount,
    required this.taxBreakdown,
    required this.mlValidation,
    required this.simulatedAt,
    required this.xmlDigest,
  });

  factory SimulatedFiscalInvoiceResponseModel.fromJson(Map<String, dynamic> json) {
    return SimulatedFiscalInvoiceResponseModel(
      simulationId: json['simulationId']?.toString() ?? '',
      accessKey: json['accessKey']?.toString() ?? '',
      sefazMockProtocol: json['sefazMockProtocol']?.toString() ?? '',
      series: json['series'] as int? ?? 1,
      invoiceNumber: json['invoiceNumber'] as int? ?? 900142,
      originState: json['originState']?.toString() ?? 'SP',
      destinationState: json['destinationState']?.toString() ?? 'RJ',
      customerTaxId: json['customerTaxId']?.toString() ?? '',
      customerName: json['customerName']?.toString() ?? '',
      totalAmount: (json['totalAmount'] as num?)?.toDouble() ?? 0.0,
      totalTaxAmount: (json['totalTaxAmount'] as num?)?.toDouble() ?? 0.0,
      taxBreakdown: json['taxBreakdown'] != null
          ? TaxBreakdownModel.fromJson(json['taxBreakdown'] as Map<String, dynamic>)
          : TaxBreakdownModel(icmsTotal: 0, pisTotal: 0, cofinsTotal: 0, difalTotal: 0, totalTaxes: 0, effectiveRate: 0),
      mlValidation: json['mlValidation'] != null
          ? MlFiscalValidationResultModel.fromJson(json['mlValidation'] as Map<String, dynamic>)
          : MlFiscalValidationResultModel(
              isValid: true,
              consistencyScore: 0.98,
              riskLevel: 'LowRisk',
              isInterstate: true,
              recommendedCfop: '6108',
              ncmClassificationScore: 0.95,
              discrepancyFlags: [],
              recommendations: [],
              evaluatedAt: DateTime.now()),
      simulatedAt: json['simulatedAt'] != null ? DateTime.parse(json['simulatedAt']) : DateTime.now(),
      xmlDigest: json['xmlDigest']?.toString() ?? '',
    );
  }
}

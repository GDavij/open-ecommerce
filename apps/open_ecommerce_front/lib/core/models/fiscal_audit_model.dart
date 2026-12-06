class FiscalAuditModel {
  final String id;
  final String fiscalInvoiceId;
  final DateTime auditedAt;
  final String providerName;
  final String documentType;
  final String accessKeyExtracted;
  final double totalAmountExtracted;
  final double totalTaxExtracted;
  final double icmsExtracted;
  final double pisExtracted;
  final double cofinsExtracted;
  final double confidenceScore;
  final String status;
  final String? discrepancyNotes;
  final bool isReconciled;

  FiscalAuditModel({
    required this.id,
    required this.fiscalInvoiceId,
    required this.auditedAt,
    required this.providerName,
    required this.documentType,
    required this.accessKeyExtracted,
    required this.totalAmountExtracted,
    required this.totalTaxExtracted,
    required this.icmsExtracted,
    required this.pisExtracted,
    required this.cofinsExtracted,
    required this.confidenceScore,
    required this.status,
    this.discrepancyNotes,
    required this.isReconciled,
  });

  factory FiscalAuditModel.fromJson(Map<String, dynamic> json) {
    return FiscalAuditModel(
      id: json['id']?.toString() ?? '',
      fiscalInvoiceId: json['fiscalInvoiceId']?.toString() ?? '',
      auditedAt: json['auditedAt'] != null
          ? DateTime.parse(json['auditedAt'])
          : DateTime.now(),
      providerName: json['providerName']?.toString() ?? 'AwsTextract',
      documentType: json['documentType']?.toString() ?? 'NFe_DANFE',
      accessKeyExtracted: json['accessKeyExtracted']?.toString() ?? '',
      totalAmountExtracted: (json['totalAmountExtracted'] as num?)?.toDouble() ?? 0.0,
      totalTaxExtracted: (json['totalTaxExtracted'] as num?)?.toDouble() ?? 0.0,
      icmsExtracted: (json['icmsExtracted'] as num?)?.toDouble() ?? 0.0,
      pisExtracted: (json['pisExtracted'] as num?)?.toDouble() ?? 0.0,
      cofinsExtracted: (json['cofinsExtracted'] as num?)?.toDouble() ?? 0.0,
      confidenceScore: (json['confidenceScore'] as num?)?.toDouble() ?? 0.0,
      status: json['status']?.toString() ?? 'VerifiedMatch',
      discrepancyNotes: json['discrepancyNotes']?.toString(),
      isReconciled: json['isReconciled'] as bool? ?? false,
    );
  }
}

class StandaloneDocumentAnalysisModel {
  final String accessKey;
  final String issuerTaxId;
  final String recipientTaxId;
  final double totalAmount;
  final double icmsAmount;
  final double pisAmount;
  final double cofinsAmount;
  final double totalTaxAmount;
  final double confidenceScore;
  final String documentType;
  final String provider;
  final bool isAccessKeyChecksumValid;
  final String validationMessage;

  StandaloneDocumentAnalysisModel({
    required this.accessKey,
    required this.issuerTaxId,
    required this.recipientTaxId,
    required this.totalAmount,
    required this.icmsAmount,
    required this.pisAmount,
    required this.cofinsAmount,
    required this.totalTaxAmount,
    required this.confidenceScore,
    required this.documentType,
    required this.provider,
    required this.isAccessKeyChecksumValid,
    required this.validationMessage,
  });

  factory StandaloneDocumentAnalysisModel.fromJson(Map<String, dynamic> json) {
    return StandaloneDocumentAnalysisModel(
      accessKey: json['accessKey']?.toString() ?? '',
      issuerTaxId: json['issuerTaxId']?.toString() ?? '',
      recipientTaxId: json['recipientTaxId']?.toString() ?? '',
      totalAmount: (json['totalAmount'] as num?)?.toDouble() ?? 0.0,
      icmsAmount: (json['icmsAmount'] as num?)?.toDouble() ?? 0.0,
      pisAmount: (json['pisAmount'] as num?)?.toDouble() ?? 0.0,
      cofinsAmount: (json['cofinsAmount'] as num?)?.toDouble() ?? 0.0,
      totalTaxAmount: (json['totalTaxAmount'] as num?)?.toDouble() ?? 0.0,
      confidenceScore: (json['confidenceScore'] as num?)?.toDouble() ?? 0.0,
      documentType: json['documentType']?.toString() ?? 'NFe_DANFE',
      provider: json['provider']?.toString() ?? 'AwsTextract',
      isAccessKeyChecksumValid: json['isAccessKeyChecksumValid'] as bool? ?? false,
      validationMessage: json['validationMessage']?.toString() ?? '',
    );
  }
}

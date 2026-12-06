class FiscalIntakeResultModel {
  final String shipmentId;
  final String trackingNumber;
  final String? fiscalAccessKey;
  final String fiscalIntakeStatus;
  final bool isApproved;
  final String? notes;
  final double extractedConfidence;
  final DateTime? verifiedAt;

  FiscalIntakeResultModel({
    required this.shipmentId,
    required this.trackingNumber,
    this.fiscalAccessKey,
    required this.fiscalIntakeStatus,
    required this.isApproved,
    this.notes,
    required this.extractedConfidence,
    this.verifiedAt,
  });

  factory FiscalIntakeResultModel.fromJson(Map<String, dynamic> json) {
    return FiscalIntakeResultModel(
      shipmentId: json['shipmentId']?.toString() ?? '',
      trackingNumber: json['trackingNumber']?.toString() ?? '',
      fiscalAccessKey: json['fiscalAccessKey']?.toString(),
      fiscalIntakeStatus: json['fiscalIntakeStatus']?.toString() ?? 'Pending',
      isApproved: json['isApproved'] as bool? ?? false,
      notes: json['notes']?.toString(),
      extractedConfidence: (json['extractedConfidence'] as num?)?.toDouble() ?? 0.0,
      verifiedAt: json['verifiedAt'] != null ? DateTime.tryParse(json['verifiedAt']) : null,
    );
  }
}

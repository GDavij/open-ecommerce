class TaxBreakdownModel {
  final double icmsTotal;
  final double pisTotal;
  final double cofinsTotal;
  final double difalTotal;
  final double totalTaxes;
  final double effectiveRate;

  TaxBreakdownModel({
    required this.icmsTotal,
    required this.pisTotal,
    required this.cofinsTotal,
    required this.difalTotal,
    required this.totalTaxes,
    required this.effectiveRate,
  });

  double get icmsAmount => icmsTotal;
  double get icmsRate => effectiveRate;
  double get difalAmount => difalTotal;
  double get pisAmount => pisTotal;
  double get pisRate => 0.0165;
  double get cofinsAmount => cofinsTotal;
  double get cofinsRate => 0.076;

  factory TaxBreakdownModel.fromJson(Map<String, dynamic> json) {
    return TaxBreakdownModel(
      icmsTotal: (json['icmsTotal'] as num?)?.toDouble() ?? 0.0,
      pisTotal: (json['pisTotal'] as num?)?.toDouble() ?? 0.0,
      cofinsTotal: (json['cofinsTotal'] as num?)?.toDouble() ?? 0.0,
      difalTotal: (json['difalTotal'] as num?)?.toDouble() ?? 0.0,
      totalTaxes: (json['totalTaxes'] as num?)?.toDouble() ?? 0.0,
      effectiveRate: (json['effectiveRate'] as num?)?.toDouble() ?? 0.0,
    );
  }
}

class InvoiceItemModel {
  final String id;
  final String productName;
  final String ncm;
  final int quantity;
  final double unitPrice;
  final double totalPrice;
  final double icmsRate;

  InvoiceItemModel({
    required this.id,
    required this.productName,
    required this.ncm,
    required this.quantity,
    required this.unitPrice,
    required this.totalPrice,
    required this.icmsRate,
  });

  String get description => productName;
  String get sku => id.length > 8 ? id.substring(0, 8) : id;
  String get cfop => '5102';

  factory InvoiceItemModel.fromJson(Map<String, dynamic> json) {
    return InvoiceItemModel(
      id: json['id']?.toString() ?? '',
      productName: json['productName']?.toString() ?? '',
      ncm: json['ncm']?.toString() ?? '',
      quantity: json['quantity'] as int? ?? 1,
      unitPrice: (json['unitPrice'] as num?)?.toDouble() ?? 0.0,
      totalPrice: (json['totalPrice'] as num?)?.toDouble() ?? 0.0,
      icmsRate: (json['icmsRate'] as num?)?.toDouble() ?? 0.0,
    );
  }
}

class InvoiceModel {
  final String id;
  final String orderId;
  final int series;
  final int invoiceNumber;
  final String accessKey;
  final String? sefazProtocol;
  final String status;
  final double totalAmount;
  final double totalTaxAmount;
  final String originState;
  final String destinationState;
  final String customerTaxId;
  final String customerName;
  final DateTime issuedAt;
  final DateTime? authorizedAt;
  final TaxBreakdownModel taxBreakdown;
  final List<InvoiceItemModel> items;

  InvoiceModel({
    required this.id,
    required this.orderId,
    required this.series,
    required this.invoiceNumber,
    required this.accessKey,
    this.sefazProtocol,
    required this.status,
    required this.totalAmount,
    required this.totalTaxAmount,
    required this.originState,
    required this.destinationState,
    required this.customerTaxId,
    required this.customerName,
    required this.issuedAt,
    this.authorizedAt,
    required this.taxBreakdown,
    this.items = const [],
  });

  int get number => invoiceNumber;
  String get recipientName => customerName;
  String get recipientTaxId => customerTaxId;

  factory InvoiceModel.fromJson(Map<String, dynamic> json) {
    return InvoiceModel(
      id: json['id']?.toString() ?? '',
      orderId: json['orderId']?.toString() ?? '',
      series: json['series'] as int? ?? 1,
      invoiceNumber: json['invoiceNumber'] as int? ?? 0,
      accessKey: json['accessKey']?.toString() ?? '',
      sefazProtocol: json['sefazProtocol']?.toString(),
      status: json['status']?.toString() ?? 'PendingAuthorization',
      totalAmount: (json['totalAmount'] as num?)?.toDouble() ?? 0.0,
      totalTaxAmount: (json['totalTaxAmount'] as num?)?.toDouble() ?? 0.0,
      originState: json['originState']?.toString() ?? 'SP',
      destinationState: json['destinationState']?.toString() ?? 'SP',
      customerTaxId: json['customerTaxId']?.toString() ?? '',
      customerName: json['customerName']?.toString() ?? '',
      issuedAt: json['issuedAt'] != null
          ? DateTime.parse(json['issuedAt'])
          : DateTime.now(),
      authorizedAt: json['authorizedAt'] != null
          ? DateTime.tryParse(json['authorizedAt'])
          : null,
      taxBreakdown: json['taxBreakdown'] != null
          ? TaxBreakdownModel.fromJson(json['taxBreakdown'] as Map<String, dynamic>)
          : TaxBreakdownModel(
              icmsTotal: 0, pisTotal: 0, cofinsTotal: 0, difalTotal: 0, totalTaxes: 0, effectiveRate: 0),
      items: (json['items'] as List<dynamic>?)
              ?.map((item) => InvoiceItemModel.fromJson(item as Map<String, dynamic>))
              .toList() ??
          [],
    );
  }
}

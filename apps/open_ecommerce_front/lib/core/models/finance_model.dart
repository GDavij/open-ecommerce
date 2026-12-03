class DepartmentBudgetModel {
  final String sector;
  final int year;
  final int month;
  final double allocatedAmount;
  final double committedAmount;
  final double spentAmount;
  final double remainingAmount;

  const DepartmentBudgetModel({
    required this.sector,
    required this.year,
    required this.month,
    required this.allocatedAmount,
    required this.committedAmount,
    required this.spentAmount,
    required this.remainingAmount,
  });

  double get utilizationRatio => allocatedAmount > 0 ? (spentAmount + committedAmount) / allocatedAmount : 0.0;

  factory DepartmentBudgetModel.fromJson(Map<String, dynamic> json) {
    final allocated = (json['allocatedAmount'] as num?)?.toDouble() ?? 0.0;
    final committed = (json['committedAmount'] as num?)?.toDouble() ?? 0.0;
    final spent = (json['spentAmount'] as num?)?.toDouble() ?? 0.0;
    return DepartmentBudgetModel(
      sector: json['sector']?.toString() ?? 'Department',
      year: (json['year'] as num?)?.toInt() ?? 2026,
      month: (json['month'] as num?)?.toInt() ?? 11,
      allocatedAmount: allocated,
      committedAmount: committed,
      spentAmount: spent,
      remainingAmount: (json['remainingAmount'] as num?)?.toDouble() ?? (allocated - spent - committed),
    );
  }
}

class RestockOrderSummaryModel {
  final String id;
  final String orderCode;
  final String supplierName;
  final String supplierCnpj;
  final double totalEstimatedAmount;
  final String status;
  final DateTime requestedAt;
  final String requestedBy;
  final String justification;
  final int totalItems;

  const RestockOrderSummaryModel({
    required this.id,
    required this.orderCode,
    required this.supplierName,
    required this.supplierCnpj,
    required this.totalEstimatedAmount,
    required this.status,
    required this.requestedAt,
    required this.requestedBy,
    required this.justification,
    required this.totalItems,
  });

  bool get isPending => status.toUpperCase().contains('PENDING');
  bool get isApproved => !isPending && (status.toUpperCase().contains('AUTHOR') || status.toUpperCase().contains('APPROV'));
  bool get isDenied => status.toUpperCase().contains('DENI') || status.toUpperCase().contains('REJECT');

  factory RestockOrderSummaryModel.fromJson(Map<String, dynamic> json) {
    return RestockOrderSummaryModel(
      id: json['id']?.toString() ?? '',
      orderCode: json['orderCode']?.toString() ?? 'RO-2026-0001',
      supplierName: json['supplierName']?.toString() ?? 'Supplier Co',
      supplierCnpj: json['supplierCnpj']?.toString() ?? '00.000.000/0001-00',
      totalEstimatedAmount: (json['totalEstimatedAmount'] as num?)?.toDouble() ?? 0.0,
      status: json['status']?.toString() ?? 'PENDING',
      requestedAt: json['requestedAt'] != null
          ? DateTime.tryParse(json['requestedAt'].toString()) ?? DateTime.now()
          : DateTime.now(),
      requestedBy: json['requestedBy']?.toString() ?? 'Warehouse Lead',
      justification: json['justification']?.toString() ?? 'Seasonal demand replenishment',
      totalItems: (json['totalItems'] as num?)?.toInt() ?? 1,
    );
  }
}

class VendorInvoiceModel {
  final String id;
  final String invoiceNumber;
  final String supplierName;
  final String nfeKey;
  final double grossAmount;
  final double netAmount;
  final double taxWithheld;
  final DateTime issueDate;
  final DateTime dueDate;
  final String paymentStatus;

  const VendorInvoiceModel({
    required this.id,
    required this.invoiceNumber,
    required this.supplierName,
    required this.nfeKey,
    required this.grossAmount,
    required this.netAmount,
    required this.taxWithheld,
    required this.issueDate,
    required this.dueDate,
    required this.paymentStatus,
  });

  bool get isSettled => paymentStatus.toUpperCase() == 'SETTLED' || paymentStatus.toUpperCase() == 'PAID';

  factory VendorInvoiceModel.fromJson(Map<String, dynamic> json) {
    return VendorInvoiceModel(
      id: json['id']?.toString() ?? '',
      invoiceNumber: json['invoiceNumber']?.toString() ?? 'NF-000000',
      supplierName: json['supplierName']?.toString() ?? 'Vendor Co',
      nfeKey: json['nfeKey']?.toString() ?? '35260112345678000190550010000001011000000014',
      grossAmount: (json['grossAmount'] as num?)?.toDouble() ?? 0.0,
      netAmount: (json['netAmount'] as num?)?.toDouble() ?? 0.0,
      taxWithheld: (json['taxWithheld'] as num?)?.toDouble() ?? 0.0,
      issueDate: json['issueDate'] != null
          ? DateTime.tryParse(json['issueDate'].toString()) ?? DateTime.now()
          : DateTime.now(),
      dueDate: json['dueDate'] != null
          ? DateTime.tryParse(json['dueDate'].toString()) ?? DateTime.now().add(const Duration(days: 30))
          : DateTime.now().add(const Duration(days: 30)),
      paymentStatus: json['paymentStatus']?.toString() ?? 'PENDING',
    );
  }
}


class DailyCashFlowEntry {
  final String date;
  final double inflowAmount;
  final String inflowDescription;
  final double outflowAmount;
  final String outflowDescription;
  final double netDay;
  final double cumulativeBalance;

  const DailyCashFlowEntry({
    required this.date,
    required this.inflowAmount,
    required this.inflowDescription,
    required this.outflowAmount,
    required this.outflowDescription,
    required this.netDay,
    required this.cumulativeBalance,
  });

  factory DailyCashFlowEntry.fromJson(Map<String, dynamic> json) {
    return DailyCashFlowEntry(
      date: json['date'] as String? ?? '',
      inflowAmount: (json['inflowAmount'] as num?)?.toDouble() ?? 0.0,
      inflowDescription: json['inflowDescription'] as String? ?? '',
      outflowAmount: (json['outflowAmount'] as num?)?.toDouble() ?? 0.0,
      outflowDescription: json['outflowDescription'] as String? ?? '',
      netDay: (json['netDay'] as num?)?.toDouble() ?? 0.0,
      cumulativeBalance: (json['cumulativeBalance'] as num?)?.toDouble() ?? 0.0,
    );
  }
}

class CashFlowProjectionModel {
  final double projected30DayInflow;
  final double projected30DayOutflow;
  final double netCashFlow;
  final int cashRunwayDays;
  final double liquidityRatio;
  final List<DailyCashFlowEntry> dailyEntries;

  const CashFlowProjectionModel({
    required this.projected30DayInflow,
    required this.projected30DayOutflow,
    required this.netCashFlow,
    required this.cashRunwayDays,
    required this.liquidityRatio,
    required this.dailyEntries,
  });

  factory CashFlowProjectionModel.fromJson(Map<String, dynamic> json) {
    final entries = (json['dailyEntries'] as List<dynamic>?)
            ?.map((e) => DailyCashFlowEntry.fromJson(e as Map<String, dynamic>))
            .toList() ??
        [];
    return CashFlowProjectionModel(
      projected30DayInflow: (json['projected30DayInflow'] as num?)?.toDouble() ?? 0.0,
      projected30DayOutflow: (json['projected30DayOutflow'] as num?)?.toDouble() ?? 0.0,
      netCashFlow: (json['netCashFlow'] as num?)?.toDouble() ?? 0.0,
      cashRunwayDays: json['cashRunwayDays'] as int? ?? 90,
      liquidityRatio: (json['liquidityRatio'] as num?)?.toDouble() ?? 1.5,
      dailyEntries: entries,
    );
  }
}

class TaxSettlementGuideModel {
  final String id;
  final String guideCode;
  final String taxType; // GNRE_DIFAL, DARF_FEDERAL, ICMS_ST, ISSQN
  final String description;
  final String competenceMonth;
  final String dueDate;
  final double amount;
  final String status; // OPEN, PAID, OVERDUE
  final String authProtocol;
  final String barcode;

  const TaxSettlementGuideModel({
    required this.id,
    required this.guideCode,
    required this.taxType,
    required this.description,
    required this.competenceMonth,
    required this.dueDate,
    required this.amount,
    required this.status,
    required this.authProtocol,
    required this.barcode,
  });

  bool get isPaid => status == 'PAID';

  factory TaxSettlementGuideModel.fromJson(Map<String, dynamic> json) {
    return TaxSettlementGuideModel(
      id: json['id'] as String? ?? '',
      guideCode: json['guideCode'] as String? ?? '',
      taxType: json['taxType'] as String? ?? 'GNRE_DIFAL',
      description: json['description'] as String? ?? 'Guia Fiscal SEFAZ',
      competenceMonth: json['competenceMonth'] as String? ?? '11/2026',
      dueDate: json['dueDate'] as String? ?? '2026-11-20',
      amount: (json['amount'] as num?)?.toDouble() ?? 0.0,
      status: json['status'] as String? ?? 'OPEN',
      authProtocol: json['authProtocol'] as String? ?? '',
      barcode: json['barcode'] as String? ?? '85830000001-4 28400179261-1 10500100000-8 00000000000-0',
    );
  }
}

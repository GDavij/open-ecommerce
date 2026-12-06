enum SagaStep {
  cartPlaced,
  stockReserved,
  paymentSettled,
  fiscalAuthorized,
  dispatched,
  delivered,
  cancelled,
}

class OrderItemModel {
  final String id;
  final String sku;
  final String productName;
  final double unitPrice;
  final int quantity;
  final double totalPrice;

  const OrderItemModel({
    required this.id,
    required this.sku,
    required this.productName,
    required this.unitPrice,
    required this.quantity,
    required this.totalPrice,
  });

  factory OrderItemModel.fromJson(Map<String, dynamic> json) {
    return OrderItemModel(
      id: json['id']?.toString() ?? '',
      sku: json['sku']?.toString() ?? 'SKU-${json['id']?.toString().substring(0, 6).toUpperCase() ?? "0000"}',
      productName: json['productName']?.toString() ?? 'Enterprise SKU Item',
      unitPrice: (json['unitPrice'] as num?)?.toDouble() ?? 0.0,
      quantity: (json['quantity'] as num?)?.toInt() ?? 1,
      totalPrice: (json['totalPrice'] as num?)?.toDouble() ?? 0.0,
    );
  }
}

class OrderModel {
  final String id;
  final String customerId;
  final String orderNumber;
  final String customerName;
  final String customerEmail;
  final bool isVip;
  final String shippingAddress;
  final String status;
  final String paymentStatus;
  final String paymentMethod;
  final String fulfillmentStatus;
  final double totalAmount;
  final DateTime createdAt;
  final String trackingNumber;
  final String invoiceKey;
  final SagaStep sagaStep;
  final List<OrderItemModel> items;

  const OrderModel({
    required this.id,
    this.customerId = '',
    required this.orderNumber,
    required this.customerName,
    required this.customerEmail,
    required this.isVip,
    required this.shippingAddress,
    required this.status,
    required this.paymentStatus,
    required this.paymentMethod,
    required this.fulfillmentStatus,
    required this.totalAmount,
    required this.createdAt,
    required this.trackingNumber,
    required this.invoiceKey,
    required this.sagaStep,
    required this.items,
  });

  factory OrderModel.fromJson(Map<String, dynamic> json) {
    final itemsList = (json['items'] as List<dynamic>?)
            ?.map((e) => OrderItemModel.fromJson(e as Map<String, dynamic>))
            .toList() ??
        [];

    return OrderModel(
      id: json['id']?.toString() ?? '',
      customerId: json['customerId']?.toString() ?? '',
      orderNumber: json['orderNumber']?.toString() ?? 'OE-ORD-0000',
      customerName: json['customerName']?.toString() ?? 'Customer',
      customerEmail: json['customerEmail']?.toString() ?? 'customer@domain.com',
      isVip: json['isVip'] == true || ((json['totalAmount'] as num?)?.toDouble() ?? 0) >= 10000.0,
      shippingAddress: json['shippingAddress']?.toString() ?? 'São Paulo, SP',
      status: json['status']?.toString() ?? 'PENDING',
      paymentStatus: json['paymentStatus']?.toString() ?? 'UNPAID',
      paymentMethod: json['paymentMethod']?.toString() ?? 'PIX_INSTANT',
      fulfillmentStatus: json['fulfillmentStatus']?.toString() ?? 'PROCESSING',
      totalAmount: (json['totalAmount'] as num?)?.toDouble() ?? 0.0,
      createdAt: json['createdAt'] != null
          ? DateTime.tryParse(json['createdAt'].toString()) ?? DateTime.now()
          : DateTime.now(),
      trackingNumber: json['trackingNumber']?.toString() ?? 'OE-BR-000000',
      invoiceKey: json['invoiceKey']?.toString() ?? '35260112345678000190550010000001011000000014',
      sagaStep: _parseSagaStep(json['status']?.toString()),
      items: itemsList,
    );
  }

  static SagaStep _parseSagaStep(String? status) {
    switch (status?.toUpperCase()) {
      case 'DELIVERED':
        return SagaStep.delivered;
      case 'IN_TRANSIT':
      case 'DISPATCHED':
        return SagaStep.dispatched;
      case 'FISCAL_AUTHORIZED':
        return SagaStep.fiscalAuthorized;
      case 'PAID':
        return SagaStep.paymentSettled;
      case 'STOCK_RESERVED':
        return SagaStep.stockReserved;
      case 'CANCELLED':
        return SagaStep.cancelled;
      default:
        return SagaStep.cartPlaced;
    }
  }
}

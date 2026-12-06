class StockProductModel {
  final String id;
  final String name;
  final String? description;
  final String? sku;
  final String ean;
  final double price;
  final int stockUnitCount;
  final int reservedUnitCount;
  final int availableStock;
  final String brand;
  final String? supplier;

  const StockProductModel({
    required this.id,
    required this.name,
    this.description,
    this.sku,
    required this.ean,
    required this.price,
    required this.stockUnitCount,
    required this.reservedUnitCount,
    required this.availableStock,
    required this.brand,
    this.supplier,
  });

  factory StockProductModel.fromJson(Map<String, dynamic> json) {
    return StockProductModel(
      id: json['id'] as String? ?? '',
      name: json['name'] as String? ?? '',
      description: json['description'] as String?,
      sku: json['sku'] as String?,
      ean: json['ean'] as String? ?? '',
      price: (json['price'] as num?)?.toDouble() ?? 0.0,
      stockUnitCount: (json['stockUnitCount'] as num?)?.toInt() ?? 0,
      reservedUnitCount: (json['reservedUnitCount'] as num?)?.toInt() ?? 0,
      availableStock: (json['availableStock'] as num?)?.toInt() ?? 0,
      brand: json['brand'] as String? ?? 'OpenEcommerce',
      supplier: json['supplier'] as String?,
    );
  }

  Map<String, dynamic> toJson() => {
    'id': id,
    'name': name,
    'description': description,
    'sku': sku,
    'ean': ean,
    'price': price,
    'stockUnitCount': stockUnitCount,
    'reservedUnitCount': reservedUnitCount,
    'availableStock': availableStock,
    'brand': brand,
    'supplier': supplier,
  };
}

class StockRestockOrderModel {
  final String id;
  final String status;
  final double totalExpectedCost;
  final DateTime createdAt;
  final int itemsCount;

  const StockRestockOrderModel({
    required this.id,
    required this.status,
    required this.totalExpectedCost,
    required this.createdAt,
    required this.itemsCount,
  });

  factory StockRestockOrderModel.fromJson(Map<String, dynamic> json) {
    return StockRestockOrderModel(
      id: json['id'] as String? ?? '',
      status: json['status'] as String? ?? 'Pending',
      totalExpectedCost: (json['totalExpectedCost'] as num?)?.toDouble() ?? 0.0,
      createdAt: json['createdAt'] != null
          ? DateTime.tryParse(json['createdAt'].toString()) ?? DateTime.now()
          : DateTime.now(),
      itemsCount: (json['itemsCount'] as num?)?.toInt() ?? 0,
    );
  }

  Map<String, dynamic> toJson() => {
    'id': id,
    'status': status,
    'totalExpectedCost': totalExpectedCost,
    'createdAt': createdAt.toIso8601String(),
    'itemsCount': itemsCount,
  };
}

class StockCatalogSummaryModel {
  final List<StockProductModel> products;
  final List<StockRestockOrderModel> restockOrders;
  final int totalInventoryUnits;
  final int totalReservedUnits;
  final int totalAvailableUnits;
  final double totalCatalogValueBrl;

  const StockCatalogSummaryModel({
    required this.products,
    required this.restockOrders,
    required this.totalInventoryUnits,
    required this.totalReservedUnits,
    required this.totalAvailableUnits,
    required this.totalCatalogValueBrl,
  });

  factory StockCatalogSummaryModel.fromJson(Map<String, dynamic> json) {
    final rawProducts = json['products'] as List<dynamic>? ?? [];
    final rawRestocks = json['restockOrders'] as List<dynamic>? ?? [];

    return StockCatalogSummaryModel(
      products: rawProducts
          .map((e) => StockProductModel.fromJson(e as Map<String, dynamic>))
          .toList(),
      restockOrders: rawRestocks
          .map((e) => StockRestockOrderModel.fromJson(e as Map<String, dynamic>))
          .toList(),
      totalInventoryUnits: (json['totalInventoryUnits'] as num?)?.toInt() ?? 0,
      totalReservedUnits: (json['totalReservedUnits'] as num?)?.toInt() ?? 0,
      totalAvailableUnits: (json['totalAvailableUnits'] as num?)?.toInt() ?? 0,
      totalCatalogValueBrl: (json['totalCatalogValueBrl'] as num?)?.toDouble() ?? 0.0,
    );
  }

  Map<String, dynamic> toJson() => {
    'products': products.map((e) => e.toJson()).toList(),
    'restockOrders': restockOrders.map((e) => e.toJson()).toList(),
    'totalInventoryUnits': totalInventoryUnits,
    'totalReservedUnits': totalReservedUnits,
    'totalAvailableUnits': totalAvailableUnits,
    'totalCatalogValueBrl': totalCatalogValueBrl,
  };
}

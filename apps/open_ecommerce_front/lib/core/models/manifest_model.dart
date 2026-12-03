class DeliveryManifestStopModel {
  final String id;
  final String shipmentId;
  final int sequenceOrder;
  final bool isCompleted;
  final DateTime? completedAt;
  final String? address;
  final String? recipientName;
  final String? trackingNumber;

  const DeliveryManifestStopModel({
    required this.id,
    required this.shipmentId,
    required this.sequenceOrder,
    required this.isCompleted,
    this.completedAt,
    this.address,
    this.recipientName,
    this.trackingNumber,
  });

  factory DeliveryManifestStopModel.fromJson(Map<String, dynamic> json) {
    return DeliveryManifestStopModel(
      id: json['id'] as String? ?? '',
      shipmentId: json['shipmentId'] as String? ?? '',
      sequenceOrder: json['sequenceOrder'] as int? ?? 1,
      isCompleted: json['isCompleted'] as bool? ?? false,
      completedAt: json['completedAt'] != null ? DateTime.tryParse(json['completedAt'] as String) : null,
      address: json['address'] as String?,
      recipientName: json['recipientName'] as String?,
      trackingNumber: json['trackingNumber'] as String?,
    );
  }

  Map<String, dynamic> toJson() => {
    'id': id,
    'shipmentId': shipmentId,
    'sequenceOrder': sequenceOrder,
    'isCompleted': isCompleted,
    'completedAt': completedAt?.toIso8601String(),
    'address': address,
    'recipientName': recipientName,
    'trackingNumber': trackingNumber,
  };
}

class DeliveryManifestModel {
  final String id;
  final String manifestNumber;
  final String courierId;
  final String status;
  final DateTime? dispatchedAt;
  final DateTime? completedAt;
  final String? notes;
  final int totalStops;
  final int completedStops;
  final List<DeliveryManifestStopModel> stops;
  final DateTime createdAt;

  const DeliveryManifestModel({
    required this.id,
    required this.manifestNumber,
    required this.courierId,
    required this.status,
    this.dispatchedAt,
    this.completedAt,
    this.notes,
    required this.totalStops,
    required this.completedStops,
    required this.stops,
    required this.createdAt,
  });

  double get progressPercentage => totalStops > 0 ? (completedStops / totalStops) : 0.0;

  factory DeliveryManifestModel.fromJson(Map<String, dynamic> json) {
    final rawStops = json['stops'] as List<dynamic>? ?? [];
    return DeliveryManifestModel(
      id: json['id'] as String? ?? '',
      manifestNumber: json['manifestNumber'] as String? ?? 'MAN-00000000',
      courierId: json['courierId'] as String? ?? '',
      status: json['status'] as String? ?? 'Draft',
      dispatchedAt: json['dispatchedAt'] != null ? DateTime.tryParse(json['dispatchedAt'] as String) : null,
      completedAt: json['completedAt'] != null ? DateTime.tryParse(json['completedAt'] as String) : null,
      notes: json['notes'] as String?,
      totalStops: json['totalStops'] as int? ?? rawStops.length,
      completedStops: json['completedStops'] as int? ?? rawStops.where((s) => s['isCompleted'] == true).length,
      stops: rawStops.map((s) => DeliveryManifestStopModel.fromJson(s as Map<String, dynamic>)).toList(),
      createdAt: json['createdAt'] != null ? DateTime.parse(json['createdAt'] as String) : DateTime.now(),
    );
  }

  Map<String, dynamic> toJson() => {
    'id': id,
    'manifestNumber': manifestNumber,
    'courierId': courierId,
    'status': status,
    'dispatchedAt': dispatchedAt?.toIso8601String(),
    'completedAt': completedAt?.toIso8601String(),
    'notes': notes,
    'totalStops': totalStops,
    'completedStops': completedStops,
    'stops': stops.map((s) => s.toJson()).toList(),
    'createdAt': createdAt.toIso8601String(),
  };
}

class WaypointModel {
  final String id;
  final double latitude;
  final double longitude;
  final double? speed;
  final double? heading;
  final DateTime recordedAt;

  WaypointModel({
    required this.id,
    required this.latitude,
    required this.longitude,
    this.speed,
    this.heading,
    required this.recordedAt,
  });

  factory WaypointModel.fromJson(Map<String, dynamic> json) {
    return WaypointModel(
      id: json['id']?.toString() ?? '',
      latitude: (json['latitude'] as num).toDouble(),
      longitude: (json['longitude'] as num).toDouble(),
      speed: (json['speed'] as num?)?.toDouble(),
      heading: (json['heading'] as num?)?.toDouble(),
      recordedAt: json['recordedAt'] != null
          ? DateTime.parse(json['recordedAt'])
          : DateTime.now(),
    );
  }
}

class ShipmentModel {
  final String id;
  final String orderId;
  final String trackingNumber;
  final String deliveryVerificationCode;
  final String status;
  final String carrierName;
  final String? courierId;
  final String? fiscalAccessKey;
  final String fiscalIntakeStatus;
  final int deliveryAttemptsCount;
  final String? lastDeliveryFailureReason;
  final String? lastDeliveryFailureNotes;
  final String? deliveryProofPhotoUrl;
  final String? destinationAddress;
  final DateTime? estimatedDeliveryTime;
  final DateTime? deliveredAt;
  final DateTime createdAt;
  final List<WaypointModel> routeHistory;

  ShipmentModel({
    required this.id,
    required this.orderId,
    required this.trackingNumber,
    required this.deliveryVerificationCode,
    required this.status,
    required this.carrierName,
    this.courierId,
    this.fiscalAccessKey,
    this.fiscalIntakeStatus = 'Pending',
    this.deliveryAttemptsCount = 0,
    this.lastDeliveryFailureReason,
    this.lastDeliveryFailureNotes,
    this.deliveryProofPhotoUrl,
    this.destinationAddress,
    this.estimatedDeliveryTime,
    this.deliveredAt,
    required this.createdAt,
    this.routeHistory = const [],
  });

  factory ShipmentModel.fromJson(Map<String, dynamic> json) {
    return ShipmentModel(
      id: json['id']?.toString() ?? '',
      orderId: json['orderId']?.toString() ?? '',
      trackingNumber: json['trackingNumber']?.toString() ?? '',
      deliveryVerificationCode: json['deliveryVerificationCode']?.toString() ?? '',
      status: json['status']?.toString() ?? 'Preparing',
      carrierName: json['carrierName']?.toString() ?? '',
      courierId: json['courierId']?.toString(),
      fiscalAccessKey: json['fiscalAccessKey']?.toString(),
      fiscalIntakeStatus: json['fiscalIntakeStatus']?.toString() ?? 'Pending',
      deliveryAttemptsCount: (json['deliveryAttemptsCount'] as num?)?.toInt() ?? 0,
      lastDeliveryFailureReason: json['lastDeliveryFailureReason']?.toString(),
      lastDeliveryFailureNotes: json['lastDeliveryFailureNotes']?.toString(),
      deliveryProofPhotoUrl: json['deliveryProofPhotoUrl']?.toString(),
      destinationAddress: json['destinationAddress']?.toString(),
      estimatedDeliveryTime: json['estimatedDeliveryTime'] != null
          ? DateTime.tryParse(json['estimatedDeliveryTime'])
          : null,
      deliveredAt: json['deliveredAt'] != null
          ? DateTime.tryParse(json['deliveredAt'])
          : null,
      createdAt: json['createdAt'] != null
          ? DateTime.parse(json['createdAt'])
          : DateTime.now(),
      routeHistory: (json['routeHistory'] as List<dynamic>?)
              ?.map((w) => WaypointModel.fromJson(w as Map<String, dynamic>))
              .toList() ??
          [],
    );
  }
}

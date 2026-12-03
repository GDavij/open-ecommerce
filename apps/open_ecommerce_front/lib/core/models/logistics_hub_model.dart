class LogisticsHubModel {
  final String id;
  final String code;
  final String name;
  final String type;
  final String status;
  final String street;
  final String number;
  final String neighborhood;
  final String city;
  final String state;
  final String postalCode;
  final double latitude;
  final double longitude;
  final int capacityUnits;
  final int currentInventoryUnits;
  final int totalDockDoors;
  final int activeDockDoors;
  final int assignedFleetCount;
  final int throughputPerHour;
  final double coverageRadiusKm;
  final double utilizationPercentage;
  final DateTime createdAt;
  final DateTime? updatedAt;

  const LogisticsHubModel({
    required this.id,
    required this.code,
    required this.name,
    required this.type,
    required this.status,
    required this.street,
    required this.number,
    required this.neighborhood,
    required this.city,
    required this.state,
    required this.postalCode,
    required this.latitude,
    required this.longitude,
    required this.capacityUnits,
    required this.currentInventoryUnits,
    required this.totalDockDoors,
    required this.activeDockDoors,
    required this.assignedFleetCount,
    required this.throughputPerHour,
    required this.coverageRadiusKm,
    required this.utilizationPercentage,
    required this.createdAt,
    this.updatedAt,
  });

  factory LogisticsHubModel.fromJson(Map<String, dynamic> json) {
    return LogisticsHubModel(
      id: json['id'] as String? ?? '',
      code: json['code'] as String? ?? '',
      name: json['name'] as String? ?? '',
      type: json['type'] as String? ?? 'DistributionCenter',
      status: json['status'] as String? ?? 'Active',
      street: json['street'] as String? ?? '',
      number: json['number'] as String? ?? '',
      neighborhood: json['neighborhood'] as String? ?? '',
      city: json['city'] as String? ?? '',
      state: json['state'] as String? ?? 'SP',
      postalCode: json['postalCode'] as String? ?? '',
      latitude: (json['latitude'] as num?)?.toDouble() ?? 0.0,
      longitude: (json['longitude'] as num?)?.toDouble() ?? 0.0,
      capacityUnits: (json['capacityUnits'] as num?)?.toInt() ?? 0,
      currentInventoryUnits: (json['currentInventoryUnits'] as num?)?.toInt() ?? 0,
      totalDockDoors: (json['totalDockDoors'] as num?)?.toInt() ?? 0,
      activeDockDoors: (json['activeDockDoors'] as num?)?.toInt() ?? 0,
      assignedFleetCount: (json['assignedFleetCount'] as num?)?.toInt() ?? 0,
      throughputPerHour: (json['throughputPerHour'] as num?)?.toInt() ?? 0,
      coverageRadiusKm: (json['coverageRadiusKm'] as num?)?.toDouble() ?? 0.0,
      utilizationPercentage: (json['utilizationPercentage'] as num?)?.toDouble() ?? 0.0,
      createdAt: json['createdAt'] != null
          ? DateTime.tryParse(json['createdAt'] as String) ?? DateTime.now()
          : DateTime.now(),
      updatedAt: json['updatedAt'] != null
          ? DateTime.tryParse(json['updatedAt'] as String)
          : null,
    );
  }

  Map<String, dynamic> toJson() {
    return {
      'id': id,
      'code': code,
      'name': name,
      'type': type,
      'status': status,
      'street': street,
      'number': number,
      'neighborhood': neighborhood,
      'city': city,
      'state': state,
      'postalCode': postalCode,
      'latitude': latitude,
      'longitude': longitude,
      'capacityUnits': capacityUnits,
      'currentInventoryUnits': currentInventoryUnits,
      'totalDockDoors': totalDockDoors,
      'activeDockDoors': activeDockDoors,
      'assignedFleetCount': assignedFleetCount,
      'throughputPerHour': throughputPerHour,
      'coverageRadiusKm': coverageRadiusKm,
      'utilizationPercentage': utilizationPercentage,
      'createdAt': createdAt.toIso8601String(),
      'updatedAt': updatedAt?.toIso8601String(),
    };
  }

  String get fullAddress => '$street, $number - $neighborhood, $city - $state';
}

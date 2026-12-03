class TenantModel {
  final String id;
  final String name;
  final String slug;
  final int planTier; // 0: Starter, 1: Pro, 2: Enterprise
  final int status; // 0: Active, 1: Trial, 2: Suspended
  final String? customDomain;
  final int maxMonthlyShipments;
  final int maxLogisticsHubs;
  final bool enable3dDigitalTwin;
  final bool enableCustomWebhooks;
  final DateTime createdAt;
  final String contactEmail;

  const TenantModel({
    required this.id,
    required this.name,
    required this.slug,
    required this.planTier,
    required this.status,
    this.customDomain,
    required this.maxMonthlyShipments,
    required this.maxLogisticsHubs,
    required this.enable3dDigitalTwin,
    required this.enableCustomWebhooks,
    required this.createdAt,
    required this.contactEmail,
  });

  String get tierName => switch (planTier) {
        0 => 'Starter',
        1 => 'Professional',
        2 => 'Enterprise',
        _ => 'Custom',
      };
  String get planTierName => tierName;

  factory TenantModel.fromJson(Map<String, dynamic> json) {
    return TenantModel(
      id: json['id'] as String? ?? '',
      name: json['name'] as String? ?? '',
      slug: json['slug'] as String? ?? '',
      planTier: (json['planTier'] as num?)?.toInt() ?? 0,
      status: (json['status'] as num?)?.toInt() ?? 0,
      customDomain: json['customDomain'] as String?,
      maxMonthlyShipments: (json['maxMonthlyShipments'] as num?)?.toInt() ?? 150,
      maxLogisticsHubs: (json['maxLogisticsHubs'] as num?)?.toInt() ?? 1,
      enable3dDigitalTwin: json['enable3dDigitalTwin'] as bool? ?? false,
      enableCustomWebhooks: json['enableCustomWebhooks'] as bool? ?? false,
      createdAt: json['createdAt'] != null
          ? DateTime.tryParse(json['createdAt'].toString()) ?? DateTime.now()
          : DateTime.now(),
      contactEmail: json['contactEmail'] as String? ?? '',
    );
  }

  Map<String, dynamic> toJson() => {
        'id': id,
        'name': name,
        'slug': slug,
        'planTier': planTier,
        'status': status,
        'customDomain': customDomain,
        'maxMonthlyShipments': maxMonthlyShipments,
        'maxLogisticsHubs': maxLogisticsHubs,
        'enable3dDigitalTwin': enable3dDigitalTwin,
        'enableCustomWebhooks': enableCustomWebhooks,
        'createdAt': createdAt.toIso8601String(),
        'contactEmail': contactEmail,
      };
}

class SaasPlanModel {
  final int tier;
  final String name;
  final double monthlyPriceBrl;
  final int maxShipments;
  final int maxHubs;
  final bool enable3dMap;
  final bool enableWebhooks;
  final bool dedicatedSla;
  final List<String> highlightFeatures;

  const SaasPlanModel({
    required this.tier,
    required this.name,
    required this.monthlyPriceBrl,
    required this.maxShipments,
    required this.maxHubs,
    required this.enable3dMap,
    required this.enableWebhooks,
    required this.dedicatedSla,
    required this.highlightFeatures,
  });

  factory SaasPlanModel.fromJson(Map<String, dynamic> json) {
    return SaasPlanModel(
      tier: (json['tier'] as num?)?.toInt() ?? 0,
      name: json['name'] as String? ?? '',
      monthlyPriceBrl: (json['monthlyPriceBrl'] as num?)?.toDouble() ?? 0.0,
      maxShipments: (json['maxShipments'] as num?)?.toInt() ?? 0,
      maxHubs: (json['maxHubs'] as num?)?.toInt() ?? 0,
      enable3dMap: json['enable3dMap'] as bool? ?? false,
      enableWebhooks: json['enableWebhooks'] as bool? ?? false,
      dedicatedSla: json['dedicatedSla'] as bool? ?? false,
      highlightFeatures: (json['highlightFeatures'] as List<dynamic>?)
              ?.map((e) => e.toString())
              .toList() ??
          [],
    );
  }
}

class SaasSubscriptionModel {
  final TenantModel tenant;
  final SaasPlanModel plan;
  final int currentMonthShipments;
  final int currentMonthInvoices;
  final int activeHubsCount;
  final int totalApiRequests;
  final double monthlyRecurringRevenueBrl;
  final DateTime nextBillingDate;

  const SaasSubscriptionModel({
    required this.tenant,
    required this.plan,
    required this.currentMonthShipments,
    required this.currentMonthInvoices,
    required this.activeHubsCount,
    required this.totalApiRequests,
    required this.monthlyRecurringRevenueBrl,
    required this.nextBillingDate,
  });

  factory SaasSubscriptionModel.fromJson(Map<String, dynamic> json) {
    return SaasSubscriptionModel(
      tenant: TenantModel.fromJson(json['tenant'] as Map<String, dynamic>),
      plan: SaasPlanModel.fromJson(json['plan'] as Map<String, dynamic>),
      currentMonthShipments: (json['currentMonthShipments'] as num?)?.toInt() ?? 0,
      currentMonthInvoices: (json['currentMonthInvoices'] as num?)?.toInt() ?? 0,
      activeHubsCount: (json['activeHubsCount'] as num?)?.toInt() ?? 0,
      totalApiRequests: (json['totalApiRequests'] as num?)?.toInt() ?? 0,
      monthlyRecurringRevenueBrl: (json['monthlyRecurringRevenueBrl'] as num?)?.toDouble() ?? 0.0,
      nextBillingDate: json['nextBillingDate'] != null
          ? DateTime.tryParse(json['nextBillingDate'].toString()) ?? DateTime.now()
          : DateTime.now(),
    );
  }
}

class ApiKeyModel {
  final String id;
  final String tenantId;
  final String name;
  final String keyMasked;
  final String keyHash;
  final List<String> scopes;
  final DateTime createdAt;
  final DateTime? lastUsedAt;
  final bool isActive;

  const ApiKeyModel({
    required this.id,
    required this.tenantId,
    required this.name,
    required this.keyMasked,
    required this.keyHash,
    required this.scopes,
    required this.createdAt,
    this.lastUsedAt,
    required this.isActive,
  });

  factory ApiKeyModel.fromJson(Map<String, dynamic> json) {
    return ApiKeyModel(
      id: json['id'] as String? ?? '',
      tenantId: json['tenantId'] as String? ?? '',
      name: json['name'] as String? ?? '',
      keyMasked: json['keyMasked'] as String? ?? '',
      keyHash: json['keyHash'] as String? ?? '',
      scopes: (json['scopes'] as List<dynamic>?)?.map((e) => e.toString()).toList() ?? [],
      createdAt: json['createdAt'] != null
          ? DateTime.tryParse(json['createdAt'].toString()) ?? DateTime.now()
          : DateTime.now(),
      lastUsedAt: json['lastUsedAt'] != null
          ? DateTime.tryParse(json['lastUsedAt'].toString())
          : null,
      isActive: json['isActive'] as bool? ?? true,
    );
  }
}

class WebhookEndpointModel {
  final String id;
  final String tenantId;
  final String url;
  final String secret;
  final List<String> subscribedEvents;
  final bool isActive;
  final DateTime createdAt;

  const WebhookEndpointModel({
    required this.id,
    required this.tenantId,
    required this.url,
    required this.secret,
    required this.subscribedEvents,
    required this.isActive,
    required this.createdAt,
  });

  factory WebhookEndpointModel.fromJson(Map<String, dynamic> json) {
    return WebhookEndpointModel(
      id: json['id'] as String? ?? '',
      tenantId: json['tenantId'] as String? ?? '',
      url: json['url'] as String? ?? '',
      secret: json['secret'] as String? ?? '',
      subscribedEvents: (json['subscribedEvents'] as List<dynamic>?)
              ?.map((e) => e.toString())
              .toList() ??
          [],
      isActive: json['isActive'] as bool? ?? true,
      createdAt: json['createdAt'] != null
          ? DateTime.tryParse(json['createdAt'].toString()) ?? DateTime.now()
          : DateTime.now(),
    );
  }
}

class WebhookDeliveryLogModel {
  final String id;
  final String webhookEndpointId;
  final String event;
  final int statusCode;
  final String payloadJson;
  final String signatureSha256;
  final int durationMs;
  final DateTime timestamp;
  final String? errorMessage;

  const WebhookDeliveryLogModel({
    required this.id,
    required this.webhookEndpointId,
    required this.event,
    required this.statusCode,
    required this.payloadJson,
    required this.signatureSha256,
    required this.durationMs,
    required this.timestamp,
    this.errorMessage,
  });

  factory WebhookDeliveryLogModel.fromJson(Map<String, dynamic> json) {
    return WebhookDeliveryLogModel(
      id: json['id'] as String? ?? '',
      webhookEndpointId: json['webhookEndpointId'] as String? ?? '',
      event: json['event'] as String? ?? '',
      statusCode: (json['statusCode'] as num?)?.toInt() ?? 200,
      payloadJson: json['payloadJson'] as String? ?? '',
      signatureSha256: json['signatureSha256'] as String? ?? '',
      durationMs: (json['durationMs'] as num?)?.toInt() ?? 0,
      timestamp: json['timestamp'] != null
          ? DateTime.tryParse(json['timestamp'].toString()) ?? DateTime.now()
          : DateTime.now(),
      errorMessage: json['errorMessage'] as String?,
    );
  }
}

class CarrierRateQuoteModel {
  final String carrierName;
  final String carrierKey;
  final String serviceType;
  final double shippingPriceBrl;
  final int estimatedDeliveryDays;
  final String estimatedDeliveryDate;
  final bool isRecommended;

  const CarrierRateQuoteModel({
    required this.carrierName,
    required this.carrierKey,
    required this.serviceType,
    required this.shippingPriceBrl,
    required this.estimatedDeliveryDays,
    required this.estimatedDeliveryDate,
    required this.isRecommended,
  });

  factory CarrierRateQuoteModel.fromJson(Map<String, dynamic> json) {
    return CarrierRateQuoteModel(
      carrierName: json['carrierName'] as String? ?? '',
      carrierKey: json['carrierKey'] as String? ?? '',
      serviceType: json['serviceType'] as String? ?? '',
      shippingPriceBrl: (json['shippingPriceBrl'] as num?)?.toDouble() ?? 0.0,
      estimatedDeliveryDays: (json['estimatedDeliveryDays'] as num?)?.toInt() ?? 1,
      estimatedDeliveryDate: json['estimatedDeliveryDate'] as String? ?? '',
      isRecommended: json['isRecommended'] as bool? ?? false,
    );
  }
}

class StorefrontCheckoutResponseModel {
  final String orderId;
  final String orderNumber;
  final String trackingNumber;
  final String nfeAccessKey;
  final double subtotalBrl;
  final double shippingBrl;
  final double totalBrl;
  final String status;
  final String pixQrCode;
  final String estimatedDeliveryDate;
  final DateTime createdAt;

  const StorefrontCheckoutResponseModel({
    required this.orderId,
    required this.orderNumber,
    required this.trackingNumber,
    required this.nfeAccessKey,
    required this.subtotalBrl,
    required this.shippingBrl,
    required this.totalBrl,
    required this.status,
    required this.pixQrCode,
    required this.estimatedDeliveryDate,
    required this.createdAt,
  });

  factory StorefrontCheckoutResponseModel.fromJson(Map<String, dynamic> json) {
    return StorefrontCheckoutResponseModel(
      orderId: json['orderId'] as String? ?? '',
      orderNumber: json['orderNumber'] as String? ?? '',
      trackingNumber: json['trackingNumber'] as String? ?? '',
      nfeAccessKey: json['nfeAccessKey'] as String? ?? '',
      subtotalBrl: (json['subtotalBrl'] as num?)?.toDouble() ?? 0.0,
      shippingBrl: (json['shippingBrl'] as num?)?.toDouble() ?? 0.0,
      totalBrl: (json['totalBrl'] as num?)?.toDouble() ?? 0.0,
      status: json['status'] as String? ?? '',
      pixQrCode: json['pixQrCode'] as String? ?? '',
      estimatedDeliveryDate: json['estimatedDeliveryDate'] as String? ?? '',
      createdAt: json['createdAt'] != null
          ? DateTime.tryParse(json['createdAt'].toString()) ?? DateTime.now()
          : DateTime.now(),
    );
  }
}

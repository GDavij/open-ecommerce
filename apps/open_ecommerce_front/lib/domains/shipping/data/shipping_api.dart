import 'package:open_ecommerce_front/core/network/api_service.dart';

import 'services/logistics_hubs_api.dart';
import 'services/shipments_api.dart';
import 'services/device_subscriptions_api.dart';
import 'services/manifests_api.dart';
import 'services/couriers_api.dart';

export 'services/logistics_hubs_api.dart';
export 'services/shipments_api.dart';
export 'services/device_subscriptions_api.dart';
export 'services/manifests_api.dart';
export 'services/couriers_api.dart';

/// Resource clients for the shipping domain share one session/transport.
class ShippingApi extends ApiService {
  ShippingApi({super.transport});

  late final LogisticsHubsApi hubs = LogisticsHubsApi(transport: transport);
  late final ShipmentsApi shipments = ShipmentsApi(transport: transport);
  late final DeviceSubscriptionsApi subscriptions = DeviceSubscriptionsApi(
    transport: transport,
  );
  late final ManifestsApi manifests = ManifestsApi(transport: transport);
  late final CouriersApi couriers = CouriersApi(transport: transport);
}

import 'package:open_ecommerce_front/core/network/api_service.dart';

import 'services/subscriptions_api.dart';

export 'services/subscriptions_api.dart';

/// Resource clients for the saas domain share one session/transport.
class SaasApi extends ApiService {
  SaasApi({super.transport});

  late final SubscriptionsApi subscriptions = SubscriptionsApi(
    transport: transport,
  );
}

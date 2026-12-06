import 'package:open_ecommerce_front/core/network/api_service.dart';

import 'services/api_keys_api.dart';
import 'services/webhooks_api.dart';

export 'services/api_keys_api.dart';
export 'services/webhooks_api.dart';

/// Resource clients for the developer domain share one session/transport.
class DeveloperApi extends ApiService {
  DeveloperApi({super.transport});

  late final ApiKeysApi apiKeys = ApiKeysApi(transport: transport);
  late final WebhooksApi webhooks = WebhooksApi(transport: transport);
}

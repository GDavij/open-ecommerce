import 'package:open_ecommerce_front/core/network/api_service.dart';

import 'services/overview_api.dart';

export 'services/overview_api.dart';

/// Resource clients for the dashboard domain share one session/transport.
class DashboardApi extends ApiService {
  DashboardApi({super.transport});

  late final OverviewApi overview = OverviewApi(transport: transport);
}

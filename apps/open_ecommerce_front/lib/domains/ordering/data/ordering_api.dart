import 'package:open_ecommerce_front/core/network/api_service.dart';

import 'services/orders_api.dart';

export 'services/orders_api.dart';

/// Resource clients for the ordering domain share one session/transport.
class OrderingApi extends ApiService {
  OrderingApi({super.transport});

  late final OrdersApi orders = OrdersApi(transport: transport);
}

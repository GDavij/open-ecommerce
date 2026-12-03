import 'package:open_ecommerce_front/core/network/api_service.dart';

import 'services/stock_catalog_api.dart';
import 'services/restock_orders_api.dart';

export 'services/stock_catalog_api.dart';
export 'services/restock_orders_api.dart';

/// Resource clients for the stock domain share one session/transport.
class StockApi extends ApiService {
  StockApi({super.transport});

  late final StockCatalogApi catalog = StockCatalogApi(transport: transport);
  late final RestockOrdersApi restockOrders = RestockOrdersApi(
    transport: transport,
  );
}

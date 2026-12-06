import 'package:open_ecommerce_front/core/network/api_service.dart';

import 'services/storefront_catalog_api.dart';
import 'services/customer_tracking_api.dart';
import 'services/shipping_quotes_api.dart';
import 'services/checkout_api.dart';

export 'services/storefront_catalog_api.dart';
export 'services/customer_tracking_api.dart';
export 'services/shipping_quotes_api.dart';
export 'services/checkout_api.dart';

/// Resource clients for the storefront domain share one session/transport.
class StorefrontApi extends ApiService {
  StorefrontApi({super.transport});

  late final StorefrontCatalogApi catalog = StorefrontCatalogApi(
    transport: transport,
  );
  late final CustomerTrackingApi tracking = CustomerTrackingApi(
    transport: transport,
  );
  late final ShippingQuotesApi quotes = ShippingQuotesApi(transport: transport);
  late final CheckoutApi checkout = CheckoutApi(transport: transport);
}

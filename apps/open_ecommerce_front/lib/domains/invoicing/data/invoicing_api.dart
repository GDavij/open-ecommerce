import 'package:open_ecommerce_front/core/network/api_service.dart';

import 'services/fiscal_invoices_api.dart';
import 'services/tax_rates_api.dart';

export 'services/fiscal_invoices_api.dart';
export 'services/tax_rates_api.dart';

/// Resource clients for the invoicing domain share one session/transport.
class InvoicingApi extends ApiService {
  InvoicingApi({super.transport});

  late final FiscalInvoicesApi invoices = FiscalInvoicesApi(
    transport: transport,
  );
  late final TaxRatesApi taxRates = TaxRatesApi(transport: transport);
}

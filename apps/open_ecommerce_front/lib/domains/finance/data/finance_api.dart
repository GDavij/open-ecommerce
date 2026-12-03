import 'package:open_ecommerce_front/core/network/api_service.dart';

import 'services/finance_budgets_api.dart';
import 'services/finance_authorizations_api.dart';
import 'services/finance_invoices_api.dart';
import 'services/treasury_api.dart';
import 'services/tax_guides_api.dart';

export 'services/finance_budgets_api.dart';
export 'services/finance_authorizations_api.dart';
export 'services/finance_invoices_api.dart';
export 'services/treasury_api.dart';
export 'services/tax_guides_api.dart';

/// Resource clients for the finance domain share one session/transport.
class FinanceApi extends ApiService {
  FinanceApi({super.transport});

  late final FinanceBudgetsApi budgets = FinanceBudgetsApi(
    transport: transport,
  );
  late final FinanceAuthorizationsApi authorizations = FinanceAuthorizationsApi(
    transport: transport,
  );
  late final FinanceInvoicesApi invoices = FinanceInvoicesApi(
    transport: transport,
  );
  late final TreasuryApi treasury = TreasuryApi(transport: transport);
  late final TaxGuidesApi taxGuides = TaxGuidesApi(transport: transport);
}

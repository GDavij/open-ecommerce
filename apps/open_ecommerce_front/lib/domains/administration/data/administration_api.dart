import 'package:open_ecommerce_front/core/network/api_service.dart';

import 'services/database_api.dart';
import 'services/governance_api.dart';
import 'services/tenants_api.dart';

export 'services/database_api.dart';
export 'services/governance_api.dart';
export 'services/tenants_api.dart';

/// Resource clients for the administration domain share one session/transport.
class AdministrationApi extends ApiService {
  AdministrationApi({super.transport});

  late final DatabaseApi database = DatabaseApi(transport: transport);
  late final GovernanceApi governance = GovernanceApi(transport: transport);
  late final TenantsApi tenants = TenantsApi(transport: transport);
}

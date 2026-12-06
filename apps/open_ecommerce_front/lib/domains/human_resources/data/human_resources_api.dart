import 'package:open_ecommerce_front/core/network/api_service.dart';

import 'services/collaborators_api.dart';
import 'services/contracts_api.dart';
import 'services/job_applications_api.dart';

export 'services/collaborators_api.dart';
export 'services/contracts_api.dart';
export 'services/job_applications_api.dart';

/// Resource clients for the human resources domain share one session/transport.
class HumanResourcesApi extends ApiService {
  HumanResourcesApi({super.transport});

  late final CollaboratorsApi collaborators = CollaboratorsApi(
    transport: transport,
  );
  late final ContractsApi contracts = ContractsApi(transport: transport);
  late final JobApplicationsApi applications = JobApplicationsApi(
    transport: transport,
  );
}

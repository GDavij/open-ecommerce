import 'package:open_ecommerce_front/core/network/api_service.dart';

import 'services/audit_logs_api.dart';

export 'services/audit_logs_api.dart';

/// Resource clients for the audit domain share one session/transport.
class AuditApi extends ApiService {
  AuditApi({super.transport});

  late final AuditLogsApi logs = AuditLogsApi(transport: transport);
}

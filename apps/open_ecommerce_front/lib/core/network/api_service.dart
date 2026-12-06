import 'api_transport.dart';

/// Common infrastructure for a resource API; it owns no domain endpoints.
abstract class ApiService {
  ApiService({ApiTransport? transport})
    : transport = transport ?? ApiTransport();

  final ApiTransport transport;
  String get baseUrl => transport.baseUrl;
}

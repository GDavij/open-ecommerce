import 'package:signalr_netcore/signalr_client.dart';

class LocationUpdate {
  const LocationUpdate({
    required this.trackingNumber,
    required this.latitude,
    required this.longitude,
    this.speed,
    this.heading,
  });

  final String trackingNumber;
  final double latitude;
  final double longitude;
  final double? speed;
  final double? heading;
}

abstract class ShipmentTrackingConnection {
  Future<void> join(
    String trackingNumber,
    void Function(LocationUpdate update) onLocation,
  );

  Future<void> close();
}

class SignalRTrackingConnection implements ShipmentTrackingConnection {
  SignalRTrackingConnection({required this.baseUrl, required this.token});

  final String baseUrl;
  final Future<String?> Function() token;
  HubConnection? _connection;

  @override
  Future<void> join(
    String trackingNumber,
    void Function(LocationUpdate update) onLocation,
  ) async {
    await close();
    final hub = HubConnectionBuilder()
        .withUrl(
          '$baseUrl/hubs/tracking',
          options: HttpConnectionOptions(
            accessTokenFactory: () async => await token() ?? '',
          ),
        )
        .withAutomaticReconnect()
        .build();
    hub.on('LocationUpdated', (arguments) {
      final update = _readUpdate(arguments);
      if (update != null) onLocation(update);
    });
    await hub.start();
    await hub.invoke('JoinShipmentTracking', args: [trackingNumber]);
    _connection = hub;
  }

  @override
  Future<void> close() async {
    final hub = _connection;
    _connection = null;
    if (hub != null) {
      await hub.stop();
    }
  }

  LocationUpdate? _readUpdate(List<Object?>? arguments) {
    if (arguments == null || arguments.isEmpty || arguments.first is! Map) {
      return null;
    }
    final json = Map<String, dynamic>.from(arguments.first! as Map);
    final latitude = json['latitude'];
    final longitude = json['longitude'];
    if (latitude is! num || longitude is! num) return null;
    return LocationUpdate(
      trackingNumber: json['trackingNumber']?.toString() ?? '',
      latitude: latitude.toDouble(),
      longitude: longitude.toDouble(),
      speed: (json['speed'] as num?)?.toDouble(),
      heading: (json['heading'] as num?)?.toDouble(),
    );
  }
}

import 'package:geolocator/geolocator.dart';

class DeviceFix {
  const DeviceFix({
    required this.latitude,
    required this.longitude,
    this.speed,
    this.heading,
    required this.recordedAt,
  });

  factory DeviceFix.fromPosition(Position position) => DeviceFix(
    latitude: position.latitude,
    longitude: position.longitude,
    // Geolocator reports m/s. Shipping telemetry and the cockpit use km/h.
    speed: position.speed.isFinite && position.speed >= 0
        ? position.speed * 3.6
        : null,
    heading: position.heading >= 0 ? position.heading : null,
    recordedAt: position.timestamp,
  );

  final double latitude;
  final double longitude;
  final double? speed;
  final double? heading;
  final DateTime recordedAt;
}

abstract class DevicePositionSource {
  Stream<DeviceFix> watch();
}

class StreamPositionSource implements DevicePositionSource {
  StreamPositionSource(this._fixes);

  final Stream<DeviceFix> _fixes;

  @override
  Stream<DeviceFix> watch() => _fixes;
}

class GeolocatorPositionSource implements DevicePositionSource {
  @override
  Stream<DeviceFix> watch() async* {
    var permission = await Geolocator.checkPermission();
    if (permission == LocationPermission.denied) {
      permission = await Geolocator.requestPermission();
    }
    if (permission == LocationPermission.denied || permission == LocationPermission.deniedForever) {
      throw StateError('Location permission denied');
    }

    yield* Geolocator.getPositionStream(
      locationSettings: const LocationSettings(
        accuracy: LocationAccuracy.high,
        distanceFilter: 5,
      ),
    ).map(DeviceFix.fromPosition);
  }
}

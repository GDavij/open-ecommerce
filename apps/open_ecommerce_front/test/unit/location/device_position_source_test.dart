import 'package:flutter_test/flutter_test.dart';
import 'package:geolocator/geolocator.dart';
import 'package:open_ecommerce_front/core/location/device_position_source.dart';

void main() {
  Position position(double speed) => Position(
    latitude: -20.54,
    longitude: -47.40,
    timestamp: DateTime.utc(2026, 12, 3),
    accuracy: 5,
    altitude: 0,
    altitudeAccuracy: 0,
    heading: 90,
    headingAccuracy: 0,
    speed: speed,
    speedAccuracy: 0,
  );

  test('converts device speed to km/h and preserves unavailable readings', () {
    expect(DeviceFix.fromPosition(position(5)).speed, 18);
    expect(DeviceFix.fromPosition(position(0)).speed, 0);
    expect(DeviceFix.fromPosition(position(-1)).speed, isNull);
    expect(DeviceFix.fromPosition(position(double.nan)).speed, isNull);
  });
}

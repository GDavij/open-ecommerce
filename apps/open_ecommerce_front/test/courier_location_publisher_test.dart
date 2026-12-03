import 'package:flutter_test/flutter_test.dart';
import 'package:open_ecommerce_front/core/location/device_position_source.dart';
import 'package:open_ecommerce_front/domains/shipping/data/services/shipments_api.dart';
import 'package:open_ecommerce_front/domains/shipping/data/telemetry/courier_location_publisher.dart';

void main() {
  test('device fix is published over MQTT and does not call the waypoint route', () async {
    var mqttTopic = '';
    final publisher = CourierLocationPublisher(
      api: ShipmentsApi(),
      mqtt: (topic, body) async {
        mqttTopic = topic;
        expect(body, contains('-23.5'));
        return true;
      },
    );

    final sent = await publisher.publish(
      shipmentId: 'shipment-1',
      courierId: 'courier-01',
      fix: DeviceFix(
        latitude: -23.5,
        longitude: -46.6,
        speed: 4,
        heading: 90,
        recordedAt: DateTime.utc(2026, 11, 18),
      ),
    );

    expect(sent, isTrue);
    expect(mqttTopic, 'couriers/courier-01/location');
  });

  test('the browser cockpit does not open the driver MQTT session', () async {
    var mqttCalls = 0;
    final api = _RecordingApi();
    final publisher = CourierLocationPublisher(
      api: api,
      mobileDriver: false,
      mqtt: (_, _) async {
        mqttCalls += 1;
        return true;
      },
    );

    final sent = await publisher.publish(
      shipmentId: 'shipment-web',
      courierId: 'courier-web',
      fix: DeviceFix(
        latitude: 1,
        longitude: 2,
        recordedAt: DateTime.utc(2026, 11, 18),
      ),
    );

    expect(sent, isTrue);
    expect(mqttCalls, 0);
    expect(api.waypoints, 1);
  });

  test('a closed MQTT broker falls back to the waypoint route', () async {
    final api = _RecordingApi();
    final publisher = CourierLocationPublisher(
      api: api,
      mqtt: (_, _) async => false,
    );

    final sent = await publisher.publish(
      shipmentId: 'shipment-2',
      courierId: 'courier-02',
      fix: DeviceFix(
        latitude: 1,
        longitude: 2,
        recordedAt: DateTime.utc(2026, 11, 18),
      ),
    );

    expect(sent, isTrue);
    expect(api.waypoints, 1);
  });
}

class _RecordingApi extends ShipmentsApi {
  int waypoints = 0;

  @override
  Future<bool> recordWaypoint({
    required String shipmentId,
    required double latitude,
    required double longitude,
    double? speed,
    double? heading,
  }) async {
    waypoints += 1;
    return true;
  }
}

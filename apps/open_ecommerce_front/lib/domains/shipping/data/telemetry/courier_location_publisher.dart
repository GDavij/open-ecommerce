import 'dart:convert';

import 'package:open_ecommerce_front/core/location/device_position_source.dart';
import 'package:open_ecommerce_front/domains/shipping/data/services/shipments_api.dart';
import 'package:open_ecommerce_front/domains/shipping/data/telemetry/mqtt_wire.dart';

typedef MqttPublish = Future<bool> Function(String topic, String body);

class CourierLocationPublisher {
  CourierLocationPublisher({
    required this.api,
    this.mobileDriver = true,
    MqttPublish? mqtt,
  }) : _mqtt = mqtt ?? publishCourierLocation;

  final ShipmentsApi api;

  /// True on the driver phone. The browser cockpit is not the MQTT radio.
  final bool mobileDriver;
  final MqttPublish _mqtt;

  Future<bool> publish({
    required String shipmentId,
    required String courierId,
    required DeviceFix fix,
  }) async {
    final body = jsonEncode({
      'shipmentId': shipmentId,
      'latitude': fix.latitude,
      'longitude': fix.longitude,
      'speed': fix.speed,
      'heading': fix.heading,
    });
    if (mobileDriver) {
      final sent = await _mqtt('couriers/$courierId/location', body);
      if (sent) return true;
    }
    return api.recordWaypoint(
      shipmentId: shipmentId,
      latitude: fix.latitude,
      longitude: fix.longitude,
      speed: fix.speed,
      heading: fix.heading,
    );
  }
}

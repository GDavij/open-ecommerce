import 'dart:convert';

import 'package:mqtt_client/mqtt_browser_client.dart';
import 'package:mqtt_client/mqtt_client.dart';

Future<bool> publishCourierLocation(String topic, String body) async {
  final client = MqttBrowserClient(
    'ws://localhost:15675/ws',
    'open-ecommerce-courier',
  );
  client.port = 15675;
  client.websocketProtocols = ['mqtt'];
  client.connectionMessage = MqttConnectMessage().startClean();
  try {
    await client.connect().timeout(const Duration(seconds: 2));
    if (client.connectionStatus?.state != MqttConnectionState.connected) {
      client.disconnect();
      return false;
    }
    final builder = MqttClientPayloadBuilder();
    builder.addUTF8String(body);
    client.publishMessage(topic, MqttQos.atLeastOnce, builder.payload!);
    client.disconnect();
    return true;
  } catch (_) {
    client.disconnect();
    return false;
  }
}

String encodeLocation(Map<String, Object?> body) => jsonEncode(body);

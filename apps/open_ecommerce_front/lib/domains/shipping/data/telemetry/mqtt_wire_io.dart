import 'package:mqtt_client/mqtt_client.dart';
import 'package:mqtt_client/mqtt_server_client.dart';

/// One MQTT session for the driver phone. Fixes reuse the connection.
class MobileDriverMqttSession {
  MobileDriverMqttSession({
    this.host = const String.fromEnvironment(
      'MQTT_HOST',
      defaultValue: 'localhost',
    ),
    this.port = const int.fromEnvironment('MQTT_PORT', defaultValue: 1883),
    this.username = const String.fromEnvironment('MQTT_USER'),
    this.password = const String.fromEnvironment('MQTT_PASSWORD'),
  });

  final String host;
  final int port;
  final String username;
  final String password;
  MqttServerClient? _client;

  Future<bool> publish(String topic, String body) async {
    final client = await _open();
    if (client == null) return false;
    final builder = MqttClientPayloadBuilder()..addUTF8String(body);
    client.publishMessage(topic, MqttQos.atLeastOnce, builder.payload!);
    return true;
  }

  Future<void> close() async {
    _client?.disconnect();
    _client = null;
  }

  Future<MqttServerClient?> _open() async {
    final existing = _client;
    if (existing != null &&
        existing.connectionStatus?.state == MqttConnectionState.connected) {
      return existing;
    }
    existing?.disconnect();

    final client = MqttServerClient(host, 'open-ecommerce-driver');
    client.port = port;
    client.logging(on: false);
    client.keepAlivePeriod = 20;
    final connect = MqttConnectMessage()
        .withClientIdentifier(
          'open-ecommerce-driver-${DateTime.now().millisecondsSinceEpoch}',
        )
        .startClean();
    if (username.isNotEmpty) {
      connect.authenticateAs(username, password);
    }
    client.connectionMessage = connect;
    try {
      await client.connect().timeout(const Duration(seconds: 3));
      if (client.connectionStatus?.state != MqttConnectionState.connected) {
        client.disconnect();
        _client = null;
        return null;
      }
      _client = client;
      return client;
    } catch (_) {
      client.disconnect();
      _client = null;
      return null;
    }
  }
}

final MobileDriverMqttSession mobileDriverMqtt = MobileDriverMqttSession();

Future<bool> publishCourierLocation(String topic, String body) {
  return mobileDriverMqtt.publish(topic, body);
}

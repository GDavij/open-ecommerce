// Browser push subscriptions exist only on the web target.
// ignore_for_file: avoid_web_libraries_in_flutter, deprecated_member_use

import 'dart:convert';
import 'dart:html' as html;

import 'package:open_ecommerce_front/domains/shipping/data/services/device_subscriptions_api.dart';

Future<String?> registerBrowserPush({
  required DeviceSubscriptionsApi api,
  required String trackingNumber,
}) async {
  final publicKey = await api.vapidPublicKey();
  if (publicKey == null || publicKey.isEmpty) {
    return 'Push is not configured on this API.';
  }
  final permission = await html.Notification.requestPermission();
  if (permission != 'granted') {
    return 'Notification permission was not granted.';
  }
  final worker = html.window.navigator.serviceWorker;
  if (worker == null) return 'This browser has no service worker.';
  final registration = await worker.register('alerts-worker.js');
  await worker.ready;
  final subscribed = await registration.pushManager!.subscribe({
    'userVisibleOnly': true,
    'applicationServerKey': _vapidKey(publicKey),
  });
  final endpoint = subscribed.endpoint;
  final p256dh = _encodeKey(subscribed.getKey('p256dh'));
  final auth = _encodeKey(subscribed.getKey('auth'));
  if (endpoint == null || p256dh == null || auth == null) {
    return 'The browser did not return a push subscription.';
  }
  final stored = await api.registerDeviceSubscription(
    endpoint: endpoint,
    p256dh: p256dh,
    auth: auth,
    trackingNumber: trackingNumber,
  );
  return stored ? null : 'The API did not store the push subscription.';
}

List<int> _vapidKey(String base64Url) {
  var normalized = base64Url.replaceAll('-', '+').replaceAll('_', '/');
  while (normalized.length % 4 != 0) {
    normalized += '=';
  }
  return base64Decode(normalized);
}

String? _encodeKey(Object? key) {
  if (key == null) return null;
  final bytes = key is List<int>
      ? key
      : (key as dynamic).asUint8List() as List<int>;
  return base64Url.encode(bytes).replaceAll('=', '');
}

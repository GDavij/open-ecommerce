import 'dart:async';
import 'dart:io';

import 'package:flutter_test/flutter_test.dart';
import 'package:open_ecommerce_front/core/auth/linux_oidc_callback.dart';

void main() {
  final browserUri = Uri.parse('https://issuer.example.test/authorize');
  final callbackUri = LinuxOidcCallback.uri;

  Future<int> get(Uri uri) async {
    final client = HttpClient();
    try {
      final response = await (await client.getUrl(uri)).close();
      await response.drain<void>();
      return response.statusCode;
    } finally {
      client.close(force: true);
    }
  }

  test(
    'only the current state at the registered path completes the flow',
    () async {
      final ready = Completer<Uri>();
      final callback = LinuxOidcCallback(
        launch: (uri) async {
          ready.complete(uri);
          return true;
        },
      );
      final result = callback.waitForRedirect(browserUri, state: 'current');
      expect(await ready.future, browserUri);
      expect(
        await get(callbackUri.replace(path: '/other', query: 'state=current')),
        404,
      );
      expect(await get(callbackUri.replace(query: 'state=stale')), 404);
      expect(await get(callbackUri.replace(query: 'state=%FF')), 404);
      expect(
        await get(callbackUri.replace(query: 'state=current&state=stale')),
        404,
      );
      expect(
        await get(callbackUri.replace(query: 'state=current&code=example')),
        200,
      );
      expect((await result)?.queryParameters['code'], 'example');
    },
  );

  test(
    'cancelling releases the port for a new attempt with fresh state',
    () async {
      final cancellation = Completer<void>();
      final ready = Completer<void>();
      final first =
          LinuxOidcCallback(
            launch: (_) async {
              ready.complete();
              return true;
            },
          ).waitForRedirect(
            browserUri,
            state: 'cancelled',
            cancellation: cancellation,
          );
      await ready.future;
      cancellation.complete();
      expect(await first, isNull);

      final nextReady = Completer<void>();
      final retry = LinuxOidcCallback(
        launch: (_) async {
          nextReady.complete();
          return true;
        },
      ).waitForRedirect(browserUri, state: 'retry');
      await nextReady.future;
      expect(await get(callbackUri.replace(query: 'state=cancelled')), 404);
      expect(await get(callbackUri.replace(query: 'state=retry')), 200);
      expect((await retry)?.queryParameters['state'], 'retry');
    },
  );

  test('timeout releases the port and an occupied port fails before opening the browser', () async {
    final timeout = LinuxOidcCallback(
      launch: (_) async => true,
      timeout: const Duration(milliseconds: 50),
    ).waitForRedirect(browserUri, state: 'unattended');
    await expectLater(timeout, throwsA(isA<TimeoutException>()));

    final occupied = await HttpServer.bind(
      InternetAddress.loopbackIPv4,
      callbackUri.port,
    );
    addTearDown(() => occupied.close(force: true));
    final blocked = LinuxOidcCallback(
      launch: (_) async {
        fail('Browser opened without a callback listener');
      },
    ).waitForRedirect(browserUri, state: 'blocked');
    await expectLater(blocked, throwsA(isA<SocketException>()));
  });
}

import 'dart:async';
import 'dart:io';

import 'package:url_launcher/url_launcher.dart';

class LinuxOidcCallback {
  const LinuxOidcCallback({
    this.launch = _launchBrowser,
    this.timeout = const Duration(minutes: 2),
  });

  static final uri = Uri.parse('http://127.0.0.1:17683/oidc/callback');

  final Future<bool> Function(Uri) launch;
  final Duration timeout;

  Future<Uri?> waitForRedirect(
    Uri browserUri, {
    required String state,
    Completer<void>? cancellation,
  }) async {
    if (cancellation?.isCompleted ?? false) return null;
    final server = await HttpServer.bind(
      InternetAddress.loopbackIPv4,
      uri.port,
    );
    try {
      if (cancellation?.isCompleted ?? false) return null;
      final redirect = Completer<Uri?>();
      server.listen(
        (request) async {
          final matches =
              request.method == 'GET' &&
              request.uri.path == uri.path &&
              _matchesState(request.uri, state);
          request.response.headers
            ..contentType = ContentType.text
            ..set(HttpHeaders.cacheControlHeader, 'no-store');
          request.response.statusCode = matches
              ? HttpStatus.ok
              : HttpStatus.notFound;
          if (matches) {
            request.response.write('Return to Open Ecommerce to continue.');
          }
          try {
            await request.response.close();
          } on IOException {
            // An abandoned browser response must not leave the listener running.
          }
          if (matches && !redirect.isCompleted) redirect.complete(request.uri);
        },
        onError: (Object error, StackTrace stackTrace) {
          if (!redirect.isCompleted) redirect.completeError(error, stackTrace);
        },
      );

      return await Future.any<Uri?>([
        redirect.future,
        if (cancellation != null) cancellation.future.then((_) => null),
        launch(browserUri).then((opened) {
          if (!opened) throw StateError('Could not open the default browser.');
          return redirect.future;
        }),
      ]).timeout(timeout);
    } finally {
      await server.close(force: true);
    }
  }
}

bool _matchesState(Uri uri, String state) {
  try {
    final states = uri.queryParametersAll['state'];
    return states != null && states.length == 1 && states.single == state;
  } on FormatException {
    return false;
  }
}

Future<bool> _launchBrowser(Uri uri) =>
    launchUrl(uri, mode: LaunchMode.externalApplication);

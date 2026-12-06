# Native Linux verification

- [x] Register the exact IPv4 loopback address for the existing public client.
- [x] Route native Linux sign-in and logout through the loopback listener. Preserve Web and Android adapters, issuer checks and PKCE.
- [x] Connect desktop cancellation to the sign-in flow and label server-fed tracking on Web and Linux.
- [x] Run the Flutter suites in default and demo modes. Each passed 139/139. The 18 focused authentication tests passed and the three listener tests passed again with a malformed callback case.
- [x] Build Web and Linux releases with `flutter build web --release --no-pub` and `flutter build linux --release --no-pub`.
- [x] Run `flutter analyze --no-pub`. No issues reported.
- [ ] In the dedicated environment, use a synthetic account to verify issuer discovery, returning from the browser, workspace access, focus changes, cancellation, retry and logout. Verify packaging with a Linux desktop session, a default browser and a usable Secret Service keyring.

The integrated lab uses API `http://127.0.0.1:15000`, issuer `http://127.0.0.1:15085/realms/openecommerce` and Web origin `http://127.0.0.1:15180`. Import the branch's realm into the lab and register `http://127.0.0.1:15180/oidc-redirect.html` for Web sign-in and logout and the corresponding Web origin in that lab.

Build the desktop app for the lab from `apps/open_ecommerce_front`.

```sh
flutter build linux --release \
  --dart-define=OPEN_ECOMMERCE_API_URL=http://127.0.0.1:15000 \
  --dart-define=OPEN_ECOMMERCE_OIDC_AUTHORITY=http://127.0.0.1:15085/realms/openecommerce
```

Use `flutter build web --release` with the same definitions for the Web check.

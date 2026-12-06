# Flutter Android debug setup

Flutter has a native Android host and normal account sign-in via the local identity provider. This guide prepares a debug build and USB connectivity. A build or simulator run does not establish physical-phone sign-in, GPS acquisition or delivery acceptance.

The delivery baseline produced a debug APK, and its merged manifest contains the launch activity and `io.openecommerce.front` callback scheme. Device installation and run results belong to the separate acceptance log.

For the actual empty-database acceptance, follow [zero-data Web/Android/GPS test plan](zero-data-web-android-gps-test-plan.md). The demo launch configuration below is a toolchain smoke-test aid; it is not evidence for the real-data GPS track.

## Prepared project

- Open `apps/open_ecommerce_front`, the directory containing `pubspec.yaml`, as the Flutter project in Android Studio. The new `android/` directory is its native host.
- Select the shared **Android Local Demo** run configuration after the Flutter plugin is available. It runs `lib/main.dart` with `--dart-define=OPEN_ECOMMERCE_DEMO_PROFILES=true`; select the connected Android device separately.
- The host was generated with Flutter 3.47.9: AGP 9.1.0, Kotlin 2.4.0 and Gradle 9.3.1. Java compilation targets 17; Android SDK/NDK levels remain Flutter-managed. The IDE's bundled AGP version does not require upgrading this project.
- Application ID/namespace: `io.openecommerce.open_ecommerce_front`. Release signing requires a separate key; there is no debug-key release fallback. SDK paths, generated plugin registration, Gradle caches and signing material stay untracked.
- Internet plus coarse/fine foreground location permissions are declared. There is no background location or tracking service permission. Debug network policy permits cleartext only for exact `localhost`, `127.0.0.1` and `10.0.2.2` destinations. The exception is under `src/debug`; main/profile/release default to cleartext disabled. Raw socket libraries must implement their own transport security; this policy is not MQTT authentication or TLS.

## SDK and device prerequisites

1. Install/enable Android Studio's Flutter plugin and its Dart dependency. Use the same Flutter SDK as the terminal. Open the Flutter root above; opening only `android/` is useful for native editing but is not the main Flutter workspace.
2. Finish Android Studio's SDK setup, including platform tools, command-line tools and the platform/build tools required by the installed Flutter SDK. Run `flutter doctor -v` and resolve its Android toolchain findings. Run `flutter doctor --android-licenses` interactively and review the licences yourself. Keep generated `android/local.properties` local; Flutter generates it for the installed SDK paths.
3. On the phone enable Developer options and USB debugging, connect a data-capable USB cable and authorise this computer. Confirm `adb devices -l` shows the phone as `device` and `flutter devices` lists it. Replace `DEVICE_ID` with its serial in the commands below.

Follow the maintained [Flutter Android setup guide](https://docs.flutter.dev/platform-integration/android/setup) for toolchain details.

## Build and connect to a dedicated local stack

Start the intended local API and identity provider before connecting the phone. Use an isolated stack and an account provisioned for the role you want to exercise. See [workspace profiles](security/workspace-profiles.md) for account roles and the optional demo identities.

On the phone, `localhost` means the phone. USB reverse maps those local ports to the computer, so the services can bind to loopback. In this example the dedicated host API listens on 15000 and the identity provider on 15085. Substitute the actual ports. Keep the issuer's scheme, host and port identical in the app, the identity provider's advertised issuer and the API's accepted token issuer.

```sh
adb -s DEVICE_ID reverse tcp:15000 tcp:15000
adb -s DEVICE_ID reverse tcp:15085 tcp:15085
adb -s DEVICE_ID reverse --list
```

Then, from `apps/open_ecommerce_front`:

```sh
flutter pub get
flutter build apk --debug \
  --dart-define=OPEN_ECOMMERCE_API_URL=http://127.0.0.1:15000 \
  --dart-define=OPEN_ECOMMERCE_OIDC_AUTHORITY=http://127.0.0.1:15085/realms/openecommerce
adb -s DEVICE_ID install -r build/app/outputs/flutter-apk/app-debug.apk
adb -s DEVICE_ID shell am start -n io.openecommerce.open_ecommerce_front/.MainActivity
```

For an attached debug session, use `flutter run -d DEVICE_ID` with the same two `--dart-define` options instead of building and installing separately. The options are captured at build time.

Choose **Sign in** and use an account in the isolated identity provider. Android opens a browser Custom Tab using the system browser and returns to the app through `io.openecommerce.front://oauth2redirect`. The issuer client needs that exact redirect and its authorization-code flow with PKCE enabled. Verify that the app shows the expected account and role, then sign out and verify that it returns to the sign-in screen. If the browser cannot reach the issuer, check the reverse mappings and the advertised issuer URL. If sign-in succeeds in the browser and does not return to the app, check the client's redirect and the installed Android manifest.

**Android Local Demo** enables the optional demo profile picker at compile time. Use it only with the developer stack and demo identities described in the profile guide. Check the demo token endpoint and its reverse mapping separately when the issuer port differs from the defaults. The zero-data and physical GPS acceptance use normal account sign-in.

Reverse mappings may need repeating after reconnecting. At the end, remove the two mappings individually with `adb -s DEVICE_ID reverse --remove tcp:15000` and the equivalent command for `15085`.

The native publisher tries MQTT and falls back to authenticated HTTP if MQTT fails. The first check can use HTTP with only the two mappings above. If a broker is later explicitly configured, map port 1883 too and configure its authorised local connection separately; do not embed broker administrator credentials in shared launch files. Any other demo panels with separate service URLs require their own connectivity; these mappings cover the courier API and issuer only.

## Foreground GPS checkpoint, when resumed

For a quick toolchain smoke test only, a synthetic undelivered shipment may be used. It must not be used for the real GPS acceptance. For that acceptance, create the required courier, customer, order and shipment from an isolated empty stack and follow [zero-data Web/Android/GPS test plan](zero-data-web-android-gps-test-plan.md). Keep the app in the foreground, turn on device location and grant foreground location access (precise location for the intended accuracy). The existing Geolocator stream requests high accuracy with a 5-metre distance filter; this does not guarantee an update every 5 metres or background delivery. Permission denied, location disabled, lack of a fix or a delivered/unassigned shipment must be investigated separately from network failures.

Phone GPS supplies the phone's real position. Label any emulator route or synthetic waypoint run as simulated. Use the separate [zero-data acceptance plan](zero-data-web-android-gps-test-plan.md) for GPS from the device. Record which transport succeeded and verify the waypoint and delivered status through the application after reloading.

Android's [network security configuration documentation](https://developer.android.com/privacy-and-security/security-config) describes the per-domain cleartext policy used here.

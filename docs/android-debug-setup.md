# Flutter Android debug setup

Project source is prepared; Android Studio/SDK setup, Android builds and device/GPS testing are deferred until Gabriel's installation finishes. No SDK licence has been accepted by this setup.

For the actual empty-database acceptance, follow [zero-data Web/Android/GPS test plan](zero-data-web-android-gps-test-plan.md). The demo launch configuration below is a toolchain smoke-test aid; it is not evidence for the real-data GPS track.

## Prepared project

- Open `apps/open_ecommerce_front`, the directory containing `pubspec.yaml`, as the Flutter project in Android Studio. The new `android/` directory is its native host.
- Select the shared **Android Local Demo** run configuration after the Flutter plugin is available. It runs `lib/main.dart` with `--dart-define=OPEN_ECOMMERCE_DEMO_PROFILES=true`; select the connected Android device separately.
- The host was generated with Flutter 3.47.9: AGP 9.1.0, Kotlin 2.4.0 and Gradle 9.3.1. Java compilation targets 17; Android SDK/NDK levels remain Flutter-managed. The IDE's bundled AGP version does not require upgrading this project.
- Application ID/namespace: `io.openecommerce.open_ecommerce_front`. Release signing requires a separate key; there is no debug-key release fallback. SDK paths, generated plugin registration, Gradle caches and signing material stay untracked.
- Internet plus coarse/fine foreground location permissions are declared. There is no background location or tracking service permission. Debug network policy permits cleartext only for exact `localhost`, `127.0.0.1` and `10.0.2.2` destinations. The exception is under `src/debug`; main/profile/release default to cleartext disabled. Raw socket libraries must implement their own transport security; this policy is not MQTT authentication or TLS.

## After installation: SDK and device prerequisites

These are future steps, not completed acceptance:

1. Install/enable Android Studio's Flutter plugin and its Dart dependency. Use the same Flutter SDK as the terminal. Open the Flutter root above; opening only `android/` is useful for native editing but is not the main Flutter workspace.
2. Finish Android Studio's SDK setup, including platform tools, command-line tools and the platform/build tools required by the installed Flutter SDK. Run `flutter doctor -v` and resolve its Android toolchain findings. Run `flutter doctor --android-licenses` interactively and review the licences yourself. Keep generated `android/local.properties` local; Flutter generates it for the installed SDK paths.
3. On the phone enable Developer options and USB debugging, connect a data-capable USB cable and authorise this computer. Confirm `adb devices` and `flutter devices` list it as authorised. Choose its ID in the commands below.

Follow the maintained [Flutter Android setup guide](https://docs.flutter.dev/platform-integration/android/setup) for toolchain details.

## After installation: connect to the existing local stack

The API, local identity provider and demo identities must already be running/provisioned as described in [workspace profiles](security/workspace-profiles.md). This document does not bootstrap or reset them.

On a phone, `localhost` means the phone. USB reverse maps its local ports back to the computer and keeps the current API and demo-token URLs usable without exposing services to Wi-Fi:

```sh
adb -s DEVICE_ID reverse tcp:5000 tcp:5000
adb -s DEVICE_ID reverse tcp:8085 tcp:8085
adb -s DEVICE_ID reverse --list
```

Then, from `apps/open_ecommerce_front`:

```sh
flutter pub get
flutter run -d DEVICE_ID --dart-define=OPEN_ECOMMERCE_DEMO_PROFILES=true
```

Or use **Android Local Demo** with the same Android device selected. The compile-time demo flag must be present at launch; hot reload cannot enable it in a default build. No device ID or credentials are stored in the shared configuration. Reverse mappings may need repeating after reconnecting. Remove these two mappings individually with `adb -s DEVICE_ID reverse --remove tcp:5000` and the equivalent command for `8085`.

Normal account sign-in currently uses a browser-only OIDC adapter. For the first native check choose **Open local demo**, then **Field Courier**. The demo uses the local issuer-backed identities; it still needs API/Keycloak connectivity. Do not expect native normal sign-in to work yet. The demo token URL is currently fixed to `localhost:8085`, so changing only the API URL to an emulator/LAN address is insufficient; use USB/ADB reverse for both ports. No device login is claimed verified here.

The native publisher tries MQTT and falls back to authenticated HTTP if MQTT fails. The first check can use HTTP with only the two mappings above. If a broker is later explicitly configured, map port 1883 too and configure its authorised local connection separately; do not embed broker administrator credentials in shared launch files. Any other demo panels with separate service URLs require their own connectivity; these mappings cover the courier API and issuer only.

## Foreground GPS checkpoint, when resumed

For a quick toolchain smoke test only, a synthetic undelivered shipment may be used. It must not be used for the real GPS acceptance. For that acceptance, create the required courier, customer, order and shipment from an isolated empty stack and follow [zero-data Web/Android/GPS test plan](zero-data-web-android-gps-test-plan.md). Keep the app in the foreground, turn on device location and grant foreground location access (precise location for the intended accuracy). The existing Geolocator stream requests high accuracy with a 5-metre distance filter; this does not guarantee an update every 5 metres or background delivery. Permission denied, location disabled, lack of a fix or a delivered/unassigned shipment must be investigated separately from network failures.

Phone GPS supplies the phone's real position. Testing Franca/SP while elsewhere requires an explicitly labelled emulator/mock-location scenario; the clean bootstrap/Franca simulation package remains pending. No Android compilation, manifest-merger, runtime network, permission or GPS result is claimed by this source-only preparation.

Android's [network security configuration documentation](https://developer.android.com/privacy-and-security/security-config) describes the per-domain cleartext policy used here.

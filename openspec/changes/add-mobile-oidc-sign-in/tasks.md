# Tasks: Native Mobile OIDC Sign-In

- [x] Add `oidc` and `oidc_default_store` to `apps/open_ecommerce_front/pubspec.yaml`.
- [x] Create `lib/core/auth/mobile_account_auth.dart` and wire `dart.library.io` in `lib/core/auth/browser_account_auth.dart`.
- [x] Configure `oidcRedirectScheme` and `minSdk >= 23` in `android/app/build.gradle.kts` and debug `http` `<queries>` in `android/app/src/debug/AndroidManifest.xml`.
- [x] Add `io.openecommerce.front://oauth2redirect` to `open-ecommerce-browser` in `apis/OpenEcommerceCore/infra/keycloak/realm-export.json` and update running Keycloak client.
- [x] Run `flutter analyze` and `flutter test`, then verify native sign-in launch on the connected Xiaomi device.

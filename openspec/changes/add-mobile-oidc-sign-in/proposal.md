# Proposal: Native Mobile OIDC Authorization Code + PKCE Sign-In

## Goal

Enable normal OIDC Authorization Code + PKCE sign-in on native mobile (Android) in `apps/open_ecommerce_front` without embedding password inputs (`OE-SEC-001` / `OE-SEC-002`).

## Scope

- Add `oidc` and `oidc_default_store` dependencies to `apps/open_ecommerce_front/pubspec.yaml`.
- Implement `lib/core/auth/mobile_account_auth.dart` using `OidcUserManager.lazy` + `OidcDefaultStore` and custom-scheme redirect `io.openecommerce.front://oauth2redirect`.
- Route `dart.library.io` in `lib/core/auth/browser_account_auth.dart` to `mobile_account_auth.dart`.
- Configure `oidcRedirectScheme = "io.openecommerce.front"` and `minSdk = maxOf(flutter.minSdkVersion, 23)` in `android/app/build.gradle.kts`, plus debug `<queries>` for `http` in `android/app/src/debug/AndroidManifest.xml`.
- Register `io.openecommerce.front://oauth2redirect` in `apis/OpenEcommerceCore/infra/keycloak/realm-export.json` for client `open-ecommerce-browser`.

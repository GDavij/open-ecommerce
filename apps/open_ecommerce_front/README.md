# Open Ecommerce frontend

Flutter workspaces for Administration, Executive Overview, Sales, Stock, Finance, Human Resources, Logistics, Field Courier, Fiscal, Customer Storefront, Billing, Developer Integrations and Audit.

Administrator has administration access only. Each profile has an explicit permission ceiling and a separate identity in the local demonstration realm. The B2C Storefront belongs to Customer; Field Courier sees assigned delivery work.

Read [workspace profiles](../../docs/security/workspace-profiles.md) before starting the local demonstration. For normal browser account sign-in, configure the local browser client from the repository root with `python scripts/security/configure-browser-sign-in.py`, then run `flutter run -d chrome --web-port 8080` here. To expose the separate demonstration entry after provisioning its identities, run:

```sh
flutter run -d chrome --web-port 8080 --dart-define=OPEN_ECOMMERCE_DEMO_PROFILES=true
flutter test --dart-define=OPEN_ECOMMERCE_DEMO_PROFILES=true
```

The flag defaults to false. An enabled build offers **Open local demo** explicitly. Normal signed-in accounts use only their issuer-assigned workspace, with sign-out and session handling; the demo chooser cannot replace an account session. Native-phone sign-in, deployment and trusted role provisioning remain separate.

The Android host and **Android Local Demo** Android Studio run configuration are prepared. Read [Android debug setup](../../docs/android-debug-setup.md) for import, future SDK/device prerequisites and USB connectivity. Android builds and phone GPS acceptance are pending.

Read [frontend architecture](../../docs/frontend-architecture.md) for the feature/workspace screens, domain/resource API services and shared authenticated transport. `lib/domains/*/data` owns API calls; the former all-domain `ApiClient` has been removed.

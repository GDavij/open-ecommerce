# Local commerce and delivery acceptance

This demonstration traces a synthetic catalogue item from stock administration through storefront purchase, dispatch and delivery. It uses separate local infrastructure and a simulated route near Franca, São Paulo. The [zero-data Web/Android/GPS plan](zero-data-web-android-gps-test-plan.md) covers the separate device-location acceptance.

## Architecture and scope

Stock owns the catalogue and inventory. Ordering owns carts, orders and payment decisions. Shipping creates the shipment, assigns it through a delivery manifest and persists waypoints and delivery status. Audit records integration events. Modules coordinate through Wolverine. The browser and native Linux app use the same API and stream updates from Shipping.

The current commerce demonstration covers a stock operator publishing a catalogue entry and a customer purchasing it in the storefront. Supplier procurement is a separate workflow. This guide does not establish seller-specific catalogue ownership, settlements, commissions or disputes.

Payment during this run is handled by the local authorizer. Operate the demo with synthetic products, accounts, address, order and shipment. If the delivery path requires fiscal clearance, use the repository's configured QA-only fiscal path and keep provider calls disabled.

## Prepare the environment

Use a checkout of the delivery branch, a .NET 10 SDK, Flutter, Podman, and the Linux desktop dependencies reported by `flutter doctor -v`. Follow the [local acceptance bootstrap](local-acceptance-bootstrap.md) to build the API from this delivery checkout and provision its dedicated PostgreSQL, RabbitMQ and identity realm. Use loopback binds, dedicated volumes and accounts, and isolated API/issuer URLs. The development Compose file fixes container names and ports, so changing the Compose project name alone does not isolate it.

Before running a test, confirm that the API and all module connections reach the dedicated instances and that any per-run scenario settings use a separate database. Verify readiness and migrated schemas before making requests. Keep the external payment and logistics scenario switches off for the local checkout check. The dedicated business data is created through the normal interfaces. No reset or seed endpoint is needed by the two-product test.

## Verify checkout through the API

With the isolated TestServer environment exported, from the repository root run:

```sh
OPEN_ECOMMERCE_ISOLATED_CHECKOUT=1 dotnet test \
  apis/OpenEcommerceCore/tests/Core.Integration.Tests/Core.Integration.Tests.csproj \
  --filter FullyQualifiedName~TwoProductCheckoutTests
```

Require one executed test. It creates two distinct products, places one unit of one and two of the other in a cart, and submits a local refusal. Check that the stock counts are restored, the cart is unchanged and there is no recorded order or order event. The retry must persist one paid order with two lines, lower both stock counts, clear the cart and publish the two order events. Wolverine's tracked activity observes the API request and subsequent message processing. It does not establish that a specific event traversed an external broker.

## Exercise the app journey

Use an isolated identity issuer that advertises the same origin expected by the API and both clients. Register the exact Web return and sign-out URI for the chosen origin. Use separate [workspace roles](security/workspace-profiles.md) for each part of the flow.

The dedicated launcher starts with an administration account. Create the synthetic business accounts in the same runtime before using their workspaces:

```sh
python3 scripts/acceptance/provision-lab-account.py "$runtime" StockManager
python3 scripts/acceptance/provision-lab-account.py "$runtime" Customer
python3 scripts/acceptance/provision-lab-account.py "$runtime" LogisticsManager
python3 scripts/acceptance/provision-lab-account.py "$runtime" HRManager
python3 scripts/acceptance/provision-lab-account.py "$runtime" Driver --courier-id COURIER_UUID
```

Create the courier through the Shipping roster workflow before provisioning its account. The commands add one fresh account per call and store its login in the private runtime. The normal Flutter clients still use their configured authorization-code flow.

1. Sign in as a stock operator and create a labelled synthetic brand and two catalogue products. Record the initial stock. Sign in as the demo customer and buy those products in the storefront. Confirm that the order is persisted and the shipment belongs to it.
2. Sign in as the logistics operator. Select the generated shipment and a provisioned courier in a new delivery manifest and dispatch it. Confirm the assigned shipment is visible to that courier. Use the existing shipment associated with the order.
3. Open the shipment's tracking view. Use the replay command below with the tracking number and UUID of the same synthetic shipment. Observe live waypoints and reload the view to confirm the server has retained the route. A second courier should be denied access to the assigned shipment.
4. As the assigned courier, submit an invalid confirmation PIN and confirm the status stays unchanged. With the synthetic recipient's correct PIN, confirm delivery and reload to verify `Delivered` and the completed route.
5. Repeat the journey with separate fixtures in Flutter Web and native Linux. Record the client, build command, user role, transport, result and timestamp at each checkpoint. Keep access tokens, PINs and credentials out of screenshots and receipts.

### Replay the synthetic Franca route

```sh
python3 scripts/acceptance/replay-franca-route.py \
  --api-base http://127.0.0.1:15000 \
  --tracking TRACKING_NUMBER \
  --shipment-id SHIPMENT_UUID \
  --token-file PRIVATE_SHORT_LIVED_LAB_TOKEN_FILE
```

Use a short-lived token belonging to the assigned synthetic courier and keep the local token file outside the project. The tool sends six time-paced WGS84 latitude/longitude pairs through the authenticated HTTP waypoint endpoint. It computes plausible speed and heading from the interval and distance and checks the stored positions and increasing server timestamps through the tracking API. The server timestamps the arrival of each sample. The sample path is synthetic and does not constitute a road-routing result. A fully recorded matching route is read back without another write. If a run was interrupted after submitting some points, use a fresh synthetic shipment to repeat it.

## Client builds and coverage

From `apps/open_ecommerce_front`, set `OPEN_ECOMMERCE_API_URL` and `OPEN_ECOMMERCE_OIDC_AUTHORITY` as Dart defines when building for your isolated instance. Build Web with `flutter build web --release` and serve `build/web` from the configured callback origin. Build native Linux with `flutter build linux --release` and launch the executable in the generated bundle. Linux listens for the authorization return at `http://127.0.0.1:17683/oidc/callback`. Keep that exact URI in the public identity client's login and logout settings and leave the port free on the desktop. Run the app journey above on both. The [Android guide](android-debug-setup.md) covers the debug build, USB reverse and later execution on the phone.

Record only executed results in [the checkout verification tasks](../openspec/changes/verify-two-product-checkout/tasks.md) and [the Franca lab tasks](../openspec/changes/reproduce-franca-lab/tasks.md). Windows and macOS are outside the local demonstration run. The physical phone and physical GPS have their own acceptance evidence.

## Identity theme

The isolated realm uses the `open-ecommerce` sign-in theme. The bootstrap stages its public assets for the unprivileged Keycloak service. Inter is served by the realm using the bundled Latin variable font under the SIL Open Font License. The styles follow Flutter's light surfaces, typography, spacing and control radii. The primary action uses a deeper indigo for legible white text. The app's in-session theme toggle does not control the identity provider's page.

Build and start the isolated stack and the Web client as described above. From **Sign in**, verify that the browser opens the themed page. Check the keyboard focus indicator, the password reveal control and the error state after submitting an empty form. Repeat in a 360 px viewport. For acceptance, use a synthetic account, check that the application returns to its assigned workspace, sign out and verify re-entry. Repeat from the native Linux client, which receives the authorization response on the registered IPv4 loopback callback.

The isolated Web build opened the themed sign-in page using S256 and its registered Web return address. The lab served the bundled font byte-for-byte, the page loaded Inter, its card radius was 12 px and keyboard focus moved from username to password with a visible 2 px outline. At 360 px viewport width there was no horizontal overflow. Empty submission produced the Keycloak invalid-credentials state. Successful account authentication and callback verification on Web and Linux remain pending.

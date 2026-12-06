# Isolated local acceptance environment

Use this workflow to start from empty PostgreSQL databases while other Open Ecommerce environments remain available. The workflow uses a rootless Podman pod with its own internal network, generated names and new volumes. All published ports bind to IPv4 loopback. The API and Keycloak share a network namespace so their issuer URL is identical inside the pod and on the host.

## Prerequisites

- Linux, rootless Podman, Python 3, .NET 10 SDK and a local NuGet package directory with the application's dependencies.
- Cached Podman images referenced in [acceptance.py](../tools/local-acceptance/acceptance.py). The launcher uses `--pull=never` for its containers.
- For frontend builds, Flutter with cached Web and Linux build tools and Dart dependencies. Linux additionally needs CMake, Ninja, a C++ compiler, GTK and libsecret development packages. Interactive Linux sign-in requires a desktop session and a system browser and an available callback port.
- Free host ports `15000`, `15085`, `15180`, `15172`, `15183`, `15100` and `17683`.

## Start

Run these commands from the repository root. Replace the package directory with your populated offline NuGet cache. Use a fresh path outside the checkout on every run.

```bash
runtime="$(mktemp -d)/runtime"
tools/local-acceptance/acceptance.py prepare "$runtime"
tools/local-acceptance/build-backend.sh "$runtime" /path/to/offline/nuget-packages
tools/local-acceptance/acceptance.py up "$runtime"
tools/local-acceptance/acceptance.py status "$runtime"
```

| Surface | Host address |
| --- | --- |
| API health | `http://127.0.0.1:15000/healthz` |
| Keycloak issuer | `http://127.0.0.1:15085/realms/openecommerce` |
| Web | `http://127.0.0.1:15180` |
| RabbitMQ AMQP | `127.0.0.1:15172` |
| RabbitMQ MQTT | `127.0.0.1:15183` |
| Azurite Blob | `http://127.0.0.1:15100/acceptance` |

PostgreSQL is reachable only inside the pod. The launcher sets all nine database connections explicitly and checks application tables separately from the HTTP health route. No fixture seed, reset, test token or scenario double is enabled. Fiscal reference rows may be created by the API's startup worker. Inspect business-state counters before adding acceptance data.

The Keycloak overlay removes source-export credentials and users, then creates one disposable application Administrator. Read the generated login from the private runtime file `local-login.env`. Administrator exercises the administration workspace. Business acceptance requires separate users provisioned in the same isolated realm with the relevant roles. The overlay removes the legacy realm frontend URL and registers the exact Web and Linux callbacks plus the existing mobile URI, without editing the source realm. The generated realm import and environment files belong in the runtime directory only. A Python protocol probe against the local HTTP issuer received Keycloak's “Cookie not found” response because its standard cookie jar did not send `Secure` cookies over HTTP. The builds and issuer metadata were checked, but authenticated browser sign-in and logout are not yet verified; use a browser-based run or resolve the local cookie/HTTPS configuration before claiming those flows.

## Run Web or Linux

```bash
tools/local-acceptance/build-frontend.sh "$runtime" web
python3 -m http.server 15180 --bind 127.0.0.1 --directory "$runtime/frontend-web/build/web"
```

Keep the Web server in its own terminal and open the Web address using the exact `127.0.0.1` origin. Build Linux in a second terminal if needed.

```bash
tools/local-acceptance/build-frontend.sh "$runtime" linux
"$runtime/frontend-linux/build/linux/x64/release/bundle/open_ecommerce_front"
```

Use the machine's architecture directory for non-x64 Linux. Authenticated Linux acceptance uses the delivery application's Linux callback implementation. The app opens its desktop browser and listens on `http://127.0.0.1:17683/oidc/callback`. Keep that port free. Validate Web and Linux sign-in separately. An imported realm and a successful build do not exercise a desktop callback.

## Fresh schema and migration history

The Stock database's five committed migrations end in January 2024. EF Core detects changes between their snapshot and the current model. Customers has a current model and no migration files. Applying migrations at application startup cannot establish both schemas on a blank database.

The disposable schema tool runs before the API. It validates the exact pod connection, role, database and generated database marker, then refuses databases with application or migration tables. It executes the current EF model's DDL in a transaction for each module. It creates no EF migration history. Normal application startup can still log the Stock migration warning, and Customers can create an empty migration-history table.

For existing Stock databases, inspect the migration history, actual tables and constraints, and distinguish migrations-based installs from schemas previously created by EF or manually. Validate the diff against representative backups before deciding how to update the snapshot and backfill new fields. For existing Customers databases, distinguish empty, migrations-history-only and populated schemas before planning an initial migration or adopting history. The local tool has no adoption path.

## Stop

Stop the Web server with Ctrl+C in its terminal, then stop only this pod.

```bash
tools/local-acceptance/acceptance.py stop "$runtime"
```

The pod, its volumes and private runtime files remain available for inspection. A new empty run requires a new runtime directory. Use the generated run ID to identify which resources belong to a finished run before any cleanup.

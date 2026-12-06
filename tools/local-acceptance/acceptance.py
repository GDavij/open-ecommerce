#!/usr/bin/env python3
"""Run only a new, labelled local acceptance pod. No registry pulls."""
import argparse
import base64
import json
import os
from pathlib import Path
import re
import secrets
import shutil
import socket
import subprocess
import sys
import time
import urllib.error
import urllib.request

ROOT = Path(__file__).resolve().parents[2]
INFRA = ROOT / "apis/OpenEcommerceCore/infra"
LABEL = "io.openecommerce.local-acceptance"
IMAGES = {
    "postgres": "docker.io/library/postgres:17-alpine",
    "rabbit": "docker.io/library/rabbitmq:4.0-management-alpine",
    "azurite": "mcr.microsoft.com/azure-storage/azurite:3.33.0",
    "keycloak": "quay.io/keycloak/keycloak:26.0",
    "dotnet": "mcr.microsoft.com/dotnet/sdk:10.0",
}
PORTS = {15000: 15000, 15085: 15085, 15172: 5672, 15183: 1883, 15100: 10000}
AUTHORITY = "http://127.0.0.1:15085/realms/openecommerce"
WEB_ORIGIN = "http://127.0.0.1:15180"
LINUX_CALLBACK = "http://127.0.0.1:17683/oidc/callback"
DB_NAMES = {
    "AUDIT": "oe_audit",
    "CUSTOMERS": "oe_customers",
    "FINANCE": "oe_finance",
    "HUMAN_RESOURCES": "oe_hr",
    "INVOICING": "oe_invoicing",
    "ORDERING": "oe_ordering",
    "SHIPPING": "oe_shipping",
    "STOCK": "oe_stock",
    "USER_ACCESS": "oe_user_access",
}
HTTP = urllib.request.build_opener(urllib.request.ProxyHandler({}))


def podman(*args, **kwargs):
    return subprocess.run(["podman", "--remote=false", *args], check=True, text=True, **kwargs)


def output(*args):
    return podman(*args, capture_output=True).stdout.strip()


def wait_for(label, predicate, seconds=240):
    deadline = time.monotonic() + seconds
    while time.monotonic() < deadline:
        if predicate():
            print(f"{label}: ready", flush=True)
            return
        time.sleep(2)
    raise RuntimeError(f"{label} did not become ready in {seconds} seconds.")


def succeeds(*args):
    try:
        podman(*args, stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL, timeout=12)
        return True
    except (subprocess.CalledProcessError, subprocess.TimeoutExpired):
        return False


def azurite_ready():
    try:
        with HTTP.open("http://127.0.0.1:15100/acceptance", timeout=4) as response:
            return response.headers.get("Server", "").startswith("Azurite-Blob/")
    except urllib.error.HTTPError as error:
        return error.headers.get("Server", "").startswith("Azurite-Blob/")
    except OSError:
        return False


def http_json(url):
    try:
        with HTTP.open(url, timeout=4) as response:
            return json.load(response)
    except (OSError, ValueError, urllib.error.URLError):
        return {}


def private_env(path, values):
    path.write_text("".join(f"{key}={value}\n" for key, value in values.items()))


def prepare(runtime):
    if runtime.is_relative_to(ROOT):
        raise RuntimeError("The runtime directory must be outside the checkout.")
    runtime.mkdir(mode=0o700)
    run = "oe-accept-" + secrets.token_hex(4)
    (runtime / "run-id").write_text(run + "\n")
    (runtime / "scenario").mkdir()
    pg_admin, pg_app, rabbit, realm_admin, console_admin = (secrets.token_hex(24) for _ in range(5))
    azure_key = base64.b64encode(secrets.token_bytes(32)).decode()

    private_env(runtime / "postgres.env", {
        "POSTGRES_USER": "oe_lab_admin", "POSTGRES_PASSWORD": pg_admin, "POSTGRES_DB": "postgres",
    })
    private_env(runtime / "rabbit.env", {
        "RABBITMQ_DEFAULT_USER": "oe_acceptance", "RABBITMQ_DEFAULT_PASS": rabbit,
        "RABBITMQ_DEFAULT_VHOST": "oe_acceptance",
    })
    private_env(runtime / "azurite.env", {"AZURITE_ACCOUNTS": f"acceptance:{azure_key}"})
    private_env(runtime / "keycloak.env", {
        "KC_BOOTSTRAP_ADMIN_USERNAME": "acceptance-console",
        "KC_BOOTSTRAP_ADMIN_PASSWORD": console_admin,
        "KC_HOSTNAME": "http://127.0.0.1:15085",
        "KC_HTTP_PORT": "15085",
    })
    private_env(runtime / "api.env", {
        **{
            f"{module}_POSTGRES_DATABASE":
                f"Host=127.0.0.1;Port=5432;Database={database};Username=oe_acceptance;Password={pg_app}"
            for module, database in DB_NAMES.items()
        },
        "OE_ACCEPTANCE_RUN_ID": run,
        "ASPNETCORE_ENVIRONMENT": "Development",
        "ASPNETCORE_URLS": "http://0.0.0.0:15000",
        "OIDC_AUTHORITY": AUTHORITY,
        "OIDC_REQUIRE_HTTPS_METADATA": "false",
        "OPEN_ECOMMERCE_TEST_TOKEN": "false",
        "SEED_DATABASE": "false",
        "MESSAGE_BROKER_PROVIDER": "RabbitMQ",
        "RABBITMQ_CORE_CONNECTION_STR": f"amqp://oe_acceptance:{rabbit}@127.0.0.1:5672/oe_acceptance",
        "Mqtt__Host": "127.0.0.1",
        "Mqtt__Port": "1883",
        "Mqtt__Username": "oe_acceptance",
        "Mqtt__Password": rabbit,
        "Azure_Blob_Storage_Connection_String":
            f"DefaultEndpointsProtocol=http;AccountName=acceptance;AccountKey={azure_key};"
            "BlobEndpoint=http://127.0.0.1:10000/acceptance;",
        "ScenarioDoubles__Database": "/acceptance-state/scenarios.db",
        "ScenarioDoubles__Payment": "http://127.0.0.1:1/",
        "ScenarioDoubles__Logistics": "http://127.0.0.1:1/",
        "ScenarioDoubles__Approval": "http://127.0.0.1:1/",
        "ENABLE_AWS_OBSERVABILITY": "false",
        "AWS_EC2_METADATA_DISABLED": "true",
        "OTEL_SDK_DISABLED": "true",
        "DOTNET_CLI_TELEMETRY_OPTOUT": "1",
        "DOTNET_CLI_HOME": "/tmp",
    })
    databases = "\n".join(f"CREATE DATABASE {database} OWNER oe_acceptance;" for database in DB_NAMES.values())
    markers = "".join(
        (f"\\connect {database}\n"
         "SET ROLE oe_acceptance;\n"
         "CREATE SCHEMA oe_acceptance_guard;\n"
         "CREATE TABLE oe_acceptance_guard.run (run_id text NOT NULL UNIQUE);\n"
         f"INSERT INTO oe_acceptance_guard.run VALUES ('{run}');\n"
         "RESET ROLE;\n")
        for database in ("oe_stock", "oe_customers")
    )
    (runtime / "new-databases.sql").write_text(
        f"CREATE ROLE oe_acceptance LOGIN PASSWORD '{pg_app}';\n{databases}\n{markers}"
    )
    (runtime / "rabbitmq.conf").write_text("mqtt.vhost = oe_acceptance\nmqtt.allow_anonymous = false\n")
    (runtime / "rabbitmq.conf").chmod(0o644)
    realm = json.loads((INFRA / "keycloak/realm-export.json").read_text())
    # Realm-level frontend URLs override the container hostname in Keycloak.
    realm.pop("frontendUrl", None)
    realm.get("attributes", {}).pop("frontendUrl", None)
    realm["users"] = [{
        "username": "acceptance-admin", "enabled": True, "emailVerified": True,
        "firstName": "Local", "lastName": "Acceptance", "email": "acceptance@example.invalid",
        "realmRoles": ["Administrator"],
        "credentials": [{"type": "password", "value": realm_admin, "temporary": False}],
    }]
    for client in realm["clients"]:
        client.pop("secret", None)
        client["directAccessGrantsEnabled"] = False
        if client["clientId"] == "open-ecommerce-browser":
            native = "io.openecommerce.front://oauth2redirect"
            client["redirectUris"] = [f"{WEB_ORIGIN}/oidc-redirect.html", LINUX_CALLBACK, native]
            client["webOrigins"] = [WEB_ORIGIN]
            client.setdefault("attributes", {})["post.logout.redirect.uris"] = "##".join((f"{WEB_ORIGIN}/oidc-redirect.html", LINUX_CALLBACK, native))
        elif client.get("publicClient"):
            client["standardFlowEnabled"] = False
            client["redirectUris"] = []
            client["webOrigins"] = []
    # The Keycloak image reads the bind-mounted file as its unprivileged user.
    # The private parent directory prevents access from other host users.
    (runtime / "realm.json").write_text(json.dumps(realm))
    (runtime / "realm.json").chmod(0o644)
    private_env(runtime / "local-login.env", {
        "OE_REALM_USERNAME": "acceptance-admin", "OE_REALM_PASSWORD": realm_admin,
    })
    print(f"{run}: private runtime prepared at {runtime}")


def id_for(runtime):
    run = (runtime / "run-id").read_text().strip()
    if not re.fullmatch(r"oe-accept-[0-9a-f]{8}", run):
        raise RuntimeError("Invalid local acceptance runtime marker.")
    return run


def guard_pod(run):
    if output("pod", "inspect", "--format", f'{{{{index .Labels "{LABEL}"}}}}', run) != run:
        raise RuntimeError("Pod ownership does not match this runtime.")


def up(runtime, backend):
    run = id_for(runtime)
    api = backend / "api"
    schema = backend / "schema"
    if not (api / "Core.API.dll").is_file() or not (schema / "LocalAcceptanceSchema.dll").is_file():
        raise RuntimeError("Publish the API and schema helper before starting the pod.")
    ports = [*PORTS, 15180, 17683]
    for port in ports:
        # A bind, unlike an open socket probe, also catches conflicting wildcards.
        with socket.socket() as probe:
            try:
                probe.bind(("127.0.0.1", port))
            except OSError as error:
                raise RuntimeError(f"Loopback port {port} is unavailable.") from error
    for image in IMAGES.values():
        if not succeeds("image", "exists", image):
            raise RuntimeError(f"Required local image is missing: {image}")
    if (runtime / "started").exists():
        raise RuntimeError("This runtime has already started. Prepare a new one for a fresh run.")
    (runtime / "started").touch(exist_ok=False)
    network = f"{run}-net"
    podman("network", "create", "--internal", "--label", f"{LABEL}={run}", network)
    for component in ("postgres", "rabbit", "azurite"):
        podman("volume", "create", "--label", f"{LABEL}={run}", f"{run}-{component}-data")
    publish = [arg for host, container in PORTS.items() for arg in ("--publish", f"127.0.0.1:{host}:{container}")]
    podman("pod", "create", "--name", run, "--network", network, "--label", f"{LABEL}={run}", *publish)

    def container(component, image, options, command=(), transient=False):
        lifecycle = ["--rm"] if transient else ["--detach"]
        podman("run", *lifecycle, "--pull=never", "--pod", run, "--name", f"{run}-{component}",
               "--label", f"{LABEL}={run}", *options, IMAGES[image], *command)

    container("postgres", "postgres", [
        "--env-file", str(runtime / "postgres.env"),
        "--volume", f"{run}-postgres-data:/var/lib/postgresql/data",
    ])
    # RabbitMQ reads this non-secret file as an unprivileged container user.
    plugins = runtime / "enabled_plugins"
    plugins.write_bytes((INFRA / "rabbitmq/enabled_plugins").read_bytes())
    plugins.chmod(0o644)
    container("rabbit", "rabbit", [
        "--env-file", str(runtime / "rabbit.env"),
        "--volume", f"{run}-rabbit-data:/var/lib/rabbitmq",
        "--volume", f"{plugins}:/etc/rabbitmq/enabled_plugins:ro",
        "--volume", f"{runtime}/rabbitmq.conf:/etc/rabbitmq/conf.d/90-acceptance.conf:ro",
    ])
    container("azurite", "azurite", [
        "--env-file", str(runtime / "azurite.env"),
        "--volume", f"{run}-azurite-data:/data",
    ], ["azurite-blob", "--blobHost", "0.0.0.0", "--location", "/data", "--silent"])
    # Only public theme assets need to be readable by Keycloak's container user.
    themes = runtime / "themes"
    shutil.copytree(INFRA / "keycloak/themes", themes)
    for path in (themes, *themes.rglob("*")):
        path.chmod(0o755 if path.is_dir() else 0o644)
    container("keycloak", "keycloak", [
        "--env-file", str(runtime / "keycloak.env"),
        "--volume", f"{runtime}/realm.json:/opt/keycloak/data/import/openecommerce-realm.json:ro",
        "--volume", f"{themes}:/opt/keycloak/themes:ro",
    ], ["start-dev", "--import-realm"])
    wait_for("PostgreSQL", lambda: succeeds("exec", f"{run}-postgres", "pg_isready",
                                            "-h", "127.0.0.1", "-U", "oe_lab_admin", "-d", "postgres"))
    # The image's temporary setup server has no TCP listener. Provision only after
    # the permanent server responds and keep the credential-bearing SQL out of logs.
    sql = (runtime / "new-databases.sql").read_text()
    with (runtime / "postgres-provision.log").open("w") as log:
        podman("exec", "-i", f"{run}-postgres", "psql", "-Xq", "-v", "ON_ERROR_STOP=1",
               "-U", "oe_lab_admin", "-d", "postgres", input=sql, stdout=log, stderr=log)
    container("schema", "dotnet", [
        "--env-file", str(runtime / "api.env"),
        "--volume", f"{schema}:/schema:ro",
    ], ["dotnet", "/schema/LocalAcceptanceSchema.dll"], transient=True)
    wait_for("RabbitMQ AMQP", lambda: succeeds("exec", f"{run}-rabbit",
                                              "rabbitmq-diagnostics", "-q", "check_protocol_listener", "amqp"))
    wait_for("RabbitMQ MQTT", lambda: succeeds("exec", f"{run}-rabbit",
                                              "rabbitmq-diagnostics", "-q", "check_protocol_listener", "mqtt"))
    wait_for("Azurite Blob", azurite_ready)
    wait_for("Keycloak issuer", lambda: http_json(f"{AUTHORITY}/.well-known/openid-configuration")
             .get("issuer") == AUTHORITY)
    container("api", "dotnet", [
        "--env-file", str(runtime / "api.env"),
        "--volume", f"{api}:/app:ro",
        "--volume", f"{runtime}/scenario:/acceptance-state",
        "--workdir", "/app",
    ], ["dotnet", "/app/Core.API.dll"])
    wait_for("Core API", lambda: bool(http_json("http://127.0.0.1:15000/healthz")))
    status(runtime)


def status(runtime):
    run = id_for(runtime)
    guard_pod(run)
    podman("ps", "--filter", f"label={LABEL}={run}", "--format", "{{.Names}}\t{{.Status}}")
    expected = {
        "oe_stock": "Products", "oe_customers": "Customers", "oe_ordering": "Orders",
        "oe_shipping": "shipments", "oe_audit": "AuditLogs",
    }
    for database, table in expected.items():
        sql = f"""select count(*) from pg_tables where schemaname = 'public' and tablename = '{table}'"""
        found = output("exec", f"{run}-postgres", "psql", "-XAtq", "-v", "ON_ERROR_STOP=1",
                       "-U", "oe_lab_admin", "-d", database, "-c", sql)
        if found != "1":
            raise RuntimeError(f"Schema readiness check failed for {database}.{table}.")
        print(f"{database}.{table}: present")


def main():
    os.umask(0o077)
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("operation", choices=("prepare", "up", "status", "stop"))
    parser.add_argument("runtime", type=Path)
    parser.add_argument("--backend", type=Path, help="Directory containing the published api and schema directories")
    args = parser.parse_args()
    runtime = args.runtime.resolve()
    if args.operation == "prepare":
        prepare(runtime)
    elif args.operation == "up":
        up(runtime, args.backend.resolve() if args.backend else runtime / "backend")
    elif args.operation == "status":
        status(runtime)
    else:
        run = id_for(runtime)
        guard_pod(run)
        podman("pod", "stop", "--time", "60", run)


if __name__ == "__main__":
    try:
        main()
    except (OSError, RuntimeError, subprocess.CalledProcessError) as error:
        print(f"Local acceptance: {error}", file=sys.stderr)
        sys.exit(1)

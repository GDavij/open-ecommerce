#!/usr/bin/env python3
"""Provision an issuer-backed account for an isolated acceptance run."""

import argparse
import json
import os
import re
import secrets
import urllib.error
import urllib.parse
import urllib.request
import uuid
from pathlib import Path

ORIGIN = "http://127.0.0.1:15085"
REALM = "/admin/realms/openecommerce"
ROLES = ("StockManager", "Customer", "LogisticsManager", "HRManager", "Driver")


class NoRedirect(urllib.request.HTTPRedirectHandler):
    def redirect_request(self, request, response, code, message, headers, new_url):
        return None


class LocalIssuer:
    def __init__(self, runtime):
        self.opener = urllib.request.build_opener(urllib.request.ProxyHandler({}), NoRedirect())
        self.token = None
        values = dict(line.split("=", 1) for line in (runtime / "keycloak.env").read_text().splitlines() if line)
        if values.get("KC_HOSTNAME") != ORIGIN or values.get("KC_BOOTSTRAP_ADMIN_USERNAME") != "acceptance-console":
            raise RuntimeError("the identity settings do not identify the dedicated acceptance issuer")
        token = self.request("POST", "/realms/master/protocol/openid-connect/token", {
            "grant_type": "password",
            "client_id": "admin-cli",
            "username": "acceptance-console",
            "password": values["KC_BOOTSTRAP_ADMIN_PASSWORD"],
        }, form=True)
        self.token = token["access_token"]

    def request(self, method, path, body=None, *, form=False):
        headers = {"Content-Type": "application/x-www-form-urlencoded" if form else "application/json"}
        if self.token is not None:
            headers["Authorization"] = f"Bearer {self.token}"
        data = (urllib.parse.urlencode(body) if form else json.dumps(body)).encode() if body is not None else None
        request = urllib.request.Request(ORIGIN + path, method=method, headers=headers, data=data)
        try:
            with self.opener.open(request, timeout=10) as response:
                content = response.read()
                if response.status == 201:
                    return response.headers.get("Location")
                return json.loads(content) if content else None
        except urllib.error.HTTPError as error:
            raise RuntimeError(f"issuer request {method} {path.split('?')[0]} returned HTTP {error.code}") from None

    def allow_admin_courier_assignment(self):
        profile = self.request("GET", REALM + "/users/profile")
        attributes = profile.setdefault("attributes", [])
        if any(attribute.get("name") == "courier_id" for attribute in attributes):
            return
        attributes.append({
            "name": "courier_id",
            "displayName": "Shipping courier identity",
            "multivalued": False,
            "permissions": {"view": ["admin"], "edit": ["admin"]},
        })
        self.request("PUT", REALM + "/users/profile", profile)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("runtime", type=Path, help="runtime prepared by the isolated acceptance launcher")
    parser.add_argument("role", choices=ROLES)
    parser.add_argument("--courier-id", type=uuid.UUID, help="existing Shipping courier UUID for a Driver")
    args = parser.parse_args()
    if (args.role == "Driver") != (args.courier_id is not None):
        parser.error("provide --courier-id only and always for the Driver role")

    runtime = args.runtime.resolve(strict=True)
    run = (runtime / "run-id").read_text().strip()
    if not re.fullmatch(r"oe-accept-[0-9a-f]{8}", run) or runtime.stat().st_mode & 0o077:
        raise RuntimeError("use the private runtime directory created by the acceptance launcher")
    issuer = LocalIssuer(runtime)
    role = issuer.request("GET", REALM + "/roles/" + args.role)
    if args.courier_id is not None:
        issuer.allow_admin_courier_assignment()

    name = f"acceptance-{args.role.lower()}-{secrets.token_hex(4)}"
    password = secrets.token_urlsafe(24)
    location = issuer.request("POST", REALM + "/users", {
        "username": name,
        "enabled": True,
        "emailVerified": True,
        "email": f"{name}@example.invalid",
        "firstName": "Local",
        "lastName": args.role,
        "credentials": [{"type": "password", "value": password, "temporary": False}],
        "requiredActions": [],
        "attributes": {"courier_id": [str(args.courier_id)]} if args.courier_id is not None else {},
    })
    user_id = uuid.UUID(urllib.parse.urlsplit(location or "").path.rsplit("/", 1)[-1])
    user = f"{REALM}/users/{user_id}"
    credential_file = runtime / f"{name}.json"
    try:
        issuer.request("POST", user + "/role-mappings/realm", [role])
        with os.fdopen(os.open(credential_file, os.O_WRONLY | os.O_CREAT | os.O_EXCL, 0o600), "w") as output:
            json.dump({"username": name, "password": password, "role": args.role}, output)
    except (OSError, RuntimeError):
        issuer.request("DELETE", user)
        raise
    print(f"Created one {args.role} fixture. Private credentials: {credential_file}")


if __name__ == "__main__":
    try:
        main()
    except (OSError, RuntimeError, ValueError, KeyError) as error:
        raise SystemExit(str(error)) from None

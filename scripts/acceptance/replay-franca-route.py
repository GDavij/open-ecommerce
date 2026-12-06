#!/usr/bin/env python3
"""Replay demo coordinates through Shipping and compare the persisted route."""

import argparse
import datetime
import ipaddress
import json
import math
import time
import urllib.error
import urllib.parse
import urllib.request
import uuid
from pathlib import Path

# Synthetic positions near the Franca reference point. Elapsed times are seconds.
ROUTE = (
    (0, -20.53860, -47.40080),
    (12, -20.53860, -47.40017),
    (25, -20.53860, -47.39951),
    (39, -20.53789, -47.39951),
    (51, -20.53728, -47.39951),
    (65, -20.53728, -47.39879),
)


def loopback_url(value):
    url = urllib.parse.urlsplit(value)
    try:
        is_loopback = ipaddress.ip_address(url.hostname or "").is_loopback
    except ValueError:
        is_loopback = False
    if not is_loopback or url.scheme not in {"http", "https"} or url.port is None:
        raise argparse.ArgumentTypeError("provide the lab's numeric loopback address and port")
    if url.path not in {"", "/"} or url.query or url.fragment or url.username is not None:
        raise argparse.ArgumentTypeError("provide a bare loopback API origin")
    return value.rstrip("/")


class NoRedirect(urllib.request.HTTPRedirectHandler):
    def redirect_request(self, request, response, code, message, headers, new_url):
        return None


def request_json(opener, base_url, token, path, body=None):
    data = json.dumps(body).encode() if body is not None else None
    request = urllib.request.Request(
        base_url + path,
        data=data,
        headers={"Authorization": f"Bearer {token}", "Content-Type": "application/json"},
    )
    try:
        with opener.open(request, timeout=10) as response:
            return json.load(response)
    except urllib.error.HTTPError as error:
        raise RuntimeError(f"Shipping returned HTTP {error.code} for {request.get_method()}") from error


def movement(previous, current):
    if previous is None:
        return 0, None
    elapsed, latitude, longitude = current
    previous_elapsed, previous_latitude, previous_longitude = previous
    north = math.radians(latitude - previous_latitude) * 6_371_000
    east = (math.radians(longitude - previous_longitude) * 6_371_000
            * math.cos(math.radians((latitude + previous_latitude) / 2)))
    heading = (math.degrees(math.atan2(east, north)) + 360) % 360
    speed_kmh = math.hypot(north, east) * 3.6 / (elapsed - previous_elapsed)
    return round(speed_kmh, 1), round(heading, 1)


def verify_history(history):
    if len(history) != len(ROUTE):
        raise RuntimeError(f"expected {len(ROUTE)} persisted points, received {len(history)}")
    timestamps = []
    for point, (_, latitude, longitude) in zip(history, ROUTE, strict=True):
        if not (math.isclose(point["latitude"], latitude, abs_tol=1e-6) and
                math.isclose(point["longitude"], longitude, abs_tol=1e-6)):
            raise RuntimeError("persisted coordinates do not match the scheduled route")
        timestamps.append(datetime.datetime.fromisoformat(point["recordedAt"]))
    if any(later <= earlier for earlier, later in zip(timestamps, timestamps[1:])):
        raise RuntimeError("the persisted route timestamps are out of order")
    return [item.isoformat() for item in timestamps]


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--api-base", required=True, type=loopback_url)
    parser.add_argument("--tracking", required=True, help="tracking number of a shipment in the lab")
    parser.add_argument("--shipment-id", required=True, type=uuid.UUID,
                        help="UUID of the dedicated synthetic shipment")
    parser.add_argument("--token-file", required=True, type=Path, help="local file with a short-lived lab token")
    args = parser.parse_args()
    token = args.token_file.read_text().strip()
    if not token or any(character.isspace() for character in token):
        parser.error("token file must contain one bearer token")

    opener = urllib.request.build_opener(urllib.request.ProxyHandler({}), NoRedirect())
    tracking_path = "/api/shipping/v1/Shipments/" + urllib.parse.quote(args.tracking, safe="")
    shipment = request_json(opener, args.api_base, token, tracking_path)
    if uuid.UUID(shipment["id"]) != args.shipment_id:
        raise RuntimeError("tracking number and synthetic shipment ID do not match")
    history = shipment["routeHistory"]
    if not history:
        if shipment["status"] not in {"Dispatched", "InTransit", "OutForDelivery"}:
            raise RuntimeError("dispatch the synthetic shipment before replay")
        waypoint_path = f"/api/shipping/v1/Shipments/{args.shipment_id}/waypoints"
        started = time.monotonic()
        previous = None
        for point in ROUTE:
            elapsed, latitude, longitude = point
            time.sleep(max(0, started + elapsed - time.monotonic()))
            speed, heading = movement(previous, point)
            request_json(opener, args.api_base, token, waypoint_path, {
                "latitude": latitude, "longitude": longitude, "speed": speed, "heading": heading,
            })
            print(f"Sent synthetic waypoint at +{elapsed}s", flush=True)
            previous = point
        history = request_json(opener, args.api_base, token, tracking_path)["routeHistory"]
    timestamps = verify_history(history)
    print(json.dumps({
        "source": "synthetic Franca route via Shipping HTTP",
        "persistedWaypoints": len(timestamps),
        "recordedAt": timestamps,
    }, indent=2))


if __name__ == "__main__":
    try:
        main()
    except (OSError, RuntimeError, ValueError, KeyError) as error:
        raise SystemExit(str(error)) from None

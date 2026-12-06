#!/usr/bin/env bash
set -euo pipefail
umask 077

if [[ $# != 2 || ( "$2" != web && "$2" != linux ) ]]; then
  printf 'Usage: %s <prepared-runtime> web|linux\n' "$0" >&2
  exit 2
fi

root="$(cd -- "$(dirname -- "$0")/../.." && pwd -P)"
runtime="$(realpath -- "$1")"
[[ "$(cat -- "$runtime/run-id")" =~ ^oe-accept-[0-9a-f]{8}$ ]]
target="$2"
frontend="$runtime/frontend-$target"
mkdir -- "$frontend"
tar -C "$root/apps/open_ecommerce_front" \
  --exclude='./.dart_tool' --exclude='./build' --exclude='./.env*' \
  --exclude='./node_modules' --exclude='*/node_modules' --exclude='*/ephemeral' \
  -cf - . | tar -xf - -C "$frontend"

cd -- "$frontend"
flutter --suppress-analytics --no-version-check pub get --offline
build_flags=()
if [[ "$target" == web ]]; then
  build_flags+=(--no-web-resources-cdn)
fi
flutter --suppress-analytics --no-version-check build "$target" "${build_flags[@]}" \
  --release --no-pub \
  --dart-define=OPEN_ECOMMERCE_API_URL=http://127.0.0.1:15000 \
  --dart-define=OPEN_ECOMMERCE_OIDC_AUTHORITY=http://127.0.0.1:15085/realms/openecommerce \
  --dart-define=OPEN_ECOMMERCE_OIDC_CLIENT_ID=open-ecommerce-browser

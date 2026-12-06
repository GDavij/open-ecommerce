#!/usr/bin/env bash
set -euo pipefail
umask 077

if [[ $# != 2 ]]; then
  printf 'Usage: %s <prepared-runtime> <offline-nuget-package-directory>\n' "$0" >&2
  exit 2
fi

root="$(cd -- "$(dirname -- "$0")/../.." && pwd -P)"
runtime="$(realpath -- "$1")"
packages="$(realpath -- "$2")"
[[ "$(cat -- "$runtime/run-id")" =~ ^oe-accept-[0-9a-f]{8}$ && -d "$packages" ]]
build="$runtime/backend"
mkdir -- "$build"
mkdir -p "$build"/{nuget,tmp,cli}
dotnet_bin="$(command -v dotnet)"

run_dotnet() {
  env -i PATH=/usr/bin:/bin LC_ALL=C.UTF-8 DOTNET_CLI_HOME="$build/cli" \
    TMPDIR="$build/tmp" DOTNET_CLI_TELEMETRY_OPTOUT=1 \
    DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 NUGET_PACKAGES="$build/nuget" \
    NUGET_CERT_REVOCATION_MODE=offline "$dotnet_bin" "$@"
}

cd -- "$root"
for flavor in api schema; do
  if [[ "$flavor" == api ]]; then
    project=apis/OpenEcommerceCore/Core.API/Core.API.csproj
  else
    project=tools/local-acceptance/schema/LocalAcceptanceSchema.csproj
  fi
  run_dotnet restore "$project" --source "$packages" -p:NuGetAudit=false \
    --artifacts-path "$build/artifacts-$flavor"
  run_dotnet publish "$project" --no-restore -c Release --disable-build-servers \
    --artifacts-path "$build/artifacts-$flavor" -o "$build/$flavor" \
    -p:UseSharedCompilation=false -p:UseAppHost=false
done

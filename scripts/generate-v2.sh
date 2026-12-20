#!/usr/bin/env bash
set -euo pipefail

spec="${1:?usage: scripts/generate-v2.sh <openapi-v2.sdk.json>}"
jar="${OPENAPI_GENERATOR_JAR:?set OPENAPI_GENERATOR_JAR to the openapi-generator-cli 7.23.0 jar}"
java_bin="${JAVA:-java}"
root="$(cd "$(dirname "$0")/.." && pwd)"
target="$root/src/ZernioV2/Generated"
work="$(mktemp -d)"
trap 'rm -rf "$work"' EXIT

jq -f "$root/scripts/normalize-spec.jq" "$spec" > "$work/spec.json"

"$java_bin" -Dfile.encoding=UTF-8 ${JAVA_OPTS:--Xmx6g} -jar "$jar" generate \
  -i "$work/spec.json" \
  -g csharp \
  -o "$work/out" \
  --skip-validate-spec \
  --global-property apiTests=false,modelTests=false,apiDocs=false,modelDocs=false \
  --additional-properties=packageName=Zernio.V2,targetFramework=net8.0,library=httpclient \
  --git-user-id=zernio-dev \
  --git-repo-id=zernio-dotnet > "$work/generator.log" 2>&1 || { cat "$work/generator.log"; exit 1; }

if compgen -G "$work/out/src/Zernio.V2/Model/ZernioV2*.cs" > /dev/null; then
  echo "a generated model uses the hand-written ZernioV2 prefix" >&2
  exit 1
fi

rm -rf "$target"
mkdir -p "$target"
cp -R "$work/out/src/Zernio.V2/Api" "$work/out/src/Zernio.V2/Client" "$work/out/src/Zernio.V2/Model" "$target/"
jq -r -f "$root/scripts/v2-operations.jq" "$spec" > "$target/ZernioV2Operations.cs"
"$root/scripts/v2-api-properties.sh" "$target/Api" > "$target/ZernioV2ClientApis.cs"
echo "Generated Zernio.V2 from $spec"

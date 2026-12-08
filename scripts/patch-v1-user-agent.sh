#!/usr/bin/env bash
set -euo pipefail

# Replaces the generator's default User-Agent (OpenAPI-Generator/<ver>/csharp)
# in a generated v1 Configuration.cs with zernio-dotnet/<version>. The version
# is a C# expression: the committed Zernio tree passes the MSBuild-written
# ZernioV2SdkVersion.Value (src/Directory.Build.targets), so the patched line
# does not change between releases; the ephemeral Late build passes a literal.
usage="usage: scripts/patch-v1-user-agent.sh <Configuration.cs> <C# version expression>"
config="${1:?$usage}"
version="${2:?$usage}"

sed -i "s|UserAgent = WebUtility.UrlEncode(\"OpenAPI-Generator/[^\"]*/csharp\");|UserAgent = \"zernio-dotnet/\" + ${version};|" "$config"

if ! grep -qF "UserAgent = \"zernio-dotnet/\" + ${version};" "$config"; then
  echo "$config: generator default User-Agent line not found, update scripts/patch-v1-user-agent.sh" >&2
  exit 1
fi

#!/usr/bin/env bash
set -euo pipefail

api_dir="${1:?usage: scripts/v2-api-properties.sh <generated Api directory>}"

printf 'namespace Zernio.V2\n{\n    public sealed partial class ZernioV2Client\n    {\n'
for file in $(ls "$api_dir"/*Api.cs | sort); do
  class="$(basename "$file" .cs)"
  property="${class%Api}"
  printf '        private Zernio.V2.Api.%s _%s;\n\n' "$class" "$class"
  printf '        public Zernio.V2.Api.%s %s => _%s ??= new Zernio.V2.Api.%s(HttpClient, Configuration);\n\n' "$class" "$property" "$class" "$class"
done
printf '    }\n}\n'

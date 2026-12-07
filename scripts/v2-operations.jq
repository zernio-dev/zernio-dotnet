def cursor_location:
  if .["x-pagination"] != "cursor" then "None"
  elif ([.parameters[]? | select(.in == "query" and .name == "cursor")] | length) > 0 then "Query"
  else "Body" end;

[
  .paths | to_entries[] | .key as $path
  | .value | to_entries[]
  | select(.key | IN("get", "post", "put", "patch", "delete"))
  | {
      method: (.key | ascii_upcase),
      path: $path,
      idempotencyRequired: (.value["x-idempotency"] == "required"),
      cursor: (.value | cursor_location)
    }
]
| sort_by(.path, .method)
| map("            new ZernioV2Operation { Method = \(.method | tojson), PathTemplate = \(.path | tojson), IdempotencyRequired = \(.idempotencyRequired), Cursor = ZernioV2CursorLocation.\(.cursor) },")
| "namespace Zernio.V2\n{\n    public static partial class ZernioV2Operations\n    {\n        internal static readonly ZernioV2Operation[] All =\n        {\n" + join("\n") + "\n        };\n    }\n}\n"

.components.schemas as $schemas
| (.. | objects | select(.anyOf? | type == "array") | .anyOf[]) |= (
    (.["$ref"]? // "") as $ref
    | if ($ref | startswith("#/components/schemas/")) then
        $schemas[$ref | ltrimstr("#/components/schemas/")] as $target
        | if ($target.type == "object" and ($target | has("additionalProperties")) and ($target | has("properties") | not))
          then $target else . end
      else . end
  )
| (.. | objects | select((.format? == "date" or .format? == "date-time") and has("pattern"))) |= del(.pattern)
| (.. | objects | select(
    ((.anyOf // .oneOf) | type == "array")
    and ((.anyOf // .oneOf) | all(.[]; .type == "string"))
    and ((.anyOf // .oneOf) | any(.[]; .format == "date" or .format == "date-time"))
  )) |= (del(.anyOf, .oneOf) + {type: "string"})
| (.. | objects | select(.type == "boolean" and (has("const") or has("enum")))) |= del(.const, .enum)

using System;

namespace Zernio.V2
{
    public enum ZernioV2CursorLocation
    {
        None,
        Query,
        Body,
    }

    public sealed class ZernioV2Operation
    {
        public ZernioV2Operation(string method, string pathTemplate, bool idempotencyRequired, ZernioV2CursorLocation cursor)
        {
            Method = method;
            PathTemplate = pathTemplate;
            IdempotencyRequired = idempotencyRequired;
            Cursor = cursor;
            Segments = Split(pathTemplate);
        }

        public string Method { get; }

        public string PathTemplate { get; }

        public bool IdempotencyRequired { get; }

        public ZernioV2CursorLocation Cursor { get; }

        internal string[] Segments { get; }

        internal static string[] Split(string path)
        {
            return path.Trim('/').Split('/');
        }

        internal int? LiteralMatches(string[] requested)
        {
            if (Segments.Length != requested.Length)
            {
                return null;
            }
            var literals = 0;
            for (var index = 0; index < Segments.Length; index++)
            {
                var segment = Segments[index];
                if (segment.StartsWith("{", StringComparison.Ordinal) && segment.EndsWith("}", StringComparison.Ordinal))
                {
                    if (requested[index].Length == 0) return null;
                    continue;
                }
                if (!string.Equals(segment, requested[index], StringComparison.Ordinal)) return null;
                literals++;
            }
            return literals;
        }
    }

    public static partial class ZernioV2Operations
    {
        public static ZernioV2Operation Find(string method, string path)
        {
            var requested = ZernioV2Operation.Split(path);
            ZernioV2Operation best = null;
            var bestLiterals = -1;
            foreach (var candidate in All)
            {
                if (!string.Equals(candidate.Method, method, StringComparison.OrdinalIgnoreCase)) continue;
                var literals = candidate.LiteralMatches(requested);
                if (literals.HasValue && literals.Value > bestLiterals)
                {
                    best = candidate;
                    bestLiterals = literals.Value;
                }
            }
            return best;
        }
    }
}

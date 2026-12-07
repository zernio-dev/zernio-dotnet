using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace Zernio.V2
{
    public sealed class ZernioV2CursorPage<T>
    {
        public ZernioV2CursorPage(IEnumerable<T> items, string nextCursor, bool hasMore)
        {
            Items = items ?? Array.Empty<T>();
            NextCursor = nextCursor;
            HasMore = hasMore;
        }

        public IEnumerable<T> Items { get; }

        public string NextCursor { get; }

        public bool HasMore { get; }
    }

    public static class ZernioV2Pages
    {
        public static async IAsyncEnumerable<T> EachAsync<T>(
            Func<string, CancellationToken, Task<ZernioV2CursorPage<T>>> fetchPage,
            [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            if (fetchPage == null) throw new ArgumentNullException(nameof(fetchPage));
            var sentCursors = new HashSet<string>(StringComparer.Ordinal);
            string cursor = null;
            while (true)
            {
                var page = await fetchPage(cursor, cancellationToken).ConfigureAwait(false);
                foreach (var item in page.Items)
                {
                    yield return item;
                }
                if (!page.HasMore || string.IsNullOrEmpty(page.NextCursor))
                {
                    yield break;
                }
                if (!sentCursors.Add(page.NextCursor))
                {
                    throw new InvalidOperationException("The API answered a cursor it already returned: " + page.NextCursor);
                }
                cursor = page.NextCursor;
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace Zernio.V2
{
    public sealed class ZernioV2CursorPage<T>
    {
        private readonly IEnumerable<T> _items = Array.Empty<T>();

        public IEnumerable<T> Items
        {
            get => _items;
            init => _items = value ?? Array.Empty<T>();
        }

        public string NextCursor { get; init; }

        public bool HasMore { get; init; }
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

namespace RealStateApp.Core.Application.Helpers
{
    public static class EnumerableExtensions
    {
        /// <summary>
        /// Transforma una colección de forma asincrónica en paralelo
        /// </summary>
        public static async Task<List<TResult>> SelectAsync<TSource, TResult>(
            this IEnumerable<TSource> source,
            Func<TSource, Task<TResult>> selector)
        {
            if (source is not ICollection<TSource> collection || collection.Count == 0)
                return [];

            var tasks = source.Select(selector).ToList();
            var results = await Task.WhenAll(tasks);
            return [.. results];
        }
    }
}

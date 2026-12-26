namespace Manji.Domain.Abstractions.Pagination
{
    /// <summary>
    /// Uma página de resultados.
    /// </summary>
    /// <param name="Items">Itens desta página.</param>
    /// <param name="Page">Número da página, começando em 1.</param>
    /// <param name="PageSize">Itens por página.</param>
    /// <param name="TotalCount">Total de itens em todas as páginas.</param>
    public sealed record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount)
    {
        public int TotalPages => TotalCount == 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
        public bool HasNextPage => Page < TotalPages;
        public bool HasPreviousPage => Page > 1;

        public PagedResult<R> Transform<R>(Func<T, R> transform)
        {
            List<R> items = [.. Items.Select(transform)];
            return new PagedResult<R>(items, Page, PageSize, TotalCount);
        }
    }
}

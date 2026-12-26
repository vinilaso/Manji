using Manji.Domain.Abstractions.Pagination;
using Microsoft.EntityFrameworkCore;

namespace Manji.Infrastructure.Extensions.System.Linq
{
    internal static class IOrderedQueryableExtensions
    {
        internal static async Task<PagedResult<T>> ToPagedResult<T>(this IOrderedQueryable<T> query, PageRequest page, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(query);
            ArgumentNullException.ThrowIfNull(page);

            int totalCount = await query.CountAsync(cancellationToken);

            List<T> items = totalCount > 0
                ? await query.Skip(page.Skip).Take(page.PageSize).ToListAsync(cancellationToken)
                : [];

            return new PagedResult<T>(items, page.Page, page.PageSize, totalCount);
        }
    }
}

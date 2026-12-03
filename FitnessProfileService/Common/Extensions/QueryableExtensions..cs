using FitnessProfileService.Common.Responses;
using Microsoft.EntityFrameworkCore;

namespace FitnessProfileService.Common.Extensions
{
    public static class QueryableExtensions
    {
        public static async Task<PaginatedResult<T>> ToPaginatedResultAsync<T>(
        this IQueryable<T> query,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
        {
            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize + 1)
                .ToListAsync(cancellationToken);

            var hasNextPage = items.Count > pageSize;

            if (hasNextPage)
                items.RemoveAt(pageSize);

            return new PaginatedResult<T>(
                items,
                pageNumber,
                pageSize,
                hasNextPage);
        }
    }
}

using Microsoft.EntityFrameworkCore;
using RestaurantApi.Models;

namespace RestaurantApi.Repositories;

public static class PaginationExtensions
{
    public static async Task<PagedData<T>> ToPagedDataAsync<T>(this IQueryable<T> query, int page, int pageSize)
    {
        var totalItems = await query.CountAsync();
        var offset = (long)(page - 1) * pageSize;
        var items = offset > int.MaxValue
            ? []
            : await query.Skip((int)offset).Take(pageSize).ToListAsync();

        return new PagedData<T>(items, totalItems);
    }
}

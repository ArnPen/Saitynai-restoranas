namespace RestaurantApi.Models;

public sealed record PagedData<T>(List<T> Items, int TotalItems);

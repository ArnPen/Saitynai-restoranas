using RestaurantApi.DTOs;
using RestaurantApi.Models;
using RestaurantApi.Repositories;

namespace RestaurantApi.Services;

public interface IReviewService
{
    Task<PagedData<ReviewDto>> GetByFoodAsync(int foodId, int page, int pageSize, Actor? actor);
    Task<ReviewDto> GetAsync(int id, Actor? actor);
    Task<ReviewDto> CreateAsync(int foodId, ReviewRequest request, Actor actor);
    Task<ReviewDto> UpdateAsync(int id, ReviewRequest request, Actor actor);
    Task DeleteAsync(int id, Actor actor);
}

public class ReviewService(IReviewRepository reviews, IFoodRepository foods, IUserRepository users) : IReviewService
{
    public async Task<PagedData<ReviewDto>> GetByFoodAsync(int foodId, int page, int pageSize, Actor? actor)
    {
        await GetVisibleFoodAsync(foodId, actor);
        var result = await reviews.GetByFoodAsync(foodId, page, pageSize);
        return new PagedData<ReviewDto>(result.Items.Select(r => r.ToDto()).ToList(), result.TotalItems);
    }

    public async Task<ReviewDto> GetAsync(int id, Actor? actor)
    {
        var review = await reviews.GetByIdAsync(id);
        if (review is null || !Access.CanView(review.Food.Category.Restaurant, actor)) throw ApiException.NotFound("Review not found.");
        return review.ToDto();
    }

    public async Task<ReviewDto> CreateAsync(int foodId, ReviewRequest request, Actor actor)
    {
        await GetVisibleFoodAsync(foodId, actor);
        if (await reviews.ExistsAsync(foodId, actor.Id))
            throw ApiException.Conflict("You have already reviewed this food.");

        var user = await users.GetByIdAsync(actor.Id) ?? throw ApiException.Unauthorized("User no longer exists.");
        var review = new Review { FoodId = foodId, UserId = actor.Id, Rating = request.Rating, Comment = request.Comment.Trim(), User = user };
        await reviews.AddAsync(review);
        return review.ToDto();
    }

    public async Task<ReviewDto> UpdateAsync(int id, ReviewRequest request, Actor actor)
    {
        var review = await reviews.GetByIdAsync(id) ?? throw ApiException.NotFound("Review not found.");
        if (review.UserId != actor.Id) throw ApiException.Forbidden();
        review.Rating = request.Rating;
        review.Comment = request.Comment.Trim();
        await reviews.SaveAsync();
        return review.ToDto();
    }

    public async Task DeleteAsync(int id, Actor actor)
    {
        var review = await reviews.GetByIdAsync(id) ?? throw ApiException.NotFound("Review not found.");
        if (!actor.IsAdmin && review.UserId != actor.Id) throw ApiException.Forbidden();
        await reviews.DeleteAsync(review);
    }

    private async Task GetVisibleFoodAsync(int foodId, Actor? actor)
    {
        var food = await foods.GetByIdAsync(foodId);
        if (food is null || !Access.CanView(food.Category.Restaurant, actor)) throw ApiException.NotFound("Food not found.");
    }
}

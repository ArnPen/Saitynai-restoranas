using RestaurantApi.DTOs;
using RestaurantApi.Models;
using RestaurantApi.Repositories;

namespace RestaurantApi.Services;

public interface IReviewService
{
    Task<PagedData<ReviewDto>> GetByFoodAsync(int restaurantId, int categoryId, int foodId, int page, int pageSize, Actor? actor);
    Task<ReviewDto> CreateAsync(int restaurantId, int categoryId, int foodId, ReviewRequest request, Actor actor);
    Task DeleteAsync(int restaurantId, int categoryId, int foodId, int reviewId, Actor actor);
}

public class ReviewService(IReviewRepository reviews, IFoodRepository foods, IUserRepository users) : IReviewService
{
    public async Task<PagedData<ReviewDto>> GetByFoodAsync(
        int restaurantId, int categoryId, int foodId, int page, int pageSize, Actor? actor)
    {
        await GetVisibleFoodAsync(restaurantId, categoryId, foodId, actor);
        var result = await reviews.GetByFoodAsync(foodId, page, pageSize);
        return new PagedData<ReviewDto>(result.Items.Select(r => r.ToDto()).ToList(), result.TotalItems);
    }

    public async Task<ReviewDto> CreateAsync(
        int restaurantId, int categoryId, int foodId, ReviewRequest request, Actor actor)
    {
        var food = await GetVisibleFoodAsync(restaurantId, categoryId, foodId, actor);
        if (await reviews.ExistsAsync(foodId, actor.Id))
            throw ApiException.Conflict("You have already reviewed this food.");

        var user = await users.GetByIdAsync(actor.Id) ?? throw ApiException.Unauthorized("User no longer exists.");
        var review = new Review
        {
            FoodId = foodId,
            UserId = actor.Id,
            Rating = request.Rating,
            Comment = request.Comment.Trim(),
            User = user,
            Food = food
        };
        await reviews.AddAsync(review);
        return review.ToDto();
    }

    public async Task DeleteAsync(int restaurantId, int categoryId, int foodId, int reviewId, Actor actor)
    {
        var review = await GetReviewInScopeAsync(restaurantId, categoryId, foodId, reviewId);
        if (!actor.IsAdmin && review.UserId != actor.Id) throw ApiException.Forbidden();
        await reviews.DeleteAsync(review);
    }

    private async Task<Food> GetVisibleFoodAsync(int restaurantId, int categoryId, int foodId, Actor? actor)
    {
        var food = await foods.GetByIdAsync(foodId);
        if (food is null ||
            food.CategoryId != categoryId ||
            food.Category.RestaurantId != restaurantId ||
            !Access.CanView(food.Category.Restaurant, actor))
            throw ApiException.NotFound("Food not found.");
        return food;
    }

    private async Task<Review> GetReviewInScopeAsync(int restaurantId, int categoryId, int foodId, int reviewId)
    {
        var review = await reviews.GetByIdAsync(reviewId);
        if (review is null ||
            review.FoodId != foodId ||
            review.Food.CategoryId != categoryId ||
            review.Food.Category.RestaurantId != restaurantId)
            throw ApiException.NotFound("Review not found.");
        return review;
    }
}

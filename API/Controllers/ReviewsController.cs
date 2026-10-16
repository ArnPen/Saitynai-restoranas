using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantApi.DTOs;
using RestaurantApi.Services;

namespace RestaurantApi.Controllers;

[ApiController]
[Route("api/restaurants/{restaurantId:int}/categories/{categoryId:int}/foods/{foodId:int}/reviews")]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest, "application/json")]
[ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized, "application/json")]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden, "application/json")]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/json")]
public class ReviewsController(IReviewService reviews) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(PagedResponseDto<ReviewDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResponseDto<ReviewDto>>> GetByFood(
        int restaurantId, int categoryId, int foodId, [FromQuery] PaginationQuery query)
    {
        var result = await reviews.GetByFoodAsync(
            restaurantId, categoryId, foodId, query.Page, query.PageSize, User.TryGetActor());
        return PagedResponseFactory.Create(result, query.Page, query.PageSize, Request);
    }

    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(ReviewDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict, "application/json")]
    public async Task<ActionResult<ReviewDto>> Create(
        int restaurantId, int categoryId, int foodId, ReviewRequest request)
    {
        var created = await reviews.CreateAsync(restaurantId, categoryId, foodId, request, User.GetActor());
        return CreatedAtAction(nameof(GetByFood), new { restaurantId, categoryId, foodId }, created);
    }

    [HttpDelete("{reviewId:int}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(int restaurantId, int categoryId, int foodId, int reviewId)
    {
        await reviews.DeleteAsync(restaurantId, categoryId, foodId, reviewId, User.GetActor());
        return NoContent();
    }
}

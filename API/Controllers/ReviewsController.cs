using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantApi.DTOs;
using RestaurantApi.Services;

namespace RestaurantApi.Controllers;

[ApiController]
[Route("api")]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest, "application/json")]
[ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized, "application/json")]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden, "application/json")]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/json")]
public class ReviewsController(IReviewService reviews) : ControllerBase
{
    [HttpGet("foods/{foodId:int}/reviews")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(PagedResponseDto<ReviewDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResponseDto<ReviewDto>>> GetByFood(int foodId, [FromQuery] PaginationQuery query)
    {
        var result = await reviews.GetByFoodAsync(foodId, query.Page, query.PageSize, User.TryGetActor());
        return PagedResponseFactory.Create(result, query.Page, query.PageSize, Request);
    }

    [HttpPost("foods/{foodId:int}/reviews")]
    [Authorize]
    [ProducesResponseType(typeof(ReviewDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict, "application/json")]
    public async Task<ActionResult<ReviewDto>> Create(int foodId, ReviewRequest request)
    {
        var created = await reviews.CreateAsync(foodId, request, User.GetActor());
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpGet("reviews/{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ReviewDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<ReviewDto>> Get(int id) => await reviews.GetAsync(id, User.TryGetActor());

    [HttpPut("reviews/{id:int}")]
    [Authorize]
    [ProducesResponseType(typeof(ReviewDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<ReviewDto>> Update(int id, ReviewRequest request) =>
        await reviews.UpdateAsync(id, request, User.GetActor());

    [HttpDelete("reviews/{id:int}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(int id)
    {
        await reviews.DeleteAsync(id, User.GetActor());
        return NoContent();
    }
}

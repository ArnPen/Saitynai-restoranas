using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantApi.DTOs;
using RestaurantApi.Services;

namespace RestaurantApi.Controllers;

[ApiController]
[Route("api")]
public class ReviewsController(IReviewService reviews) : ControllerBase
{
    [HttpGet("foods/{foodId:int}/reviews")]
    [AllowAnonymous]
    public async Task<ActionResult<List<ReviewDto>>> GetByFood(int foodId) =>
        await reviews.GetByFoodAsync(foodId, User.TryGetActor());

    [HttpPost("foods/{foodId:int}/reviews")]
    [Authorize]
    public async Task<ActionResult<ReviewDto>> Create(int foodId, ReviewRequest request)
    {
        var created = await reviews.CreateAsync(foodId, request, User.GetActor());
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpGet("reviews/{id:int}")]
    [AllowAnonymous]
    public async Task<ActionResult<ReviewDto>> Get(int id) => await reviews.GetAsync(id, User.TryGetActor());

    [HttpPut("reviews/{id:int}")]
    [Authorize]
    public async Task<ActionResult<ReviewDto>> Update(int id, ReviewRequest request) =>
        await reviews.UpdateAsync(id, request, User.GetActor());

    [HttpDelete("reviews/{id:int}")]
    [Authorize]
    public async Task<IActionResult> Delete(int id)
    {
        await reviews.DeleteAsync(id, User.GetActor());
        return NoContent();
    }
}

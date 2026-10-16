using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantApi.DTOs;
using RestaurantApi.Services;

namespace RestaurantApi.Controllers;

[ApiController]
[Route("api/restaurants/{restaurantId:int}/categories/{categoryId:int}/foods")]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest, "application/json")]
[ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized, "application/json")]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden, "application/json")]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/json")]
public class FoodsController(IFoodService foods) : ControllerBase
{
    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(FoodDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<FoodDto>> Create(int restaurantId, int categoryId, FoodRequest request)
    {
        var created = await foods.CreateAsync(restaurantId, categoryId, request, User.GetActor());
        return CreatedAtAction(nameof(Get), new { restaurantId, categoryId, foodId = created.Id }, created);
    }

    [HttpGet("{foodId:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(FoodDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<FoodDto>> Get(int restaurantId, int categoryId, int foodId) =>
        await foods.GetAsync(restaurantId, categoryId, foodId, User.TryGetActor());

    [HttpPut("{foodId:int}")]
    [Authorize]
    [ProducesResponseType(typeof(FoodDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<FoodDto>> Update(int restaurantId, int categoryId, int foodId, FoodRequest request) =>
        await foods.UpdateAsync(restaurantId, categoryId, foodId, request, User.GetActor());

    [HttpDelete("{foodId:int}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(int restaurantId, int categoryId, int foodId)
    {
        await foods.DeleteAsync(restaurantId, categoryId, foodId, User.GetActor());
        return NoContent();
    }

    [HttpPost("{foodId:int}/image")]
    [Authorize]
    [ProducesResponseType(typeof(FoodDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<FoodDto>> UploadImage(int restaurantId, int categoryId, int foodId, IFormFile file) =>
        await foods.SetImageAsync(restaurantId, categoryId, foodId, file, User.GetActor());
}

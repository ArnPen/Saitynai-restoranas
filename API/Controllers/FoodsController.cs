using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantApi.DTOs;
using RestaurantApi.Services;

namespace RestaurantApi.Controllers;

[ApiController]
[Route("api")]
public class FoodsController(IFoodService foods) : ControllerBase
{
    [HttpGet("categories/{categoryId:int}/foods")]
    [AllowAnonymous]
    public async Task<ActionResult<List<FoodDto>>> GetByCategory(int categoryId) =>
        await foods.GetByCategoryAsync(categoryId, User.TryGetActor());

    [HttpPost("categories/{categoryId:int}/foods")]
    [Authorize]
    public async Task<ActionResult<FoodDto>> Create(int categoryId, FoodRequest request)
    {
        var created = await foods.CreateAsync(categoryId, request, User.GetActor());
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpGet("foods/{id:int}")]
    [AllowAnonymous]
    public async Task<ActionResult<FoodDto>> Get(int id) => await foods.GetAsync(id, User.TryGetActor());

    [HttpPut("foods/{id:int}")]
    [Authorize]
    public async Task<ActionResult<FoodDto>> Update(int id, FoodRequest request) =>
        await foods.UpdateAsync(id, request, User.GetActor());

    [HttpDelete("foods/{id:int}")]
    [Authorize]
    public async Task<IActionResult> Delete(int id)
    {
        await foods.DeleteAsync(id, User.GetActor());
        return NoContent();
    }

    [HttpPost("foods/{id:int}/image")]
    [Authorize]
    public async Task<ActionResult<FoodDto>> UploadImage(int id, IFormFile file) =>
        await foods.SetImageAsync(id, file, User.GetActor());
}

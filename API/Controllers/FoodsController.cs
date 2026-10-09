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
public class FoodsController(IFoodService foods) : ControllerBase
{
    [HttpGet("categories/{categoryId:int}/foods")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(PagedResponseDto<FoodDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResponseDto<FoodDto>>> GetByCategory(int categoryId, [FromQuery] PaginationQuery query)
    {
        var result = await foods.GetByCategoryAsync(categoryId, query.Page, query.PageSize, User.TryGetActor());
        return PagedResponseFactory.Create(result, query.Page, query.PageSize, Request);
    }

    [HttpPost("categories/{categoryId:int}/foods")]
    [Authorize]
    [ProducesResponseType(typeof(FoodDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<FoodDto>> Create(int categoryId, FoodRequest request)
    {
        var created = await foods.CreateAsync(categoryId, request, User.GetActor());
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpGet("foods/{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(FoodDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<FoodDto>> Get(int id) => await foods.GetAsync(id, User.TryGetActor());

    [HttpPut("foods/{id:int}")]
    [Authorize]
    [ProducesResponseType(typeof(FoodDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<FoodDto>> Update(int id, FoodRequest request) =>
        await foods.UpdateAsync(id, request, User.GetActor());

    [HttpDelete("foods/{id:int}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(int id)
    {
        await foods.DeleteAsync(id, User.GetActor());
        return NoContent();
    }

    [HttpPost("foods/{id:int}/image")]
    [Authorize]
    [ProducesResponseType(typeof(FoodDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<FoodDto>> UploadImage(int id, IFormFile file) =>
        await foods.SetImageAsync(id, file, User.GetActor());
}

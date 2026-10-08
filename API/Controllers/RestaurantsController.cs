using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantApi.DTOs;
using RestaurantApi.Models;
using RestaurantApi.Services;

namespace RestaurantApi.Controllers;

[ApiController]
[Route("api/restaurants")]
public class RestaurantsController(IRestaurantService restaurants) : ControllerBase
{
    /// <param name="status">Omit for approved restaurants; "pending" (admin only) for restaurants awaiting approval.</param>
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<List<RestaurantDto>>> GetAll([FromQuery] string? status) =>
        await restaurants.GetAllAsync(string.Equals(status, "pending", StringComparison.OrdinalIgnoreCase), User.TryGetActor());

    [HttpGet("mine")]
    [Authorize]
    public async Task<ActionResult<List<RestaurantDto>>> GetMine() => await restaurants.GetMineAsync(User.GetActor());

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<ActionResult<RestaurantDto>> Get(int id) => await restaurants.GetAsync(id, User.TryGetActor());

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<RestaurantDto>> Create(RestaurantRequest request)
    {
        var created = await restaurants.CreateAsync(request, User.GetActor());
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    [Authorize]
    public async Task<ActionResult<RestaurantDto>> Update(int id, RestaurantRequest request) =>
        await restaurants.UpdateAsync(id, request, User.GetActor());

    [HttpDelete("{id:int}")]
    [Authorize]
    public async Task<IActionResult> Delete(int id)
    {
        await restaurants.DeleteAsync(id, User.GetActor());
        return NoContent();
    }

    [HttpPost("{id:int}/approve")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<RestaurantDto>> Approve(int id) => await restaurants.ApproveAsync(id);

    [HttpPost("{id:int}/image")]
    [Authorize]
    public async Task<ActionResult<RestaurantDto>> UploadImage(int id, IFormFile file) =>
        await restaurants.SetImageAsync(id, file, User.GetActor());
}

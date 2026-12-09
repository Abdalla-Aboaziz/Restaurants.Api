using MediatR;
using Microsoft.AspNetCore.Mvc;
using Restaurants.Application.Restaurants.Commands;
using Restaurants.Application.Restaurants.Queries.GetAllRestaurants;
using Restaurants.Application.Restaurants.Queries.GetRestaurantById;


namespace Restaurants.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RestaurantController : ControllerBase
{

    private readonly IMediator _mediator;

    public RestaurantController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllRestaurants()
    {
        var restaurants = await _mediator.Send(new GetAllRestaurantsQuery());
        return Ok(restaurants);
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetRestaurantById(Guid id)
    {
        var restaurant = await _mediator.Send(new GetRestaurantByIdQuery { Id = id });
        if (restaurant == null)
        {
            return NotFound();
        }
        return Ok(restaurant);
    }

    [HttpPost]
    public async Task<IActionResult> CreateRestaurant([FromBody] CreateRestaurantCommand dto)
    {
        var id = await _mediator.Send(dto);
        return CreatedAtAction(nameof(GetRestaurantById), new { id }, null);
    }
}

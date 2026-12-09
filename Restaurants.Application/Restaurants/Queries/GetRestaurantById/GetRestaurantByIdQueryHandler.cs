using MediatR;
using Restaurants.Application.Dishes;
using Restaurants.Application.Restaurants.Dtos;
using Restaurants.Domain.Repositories;

namespace Restaurants.Application.Restaurants.Queries.GetRestaurantById;

public class GetRestaurantByIdQueryHandler : IRequestHandler<GetRestaurantByIdQuery, RestaurantDto?>
{
    private readonly IRestaurantRepository _restaurantRepository;

    public GetRestaurantByIdQueryHandler(IRestaurantRepository restaurantRepository)
    {
        _restaurantRepository = restaurantRepository;
    }
    public async Task<RestaurantDto?> Handle(GetRestaurantByIdQuery request, CancellationToken cancellationToken)
    {
        var restaurant = await _restaurantRepository.GetByIdAsync(request.Id, cancellationToken);
        if (restaurant == null)
            return null;
        return new RestaurantDto(
            restaurant.Id, restaurant.Name, restaurant.Description, restaurant.Category, restaurant.HasDelivery,
            restaurant.Address?.City, restaurant.Address?.Street, restaurant.Address?.PostalCode,
            restaurant.Dishes.Select(d => new DishDto(d.Id, d.Name, d.Description, d.Price, d.KiloCalories)).ToList()
        );
    }
}

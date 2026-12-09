using MediatR;
using Restaurants.Application.Dishes;
using Restaurants.Application.Restaurants.Dtos;
using Restaurants.Domain.Repositories;

namespace Restaurants.Application.Restaurants.Queries.GetAllRestaurants;

public class GetAllRestaurantsQueryHandler(IRestaurantRepository restaurantRepository)
    : IRequestHandler<GetAllRestaurantsQuery, IEnumerable<RestaurantDto>>
{
    public async Task<IEnumerable<RestaurantDto>> Handle(GetAllRestaurantsQuery request, CancellationToken cancellationToken)
    {
        var restaurants = await restaurantRepository.GetAllAsync(cancellationToken);

        return restaurants.Select(r => new RestaurantDto(
            r.Id,
            r.Name,
            r.Description,
            r.Category,
            r.HasDelivery,
            r.Address?.City,
            r.Address?.Street,
            r.Address?.PostalCode,
            r.Dishes?.Select(d => new DishDto(
                d.Id,
                d.Name,
                d.Description,
                d.Price,
                d.KiloCalories
            )).ToList() ?? []
        ));
    }
}
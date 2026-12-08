using Restaurants.Application.Dishes;
using Restaurants.Application.Restaurants.Dtos;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Repositories;
using Restaurants.Domain.Types;

namespace Restaurants.Application.Services;

public class RestaurantService : IRestaurantService
{
    private readonly IRestaurantRepository _restaurantRepository;

    public RestaurantService(IRestaurantRepository restaurantRepository)
    {
        _restaurantRepository = restaurantRepository;
    }

    public async Task<Guid> CreateRestaurantAsync(CreateRestaurantDto dto)
    {
        var restaurant = Restaurant.Create(new Guid(), dto.Name, dto.Description, dto.Category, dto.HasDelivery, dto.ContactEmail, Address.Create(dto.City, dto.Street, dto.PostalCode));

        return await _restaurantRepository.Create(restaurant);


    }

    public async Task<IEnumerable<RestaurantDto>> GetAllRestaurantsAsync()
    {
        var restaurants = await _restaurantRepository.GetAllAsync();
        return restaurants.Select(r => new RestaurantDto(
            r.Id, r.Name, r.Description, r.Category, r.HasDelivery,
            r.Address?.City, r.Address?.Street, r.Address?.PostalCode,
            r.Dishes.Select(d => new DishDto(d.Id, d.Name, d.Description, d.Price, d.KiloCalories)).ToList()
        ));
    }

    public async Task<RestaurantDto?> GetRestaurantByIdAsync(Guid id)
    {
        var restaurant = await _restaurantRepository.GetByIdAsync(id);
        if (restaurant == null)
            return null;
        return new RestaurantDto(
            restaurant.Id, restaurant.Name, restaurant.Description, restaurant.Category, restaurant.HasDelivery,
            restaurant.Address?.City, restaurant.Address?.Street, restaurant.Address?.PostalCode,
            restaurant.Dishes.Select(d => new DishDto(d.Id, d.Name, d.Description, d.Price, d.KiloCalories)).ToList()
        );
    }

}

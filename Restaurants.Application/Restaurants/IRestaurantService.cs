using Restaurants.Application.Restaurants.Dtos;

namespace Restaurants.Application.Services;

public interface IRestaurantService
{
    Task<IEnumerable<RestaurantDto>> GetAllRestaurantsAsync();
    Task<RestaurantDto?> GetRestaurantByIdAsync(Guid id);
    Task<Guid> CreateRestaurantAsync(CreateRestaurantDto dto);
}

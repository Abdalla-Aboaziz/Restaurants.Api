using Restaurants.Application.Dishes;

namespace Restaurants.Application.Restaurants.Dtos;

public record RestaurantDto(
    Guid Id, string Name, string Description,
    string Category, bool HasDelivery,
   string? City, string? Street, string? PostalCode,
   List<DishDto> Dishes);


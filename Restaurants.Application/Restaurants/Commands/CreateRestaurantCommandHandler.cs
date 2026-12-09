using MediatR;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Repositories;
using Restaurants.Domain.Types;

namespace Restaurants.Application.Restaurants.Commands;

public class CreateRestaurantCommandHandler : IRequestHandler<CreateRestaurantCommand, Guid>
{
    private readonly IRestaurantRepository _restaurantRepository;

    public CreateRestaurantCommandHandler(IRestaurantRepository restaurantRepository)
    {
        _restaurantRepository = restaurantRepository;
    }
    public async Task<Guid> Handle(CreateRestaurantCommand dto, CancellationToken cancellationToken)
    {
        var restaurant = Restaurant.Create(new Guid(), dto.Name, dto.Description, dto.Category, dto.HasDelivery, dto.ContactEmail, Address.Create(dto.City, dto.Street, dto.PostalCode));

        return await _restaurantRepository.Create(restaurant);
    }
}

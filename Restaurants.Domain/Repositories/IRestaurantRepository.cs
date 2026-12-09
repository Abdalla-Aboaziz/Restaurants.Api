using Restaurants.Domain.Entities;

namespace Restaurants.Domain.Repositories;

public interface IRestaurantRepository
{
    Task<IEnumerable<Restaurant>> GetAllAsync(CancellationToken cancellation);
    Task<Restaurant?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Guid> Create(Restaurant entity);
}

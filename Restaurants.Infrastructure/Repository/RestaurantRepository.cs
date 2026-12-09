using Microsoft.EntityFrameworkCore;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Repositories;
using Restaurants.Infrastructure.Persistence;

namespace Restaurants.Infrastructure.Repository;

public class RestaurantRepository : IRestaurantRepository
{
    private readonly AppDbContext _context;

    public RestaurantRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> Create(Restaurant entity)
    {
        _context.Restaurants.Add(entity);
        await _context.SaveChangesAsync();
        return entity.Id;
    }

    public async Task<IEnumerable<Restaurant>> GetAllAsync(CancellationToken ct) => await _context.Restaurants.Include(r => r.Dishes).ToListAsync(ct);

    public async Task<Restaurant?> GetByIdAsync(Guid id, CancellationToken cancellationToken) => await _context.Restaurants.Include(r => r.Dishes).FirstOrDefaultAsync(r => r.Id == id, cancellationToken);



}

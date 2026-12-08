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

    public async Task<IEnumerable<Restaurant>> GetAllAsync() => await _context.Restaurants.Include(r => r.Dishes).ToListAsync();

    public async Task<Restaurant?> GetByIdAsync(Guid id) => await _context.Restaurants.Include(r => r.Dishes).FirstOrDefaultAsync(r => r.Id == id);



}

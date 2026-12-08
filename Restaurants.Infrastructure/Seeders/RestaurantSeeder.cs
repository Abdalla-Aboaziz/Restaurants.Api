using Restaurants.Domain.Entities;
using Restaurants.Domain.Types;
using Restaurants.Infrastructure.Persistence;

namespace Restaurants.Infrastructure.Seeders;

internal class RestaurantSeeder(AppDbContext dbContext) : IRestaurantSeeder
{
    public async Task Seed()
    {
        if (await dbContext.Database.CanConnectAsync())
        {
            if (!dbContext.Restaurants.Any())
            {
                var restaurants = GetRestaurants();
                dbContext.Restaurants.AddRange(restaurants);
                await dbContext.SaveChangesAsync();

            }
        }
    }

    private IEnumerable<Restaurant> GetRestaurants()
    {
        var kfc = Restaurant.Create(
            id: Guid.NewGuid(),
            name: "KFC",
            description: "KFC (short for Kentucky Fried Chicken) is an American fast food restaurant chain.",
            category: "Fast Food",
            hasDelivery: true,
            contactEmail: "contact@kfc.com",
            address: Address.Create("London", "Cork St 5", "WC2N 5DU")
        );

        kfc.AddDish("Nashville Hot Chicken", "Nashville Hot Chicken (10 pcs.)", 10.30m, 500);
        kfc.AddDish("Chicken Nuggets", "Chicken Nuggets (5 pcs.)", 5.30m, 300);

        var mcdonald = Restaurant.Create(
            id: Guid.NewGuid(),
            name: "McDonald",
            description: "McDonald's Corporation is an American fast food company.",
            category: "Fast Food",
            hasDelivery: true,
            contactEmail: "contact@mcdonald.com",
            address: Address.Create("London", "Boots 193", "W1F 8SR")
        );

        mcdonald.AddDish("Big Mac", "Two 100% beef patties with special sauce.", 8.50m, 600);

        return [kfc, mcdonald];
    }
}

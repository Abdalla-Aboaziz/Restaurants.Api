
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Types;

namespace Restaurants.Domain.Entities;

public sealed class Dish : Entity<Guid>
{
    #region Constructors and Properties

    // Parameterless constructor required by EF Core
    private Dish() : base(default!)
    {
    }

    private Dish(
        Guid id,
        Guid restaurantId,
        string name,
        string description,
        decimal price,
        int? kiloCalories
       ) : base(id)
    {
        RestaurantId = restaurantId;
        Name = name;
        Description = description;
        Price = price;
        IsAvailable = true;
        KiloCalories = kiloCalories;
    }

    public Guid RestaurantId { get; private set; }
    public string Name { get; private set; } = default!;
    public string Description { get; private set; } = default!;
    public decimal Price { get; private set; } = default!;
    public int? KiloCalories { get; private set; }
    public bool IsAvailable { get; private set; }

    #endregion

    #region Factories

    internal static Dish Create(
        Guid id,
        Guid restaurantId,
        string name,
        string description,
        decimal price,
        int? kiloCalories
       )
    {
        ValidateDetails(name, description, kiloCalories);

        if (restaurantId == Guid.Empty)
            throw new DomainException("Dish must belong to a valid restaurant.");

        return new Dish(
            id == Guid.Empty ? Guid.NewGuid() : id,
            restaurantId,
            name.Trim(),
            description.Trim(),
            price,
            kiloCalories
           );
    }

    #endregion

    #region Domain Behaviors

    public void UpdateDetails(string name, string description, int? kiloCalories)
    {
        ValidateDetails(name, description, kiloCalories);

        Name = name.Trim();
        Description = description.Trim();
        KiloCalories = kiloCalories;

    }

    public void ChangePrice(decimal newPrice)
    {
        if (newPrice <= 0)
            throw new DomainException("Price must be a positive value.");

        if (Price == newPrice)
            return;

        var oldPrice = Price;
        Price = newPrice;


    }

    public void ApplyDiscount(decimal discountPercentage)
    {
        if (discountPercentage < 0 || discountPercentage > 100)
            throw new DomainException("Discount percentage must be between 0 and 100.");

        var discountedPrice = Price - (Price * discountPercentage / 100);
        ChangePrice(discountedPrice);
    }

    public void MarkAsUnavailable()
    {
        if (!IsAvailable)
            return;

        IsAvailable = false;
    }

    public void MarkAsAvailable()
    {
        if (IsAvailable)
            return;

        IsAvailable = true;
    }

    #endregion

    #region Private Validation Helpers

    private static void ValidateDetails(string name, string description, int? kiloCalories)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Dish name is required.");

        if (name.Trim().Length is < 2 or > 100)
            throw new DomainException("Dish name must be between 2 and 100 characters.");

        if (string.IsNullOrWhiteSpace(description))
            throw new DomainException("Dish description is required.");

        if (description.Trim().Length > 500)
            throw new DomainException("Dish description cannot exceed 500 characters.");
        if (kiloCalories.HasValue && (kiloCalories < 0 || kiloCalories > 1000))
            throw new DomainException("Kilo calories must be a non-negative value not exceeding 1000.");
    }

    #endregion
}
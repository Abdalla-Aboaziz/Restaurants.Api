
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Types;

namespace Restaurants.Domain.Entities;

public sealed class Restaurant : Entity<Guid>
{
    #region Constructors and Properties

    private readonly List<Dish> _dishes = [];

    // Parameterless constructor required by EF Core
    private Restaurant() : base(default!)
    {
    }

    private Restaurant(
        Guid id,
        string name,
        string description,
        string category,
        bool hasDelivery,
        string? contactEmail,
        Address? address) : base(id)
    {
        Name = name;
        Description = description;
        Category = category;
        HasDelivery = hasDelivery;
        ContactEmail = contactEmail;
        Address = address;
        IsActive = true;
    }

    public string Name { get; private set; } = default!;
    public string Description { get; private set; } = default!;
    public string Category { get; private set; } = default!;
    public bool HasDelivery { get; private set; }
    public bool IsActive { get; private set; }
    public string? ContactEmail { get; private set; }

    public Address? Address { get; private set; }

    // Expression-bodied property ensures EF Core always backs this with _dishes
    public IReadOnlyCollection<Dish> Dishes => _dishes.AsReadOnly();

    #endregion

    #region Factories

    public static Restaurant Create(
        Guid id,
        string name,
        string description,
        string category,
        bool hasDelivery,
        string? contactEmail = null,
        Address? address = null)
    {
        ValidateBasicInfo(name, description, category);
        ValidateDeliveryRule(hasDelivery, address);

        var restaurant = new Restaurant(
            id == Guid.Empty ? Guid.NewGuid() : id,
            name.Trim(),
            description.Trim(),
            category.Trim(),
            hasDelivery,
            contactEmail,
            address);



        return restaurant;
    }

    #endregion

    #region Restaurant Domain Behaviors

    public void UpdateBasicInfo(string name, string description, string category, int? kiloCalories)
    {
        ValidateBasicInfo(name, description, category);

        Name = name.Trim();
        Description = description.Trim();
        Category = category.Trim();
    }

    public void UpdateContactInfo(string? contactEmail, Address? address, int? kiloCalories)
    {

        // Business rule: Cannot delete address if the restaurant has delivery enabled
        ValidateDeliveryRule(HasDelivery, address);

        ContactEmail = contactEmail;
        Address = address;
    }

    public void EnableDelivery()
    {
        if (HasDelivery)
            return;

        ValidateDeliveryRule(hasDelivery: true, Address);
        HasDelivery = true;
    }

    public void DisableDelivery()
    {
        if (!HasDelivery)
            return;

        HasDelivery = false;
    }

    public void Activate()
    {
        if (IsActive)
            return;

        if (!_dishes.Any(d => d.IsAvailable))
            throw new DomainException("Cannot activate a restaurant that has no available dishes.");

        IsActive = true;
    }

    public void Deactivate()
    {
        if (!IsActive)
            return;

        IsActive = false;
    }

    #endregion

    #region Menu (Dishes) Management Behaviors

    public Dish AddDish(string name, string description, decimal price, int? kiloCalories)
    {
        EnsureMenuHasNoDuplicateName(name);

        var dish = Dish.Create(Guid.NewGuid(), Id, name, description, price, kiloCalories);
        _dishes.Add(dish);

        return dish;
    }

    public void UpdateDishDetails(Guid dishId, string name, string description, int? kiloCalories)
    {
        var dish = GetDishOrThrow(dishId);

        EnsureMenuHasNoDuplicateName(name, excludeDishId: dishId);
        dish.UpdateDetails(name, description, kiloCalories);
    }

    public void ChangeDishPrice(Guid dishId, decimal newPrice)
    {
        var dish = GetDishOrThrow(dishId);
        dish.ChangePrice(newPrice);
    }

    public void ApplyDiscountToDish(Guid dishId, decimal discountPercentage)
    {
        var dish = GetDishOrThrow(dishId);
        dish.ApplyDiscount(discountPercentage);
    }

    public void ApplyGlobalMenuDiscount(decimal discountPercentage)
    {
        if (_dishes.Count == 0)
            throw new DomainException("Cannot apply discount to an empty menu.");

        foreach (var dish in _dishes.Where(d => d.IsAvailable))
        {
            dish.ApplyDiscount(discountPercentage);
        }
    }

    public void RemoveDish(Guid dishId)
    {
        var dish = GetDishOrThrow(dishId);
        _dishes.Remove(dish);
    }

    #endregion

    #region Private Validation & Lookup Helpers

    private Dish GetDishOrThrow(Guid dishId)
    {
        return _dishes.FirstOrDefault(d => d.Id == dishId)
            ?? throw new DomainException($"Dish with ID '{dishId}' was not found in this restaurant.");
    }

    private void EnsureMenuHasNoDuplicateName(string name, Guid? excludeDishId = null)
    {
        var normalizedName = name.Trim();
        var exists = _dishes.Any(d =>
            (!excludeDishId.HasValue || d.Id != excludeDishId.Value) &&
            d.Name.Equals(normalizedName, StringComparison.OrdinalIgnoreCase));

        if (exists)
            throw new DomainException($"Dish '{normalizedName}' already exists in this restaurant's menu.");
    }

    private static void ValidateBasicInfo(string name, string description, string category)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Trim().Length is < 3 or > 100)
            throw new DomainException("Restaurant name must be between 3 and 100 characters.");

        if (string.IsNullOrWhiteSpace(description) || description.Trim().Length > 1000)
            throw new DomainException("Restaurant description is required and cannot exceed 1000 characters.");

        if (string.IsNullOrWhiteSpace(category) || category.Trim().Length is < 2 or > 50)
            throw new DomainException("Restaurant category must be between 2 and 50 characters.");
    }

    private static void ValidateDeliveryRule(bool hasDelivery, Address? address)
    {
        if (hasDelivery && address is null)
            throw new DomainException("A restaurant offering delivery must have a valid address.");
    }

    #endregion
}
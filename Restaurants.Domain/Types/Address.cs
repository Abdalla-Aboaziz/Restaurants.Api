namespace Restaurants.Domain.Types;

public sealed class Address : ValueObject
{
    public string? City { get; private set; }
    public string? Street { get; private set; }
    public string? PostalCode { get; private set; }

    // Parameterless constructor required by EF Core
    private Address()
    {
    }

    private Address(string? city, string? street, string? postalCode)
    {
        City = city;
        Street = street;
        PostalCode = postalCode;
    }

    public static Address Create(string? city, string? street, string? postalCode)
    {
        return new Address(city, street, postalCode);
    }

    protected override IEnumerable<object?> GetAtomicValues()
    {
        yield return City;
        yield return Street;
        yield return PostalCode;
    }
}
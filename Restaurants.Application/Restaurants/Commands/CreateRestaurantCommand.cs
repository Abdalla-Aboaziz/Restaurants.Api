using MediatR;

namespace Restaurants.Application.Restaurants.Commands;

public record CreateRestaurantCommand(

    string Name, string Description, string Category,
    bool HasDelivery, string? ContactEmail,
     string? ContactNumber, string? City, string? Street,
     string? PostalCode
    ) : IRequest<Guid>;



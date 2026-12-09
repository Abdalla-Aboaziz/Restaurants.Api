using FluentValidation;

namespace Restaurants.Application.Restaurants.Commands;

public class CreateRestaurantCommandValidator : AbstractValidator<CreateRestaurantCommand>
{
    public CreateRestaurantCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required").Length(3, 100);
        RuleFor(x => x.Description).MaximumLength(255);
        RuleFor(x => x.Category).NotEmpty().WithMessage("Category is required").Length(3, 100);
        RuleFor(x => x.ContactEmail).EmailAddress().When(x => !string.IsNullOrEmpty(x.ContactEmail)).WithMessage("Invalid email address");
        RuleFor(x => x.ContactNumber).MaximumLength(20);
        RuleFor(x => x.City).MaximumLength(100);
        RuleFor(x => x.Street).MaximumLength(255);
        RuleFor(x => x.ContactNumber).Matches(@"^\+?[0-9\s\-]+$").When(x => !string.IsNullOrEmpty(x.ContactNumber)).WithMessage("Please provide a valid contact number");
        RuleFor(x => x.PostalCode).Matches(@"^\d{2}(-\d{3})?$").When(x => !string.IsNullOrEmpty(x.PostalCode)).WithMessage("Please provide a valid postal code (XX-XXX)");

    }
}

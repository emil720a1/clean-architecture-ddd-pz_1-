using FluentValidation;
using Shop.Application.Abstractions;

namespace Shop.Application.Orders;

public sealed class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator(IProductCatalog catalog)
    {
        RuleFor(command => command.CustomerId)
            .NotEmpty()
            .WithMessage("CustomerId is required.");

        RuleFor(command => command.Items)
            .NotNull()
            .WithMessage("At least one order item is required.")
            .NotEmpty()
            .WithMessage("At least one order item is required.");

        When(command => command.Items is not null, () =>
        {
            RuleForEach(command => command.Items)
                .ChildRules(item =>
                {
                    item.RuleFor(value => value.ProductId)
                        .NotEmpty()
                        .WithMessage("ProductId is required.");

                    item.RuleFor(value => value.Quantity)
                        .GreaterThan(0)
                        .WithMessage("Quantity must be greater than zero.");
                });

            RuleForEach(command => command.Items)
                .MustAsync(async (item, cancellationToken) =>
                {
                    if (item.ProductId == Guid.Empty)
                    {
                        return true;
                    }

                    var product = await catalog.FindAsync(item.ProductId, cancellationToken);
                    return product is { IsAvailable: true };
                })
                .WithMessage("The product does not exist or is unavailable.");

            RuleFor(command => command.Items)
                .Must(items => items.Select(item => item.ProductId).Distinct().Count() == items.Count)
                .WithMessage("The same product cannot appear more than once in an order.");
        });
    }
}

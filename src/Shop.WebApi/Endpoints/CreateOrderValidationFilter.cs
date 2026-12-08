using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using Shop.Application.Orders;

namespace Shop.WebApi.Endpoints;

public sealed class CreateOrderValidationFilter(
    IValidator<CreateOrderCommand> validator) : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context,
        EndpointFilterDelegate next)
    {
        var command = context.Arguments.OfType<CreateOrderCommand>().FirstOrDefault();
        if (command is null)
        {
            return Results.Problem(
                title: "Invalid request",
                detail: "The request body could not be read as a create order command.",
                statusCode: StatusCodes.Status400BadRequest);
        }

        ValidationResult validation = await validator.ValidateAsync(
            command,
            context.HttpContext.RequestAborted);

        if (!validation.IsValid)
        {
            var errors = validation.Errors
                .GroupBy(error => error.PropertyName)
                .ToDictionary(
                    group => group.Key,
                    group => group.Select(error => error.ErrorMessage).ToArray());

            return Results.ValidationProblem(errors);
        }

        return await next(context);
    }
}

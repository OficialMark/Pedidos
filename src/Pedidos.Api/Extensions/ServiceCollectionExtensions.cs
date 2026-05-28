using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Mvc;

namespace Pedidos.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApi(this IServiceCollection services)
    {
        services.AddControllers();
        services.AddFluentValidationAutoValidation();

        services.Configure<ApiBehaviorOptions>(options =>
        {
            options.InvalidModelStateResponseFactory = context =>
            {
                var errors = context.ModelState
                    .Where(modelState => modelState.Value?.Errors.Count > 0)
                    .ToDictionary(
                        modelState => modelState.Key,
                        modelState => modelState.Value!.Errors.Select(error => error.ErrorMessage).ToArray());

                return new BadRequestObjectResult(new
                {
                    message = "Erro de validação.",
                    errors
                });
            };
        });

        return services;
    }
}

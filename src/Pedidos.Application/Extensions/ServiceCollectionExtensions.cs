using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace Pedidos.Application.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(ServiceCollectionExtensions).Assembly));
        services.AddValidatorsFromAssembly(typeof(ServiceCollectionExtensions).Assembly);
        services.AddAutoMapper(_ => { }, typeof(ServiceCollectionExtensions).Assembly);

        return services;
    }
}

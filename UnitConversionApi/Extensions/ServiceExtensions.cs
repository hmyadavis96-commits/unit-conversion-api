using UnitConversionApi.Services;
using UnitConversionApi.Services.Interfaces;

namespace UnitConversionApi.Extensions;

public static class ServiceExtensions
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services)
    {
        services.AddScoped<IConversionService,
            ConversionService>();

        return services;
    }
}
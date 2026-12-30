using HumidityMonitoring.Application.Interfaces;
using HumidityMonitoring.Application.Mapping;
using HumidityMonitoring.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace HumidityMonitoring.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddScoped<IHumidityCalculationService, HumidityCalculationService>();

        services.AddAutoMapper(
            cfg => { },
            typeof(HumidityMappingProfile));

        return services;
    }
}



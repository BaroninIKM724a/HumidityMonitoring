using HumidityMonitoring.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using HumidityMonitoring.Application.Interfaces;
using HumidityMonitoring.Infrastructure.Services;

namespace HumidityMonitoring.Infrastructure.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<HumidityDbContext>(options =>
            options.UseSqlite(connectionString));

        services.AddScoped<IHumidityMeasurementService, HumidityMeasurementService>();
        services.AddScoped<IHumidityDeviceService, HumidityDeviceService>();

        return services;
    }
}



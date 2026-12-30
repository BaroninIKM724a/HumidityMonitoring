using HumidityMonitoring.Application;
using HumidityMonitoring.Application.Interfaces;
using HumidityMonitoring.Infrastructure.Data;
using HumidityMonitoring.Infrastructure.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace HumidityMonitoring.Tests.DependencyInjection;

public class InfrastructureDependencyInjectionTests
{
    [Fact]
    public void AddInfrastructure_RegistersRequiredServices()
    {
        // Arrange
        var services = new ServiceCollection();

        services.AddLogging();
        services.AddApplication();

        services.AddInfrastructure(
            "Data Source=:memory:");

        // Act
        using var serviceProvider = services.BuildServiceProvider();
        using var scope = serviceProvider.CreateScope();

        // Assert
        Assert.NotNull(
            scope.ServiceProvider.GetService<HumidityDbContext>());

        Assert.NotNull(
            scope.ServiceProvider.GetService<IHumidityMeasurementService>());

        Assert.NotNull(
            scope.ServiceProvider.GetService<IHumidityDeviceService>());
    }
}




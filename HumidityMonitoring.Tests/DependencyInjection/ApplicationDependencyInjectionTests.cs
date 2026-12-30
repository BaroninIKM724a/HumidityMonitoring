using HumidityMonitoring.Application;
using HumidityMonitoring.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Xunit;

namespace HumidityMonitoring.Tests.DependencyInjection;

public class ApplicationDependencyInjectionTests
{
    [Fact]
    public void AddApplication_RegistersRequiredServices()
    {
        // Arrange
        var services = new ServiceCollection();

        services.AddLogging();
        services.AddApplication();

        // Act
        using var serviceProvider = services.BuildServiceProvider();

        var calculationService =
            serviceProvider.GetService<IHumidityCalculationService>();

        var mapper =
            serviceProvider.GetService<AutoMapper.IMapper>();

        // Assert
        Assert.NotNull(calculationService);
        Assert.NotNull(mapper);
    }
}




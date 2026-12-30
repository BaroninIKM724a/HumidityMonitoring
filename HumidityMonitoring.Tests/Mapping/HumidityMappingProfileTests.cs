using AutoMapper;
using HumidityMonitoring.Application.Mapping;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace HumidityMonitoring.Tests.Mapping;

public class HumidityMappingProfileTests
{
    [Fact]
    public void MappingConfiguration_ShouldBeValid()
    {
        // Arrange
        var configuration = new MapperConfiguration(
            cfg => cfg.AddProfile<HumidityMappingProfile>(),
            NullLoggerFactory.Instance);

        // Act
        // Assert
        configuration.AssertConfigurationIsValid();
    }
}



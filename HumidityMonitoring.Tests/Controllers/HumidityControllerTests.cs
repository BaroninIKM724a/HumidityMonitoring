using HumidityMonitoring.API.Controllers;
using HumidityMonitoring.Application.DTOs;
using HumidityMonitoring.Application.Interfaces;
using HumidityMonitoring.Domain.Enums;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace HumidityMonitoring.Tests.Controllers;

public class HumidityControllerTests
{
    [Fact]
    public void Calculate_WhenHumidityIs50_ReturnsNormalResult()
    {
        // Arrange
        var mockService = new Mock<IHumidityCalculationService>();

        mockService
            .Setup(service => service.CalculateState(50))
            .Returns(HumidityState.Normal);

        mockService
            .Setup(service => service.GetRecommendation(HumidityState.Normal))
            .Returns("The humidity level is normal. No action is required.");

        var controller = new HumidityController(mockService.Object);

        var request = new CalculateHumidityRequestDto
        {
            HumidityPercentage = 50
        };

        // Act
        var actionResult = controller.Calculate(request);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);

        var response = Assert.IsType<CalculateHumidityResponseDto>(
            okResult.Value);

        Assert.Equal(50, response.HumidityPercentage);
        Assert.Equal(HumidityState.Normal, response.State);
        Assert.Equal(
            "The humidity level is normal. No action is required.",
            response.Recommendation);
    }
}




using HumidityMonitoring.API.Controllers;
using HumidityMonitoring.Application.DTOs;
using HumidityMonitoring.Application.Interfaces;
using HumidityMonitoring.Domain.Enums;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace HumidityMonitoring.Tests.Controllers;

public class HumidityMeasurementsControllerTests
{
    [Fact]
    public async Task Create_WhenSuccessful_ReturnsCreated()
    {
        // Arrange
        var mockService = new Mock<IHumidityMeasurementService>();

        var request = new CreateHumidityMeasurementRequestDto
        {
            HumidityPercentage = 50,
            HumidityDeviceId = 2
        };

        var measurement = new HumidityMeasurementDto
        {
            Id = 1,
            HumidityPercentage = 50,
            State = HumidityState.Normal,
            HumidityDeviceId = 2,
            MeasurementDate = DateTime.UtcNow
        };

        mockService
            .Setup(service => service.CreateAsync(request))
            .ReturnsAsync(measurement);

        var controller = new HumidityMeasurementsController(
            mockService.Object);

        // Act
        var actionResult = await controller.Create(request);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(
            actionResult.Result);

        Assert.Equal(nameof(controller.GetById), createdResult.ActionName);
        Assert.Equal(measurement, createdResult.Value);
    }

    [Fact]
    public async Task Create_WhenArgumentExceptionOccurs_ReturnsBadRequest()
    {
        // Arrange
        var mockService = new Mock<IHumidityMeasurementService>();

        var request = new CreateHumidityMeasurementRequestDto
        {
            HumidityPercentage = 50,
            HumidityDeviceId = 999
        };

        mockService
            .Setup(service => service.CreateAsync(request))
            .ThrowsAsync(new ArgumentException("Humidity device not found."));

        var controller = new HumidityMeasurementsController(
            mockService.Object);

        // Act
        var actionResult = await controller.Create(request);

        // Assert
        var badRequest = Assert.IsType<BadRequestObjectResult>(
            actionResult.Result);

        Assert.Equal(400, badRequest.StatusCode);
    }

    [Fact]
    public async Task GetAll_ReturnsAllMeasurements()
    {
        // Arrange
        var mockService = new Mock<IHumidityMeasurementService>();

        var measurements = new List<HumidityMeasurementDto>
        {
            new()
            {
                Id = 1,
                HumidityPercentage = 20,
                State = HumidityState.Dry,
                HumidityDeviceId = 2
            },
            new()
            {
                Id = 2,
                HumidityPercentage = 50,
                State = HumidityState.Normal,
                HumidityDeviceId = 2
            }
        };

        mockService
            .Setup(service => service.GetAllAsync(null))
            .ReturnsAsync(measurements);

        var controller = new HumidityMeasurementsController(
            mockService.Object);

        // Act
        var actionResult = await controller.GetAll();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(
            actionResult.Result);

        var result = Assert.IsAssignableFrom<
            IEnumerable<HumidityMeasurementDto>>(okResult.Value);

        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async Task GetAll_WithDeviceId_PassesFilterToService()
    {
        // Arrange
        var mockService = new Mock<IHumidityMeasurementService>();

        int deviceId = 2;

        mockService
            .Setup(service => service.GetAllAsync(deviceId))
            .ReturnsAsync(new List<HumidityMeasurementDto>());

        var controller = new HumidityMeasurementsController(
            mockService.Object);

        // Act
        await controller.GetAll(deviceId);

        // Assert
        mockService.Verify(
            service => service.GetAllAsync(deviceId),
            Times.Once);
    }

    [Fact]
    public async Task GetById_WhenMeasurementExists_ReturnsOk()
    {
        // Arrange
        var mockService = new Mock<IHumidityMeasurementService>();

        var measurement = new HumidityMeasurementDto
        {
            Id = 1,
            HumidityPercentage = 50,
            State = HumidityState.Normal,
            HumidityDeviceId = 2
        };

        mockService
            .Setup(service => service.GetByIdAsync(1))
            .ReturnsAsync(measurement);

        var controller = new HumidityMeasurementsController(
            mockService.Object);

        // Act
        var actionResult = await controller.GetById(1);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(
            actionResult.Result);

        Assert.Equal(measurement, okResult.Value);
    }

    [Fact]
    public async Task GetById_WhenMeasurementDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        var mockService = new Mock<IHumidityMeasurementService>();

        mockService
            .Setup(service => service.GetByIdAsync(999))
            .ReturnsAsync((HumidityMeasurementDto?)null);

        var controller = new HumidityMeasurementsController(
            mockService.Object);

        // Act
        var actionResult = await controller.GetById(999);

        // Assert
        Assert.IsType<NotFoundResult>(actionResult.Result);
    }

    [Fact]
    public async Task Delete_WhenMeasurementExists_ReturnsNoContent()
    {
        // Arrange
        var mockService = new Mock<IHumidityMeasurementService>();

        mockService
            .Setup(service => service.DeleteAsync(1))
            .ReturnsAsync(true);

        var controller = new HumidityMeasurementsController(
            mockService.Object);

        // Act
        var actionResult = await controller.Delete(1);

        // Assert
        Assert.IsType<NoContentResult>(actionResult);
    }

    [Fact]
    public async Task Delete_WhenMeasurementDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        var mockService = new Mock<IHumidityMeasurementService>();

        mockService
            .Setup(service => service.DeleteAsync(999))
            .ReturnsAsync(false);

        var controller = new HumidityMeasurementsController(
            mockService.Object);

        // Act
        var actionResult = await controller.Delete(999);

        // Assert
        Assert.IsType<NotFoundResult>(actionResult);
    }
}



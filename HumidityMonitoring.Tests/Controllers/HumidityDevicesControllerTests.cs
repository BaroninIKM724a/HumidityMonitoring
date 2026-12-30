using HumidityMonitoring.API.Controllers;
using HumidityMonitoring.Application.DTOs;
using HumidityMonitoring.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace HumidityMonitoring.Tests.Controllers;

public class HumidityDevicesControllerTests
{
    [Fact]
    public async Task Create_WhenSuccessful_ReturnsCreated()
    {
        // Arrange
        var mockService = new Mock<IHumidityDeviceService>();

        var request = new CreateHumidityDeviceRequestDto
        {
            Name = "Test Sensor",
            Location = "Test Room"
        };

        var device = new HumidityDeviceDto
        {
            Id = 1,
            Name = "Test Sensor",
            Location = "Test Room",
            CreatedDate = DateTime.UtcNow
        };

        mockService
            .Setup(service => service.CreateAsync(request))
            .ReturnsAsync(device);

        var controller = new HumidityDevicesController(
            mockService.Object);

        // Act
        var actionResult = await controller.Create(request);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(
            actionResult.Result);

        Assert.Equal(nameof(controller.GetById), createdResult.ActionName);
        Assert.Equal(device, createdResult.Value);
    }

    [Fact]
    public async Task GetAll_ReturnsAllDevices()
    {
        // Arrange
        var mockService = new Mock<IHumidityDeviceService>();

        var devices = new List<HumidityDeviceDto>
        {
            new()
            {
                Id = 1,
                Name = "Sensor 1",
                Location = "Living Room"
            },
            new()
            {
                Id = 2,
                Name = "Sensor 2",
                Location = "Bedroom"
            }
        };

        mockService
            .Setup(service => service.GetAllAsync())
            .ReturnsAsync(devices);

        var controller = new HumidityDevicesController(
            mockService.Object);

        // Act
        var actionResult = await controller.GetAll();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(
            actionResult.Result);

        var result = Assert.IsAssignableFrom<
            IEnumerable<HumidityDeviceDto>>(okResult.Value);

        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async Task GetById_WhenDeviceExists_ReturnsOk()
    {
        // Arrange
        var mockService = new Mock<IHumidityDeviceService>();

        var device = new HumidityDeviceDto
        {
            Id = 1,
            Name = "Test Sensor",
            Location = "Test Room"
        };

        mockService
            .Setup(service => service.GetByIdAsync(1))
            .ReturnsAsync(device);

        var controller = new HumidityDevicesController(
            mockService.Object);

        // Act
        var actionResult = await controller.GetById(1);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(
            actionResult.Result);

        Assert.Equal(device, okResult.Value);
    }

    [Fact]
    public async Task GetById_WhenDeviceDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        var mockService = new Mock<IHumidityDeviceService>();

        mockService
            .Setup(service => service.GetByIdAsync(999))
            .ReturnsAsync((HumidityDeviceDto?)null);

        var controller = new HumidityDevicesController(
            mockService.Object);

        // Act
        var actionResult = await controller.GetById(999);

        // Assert
        Assert.IsType<NotFoundResult>(actionResult.Result);
    }

    [Fact]
    public async Task Update_WhenDeviceExists_ReturnsNoContent()
    {
        // Arrange
        var mockService = new Mock<IHumidityDeviceService>();

        var request = new UpdateHumidityDeviceRequestDto
        {
            Name = "Updated Sensor",
            Location = "Updated Room"
        };

        mockService
            .Setup(service => service.UpdateAsync(1, request))
            .ReturnsAsync(true);

        var controller = new HumidityDevicesController(
            mockService.Object);

        // Act
        var actionResult = await controller.Update(1, request);

        // Assert
        Assert.IsType<NoContentResult>(actionResult);
    }

    [Fact]
    public async Task Update_WhenDeviceDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        var mockService = new Mock<IHumidityDeviceService>();

        var request = new UpdateHumidityDeviceRequestDto
        {
            Name = "Updated Sensor",
            Location = "Updated Room"
        };

        mockService
            .Setup(service => service.UpdateAsync(999, request))
            .ReturnsAsync(false);

        var controller = new HumidityDevicesController(
            mockService.Object);

        // Act
        var actionResult = await controller.Update(999, request);

        // Assert
        Assert.IsType<NotFoundResult>(actionResult);
    }

    [Fact]
    public async Task Delete_WhenDeviceExists_ReturnsNoContent()
    {
        // Arrange
        var mockService = new Mock<IHumidityDeviceService>();

        mockService
            .Setup(service => service.DeleteAsync(1))
            .ReturnsAsync(true);

        var controller = new HumidityDevicesController(
            mockService.Object);

        // Act
        var actionResult = await controller.Delete(1);

        // Assert
        Assert.IsType<NoContentResult>(actionResult);
    }

    [Fact]
    public async Task Delete_WhenDeviceDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        var mockService = new Mock<IHumidityDeviceService>();

        mockService
            .Setup(service => service.DeleteAsync(999))
            .ReturnsAsync(false);

        var controller = new HumidityDevicesController(
            mockService.Object);

        // Act
        var actionResult = await controller.Delete(999);

        // Assert
        Assert.IsType<NotFoundResult>(actionResult);
    }
}




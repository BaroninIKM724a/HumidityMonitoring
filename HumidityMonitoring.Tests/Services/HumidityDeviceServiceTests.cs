
using AutoMapper;
using HumidityMonitoring.Application.DTOs;
using HumidityMonitoring.Application.Mapping;
using HumidityMonitoring.Domain.Entities;
using HumidityMonitoring.Infrastructure.Data;
using HumidityMonitoring.Infrastructure.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace HumidityMonitoring.Tests.Services;

public class HumidityDeviceServiceTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly HumidityDbContext _context;
    private readonly HumidityDeviceService _service;

    public HumidityDeviceServiceTests()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<HumidityDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new HumidityDbContext(options);
        _context.Database.EnsureCreated();

        var configuration = new MapperConfiguration(
            cfg => cfg.AddProfile<HumidityMappingProfile>(),
            NullLoggerFactory.Instance);

        var mapper = configuration.CreateMapper();

        _service = new HumidityDeviceService(_context, mapper);
    }

    [Fact]
    public async Task CreateAsync_WithValidRequest_CreatesDevice()
    {
        // Arrange
        var request = new CreateHumidityDeviceRequestDto
        {
            Name = "Test Sensor",
            Location = "Test Room"
        };

        // Act
        var result = await _service.CreateAsync(request);

        // Assert
        Assert.True(result.Id > 0);
        Assert.Equal("Test Sensor", result.Name);
        Assert.Equal("Test Room", result.Location);
        Assert.NotEqual(default, result.CreatedDate);

        var deviceInDatabase = await _context.HumidityDevices
            .FindAsync(result.Id);

        Assert.NotNull(deviceInDatabase);
    }

    [Fact]
    public async Task GetAllAsync_WhenDevicesExist_ReturnsAllDevices()
    {
        // Arrange
        _context.HumidityDevices.AddRange(
            new HumidityDevice
            {
                Name = "Sensor A",
                Location = "Room A",
                CreatedDate = DateTime.UtcNow
            },
            new HumidityDevice
            {
                Name = "Sensor B",
                Location = "Room B",
                CreatedDate = DateTime.UtcNow
            });

        await _context.SaveChangesAsync();

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.Equal(2, result.Count());
        Assert.Equal(
            new[] { "Sensor A", "Sensor B" },
            result.Select(device => device.Name).ToArray());
    }

    [Fact]
    public async Task GetByIdAsync_WhenDeviceExists_ReturnsDevice()
    {
        // Arrange
        var device = new HumidityDevice
        {
            Name = "Test Sensor",
            Location = "Test Room",
            CreatedDate = DateTime.UtcNow
        };

        _context.HumidityDevices.Add(device);
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.GetByIdAsync(device.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(device.Id, result.Id);
        Assert.Equal("Test Sensor", result.Name);
    }

    [Fact]
    public async Task GetByIdAsync_WhenDeviceDoesNotExist_ReturnsNull()
    {
        // Act
        var result = await _service.GetByIdAsync(999);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateAsync_WhenDeviceExists_UpdatesDevice()
    {
        // Arrange
        var device = new HumidityDevice
        {
            Name = "Old Sensor",
            Location = "Old Room",
            CreatedDate = DateTime.UtcNow
        };

        _context.HumidityDevices.Add(device);
        await _context.SaveChangesAsync();

        var request = new UpdateHumidityDeviceRequestDto
        {
            Name = "Updated Sensor",
            Location = "Updated Room"
        };

        // Act
        var result = await _service.UpdateAsync(device.Id, request);

        // Assert
        Assert.True(result);

        var updatedDevice = await _context.HumidityDevices
            .FindAsync(device.Id);

        Assert.NotNull(updatedDevice);
        Assert.Equal("Updated Sensor", updatedDevice.Name);
        Assert.Equal("Updated Room", updatedDevice.Location);
    }

    [Fact]
    public async Task UpdateAsync_WhenDeviceDoesNotExist_ReturnsFalse()
    {
        // Arrange
        var request = new UpdateHumidityDeviceRequestDto
        {
            Name = "Updated Sensor",
            Location = "Updated Room"
        };

        // Act
        var result = await _service.UpdateAsync(999, request);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task DeleteAsync_WhenDeviceExists_DeletesDevice()
    {
        // Arrange
        var device = new HumidityDevice
        {
            Name = "Test Sensor",
            Location = "Test Room",
            CreatedDate = DateTime.UtcNow
        };

        _context.HumidityDevices.Add(device);
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.DeleteAsync(device.Id);

        // Assert
        Assert.True(result);

        var deletedDevice = await _context.HumidityDevices
            .FindAsync(device.Id);

        Assert.Null(deletedDevice);
    }

    [Fact]
    public async Task DeleteAsync_WhenDeviceDoesNotExist_ReturnsFalse()
    {
        // Act
        var result = await _service.DeleteAsync(999);

        // Assert
        Assert.False(result);
    }

    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
    }
}



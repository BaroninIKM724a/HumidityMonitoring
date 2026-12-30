using AutoMapper;
using HumidityMonitoring.Application.DTOs;
using HumidityMonitoring.Application.Interfaces;
using HumidityMonitoring.Application.Mapping;
using HumidityMonitoring.Application.Services;
using HumidityMonitoring.Domain.Entities;
using HumidityMonitoring.Domain.Enums;
using HumidityMonitoring.Infrastructure.Data;
using HumidityMonitoring.Infrastructure.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace HumidityMonitoring.Tests.Services;

public class HumidityMeasurementServiceTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly HumidityDbContext _context;
    private readonly HumidityMeasurementService _service;

    public HumidityMeasurementServiceTests()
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

        IHumidityCalculationService calculationService =
            new HumidityCalculationService();

        _service = new HumidityMeasurementService(
            _context,
            calculationService,
            mapper);
    }

    private async Task<HumidityDevice> CreateDeviceAsync()
    {
        var device = new HumidityDevice
        {
            Name = "Test Sensor",
            Location = "Test Room",
            CreatedDate = DateTime.UtcNow
        };

        _context.HumidityDevices.Add(device);
        await _context.SaveChangesAsync();

        return device;
    }

    [Fact]
    public async Task CreateAsync_WithValidRequest_CreatesMeasurement()
    {
        // Arrange
        var device = await CreateDeviceAsync();

        var request = new CreateHumidityMeasurementRequestDto
        {
            HumidityPercentage = 50,
            HumidityDeviceId = device.Id
        };

        // Act
        var result = await _service.CreateAsync(request);

        // Assert
        Assert.True(result.Id > 0);
        Assert.Equal(50, result.HumidityPercentage);
        Assert.Equal(HumidityState.Normal, result.State);
        Assert.Equal(device.Id, result.HumidityDeviceId);
        Assert.NotEqual(default, result.MeasurementDate);

        var measurementInDatabase =
            await _context.HumidityMeasurements.FindAsync(result.Id);

        Assert.NotNull(measurementInDatabase);
    }

    [Fact]
    public async Task CreateAsync_WhenDeviceDoesNotExist_ThrowsArgumentException()
    {
        // Arrange
        var request = new CreateHumidityMeasurementRequestDto
        {
            HumidityPercentage = 50,
            HumidityDeviceId = 999
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.CreateAsync(request));
    }

    [Fact]
    public async Task GetAllAsync_WhenMeasurementsExist_ReturnsAllMeasurements()
    {
        // Arrange
        var device = await CreateDeviceAsync();

        _context.HumidityMeasurements.AddRange(
            new HumidityMeasurement
            {
                HumidityPercentage = 20,
                State = HumidityState.Dry,
                MeasurementDate = DateTime.UtcNow.AddMinutes(-2),
                HumidityDeviceId = device.Id
            },
            new HumidityMeasurement
            {
                HumidityPercentage = 50,
                State = HumidityState.Normal,
                MeasurementDate = DateTime.UtcNow,
                HumidityDeviceId = device.Id
            });

        await _context.SaveChangesAsync();

        // Act
        var result = (await _service.GetAllAsync()).ToList();

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal(50, result[0].HumidityPercentage);
        Assert.Equal(20, result[1].HumidityPercentage);
    }

    [Fact]
    public async Task GetAllAsync_WithDeviceId_FiltersMeasurements()
    {
        // Arrange
        var firstDevice = await CreateDeviceAsync();

        var secondDevice = new HumidityDevice
        {
            Name = "Second Sensor",
            Location = "Second Room",
            CreatedDate = DateTime.UtcNow
        };

        _context.HumidityDevices.Add(secondDevice);
        await _context.SaveChangesAsync();

        _context.HumidityMeasurements.AddRange(
            new HumidityMeasurement
            {
                HumidityPercentage = 20,
                State = HumidityState.Dry,
                MeasurementDate = DateTime.UtcNow,
                HumidityDeviceId = firstDevice.Id
            },
            new HumidityMeasurement
            {
                HumidityPercentage = 80,
                State = HumidityState.Humid,
                MeasurementDate = DateTime.UtcNow,
                HumidityDeviceId = secondDevice.Id
            });

        await _context.SaveChangesAsync();

        // Act
        var result = (await _service.GetAllAsync(firstDevice.Id)).ToList();

        // Assert
        var measurement = Assert.Single(result);
        Assert.Equal(firstDevice.Id, measurement.HumidityDeviceId);
        Assert.Equal(20, measurement.HumidityPercentage);
    }

    [Fact]
    public async Task GetByIdAsync_WhenMeasurementExists_ReturnsMeasurement()
    {
        // Arrange
        var device = await CreateDeviceAsync();

        var measurement = new HumidityMeasurement
        {
            HumidityPercentage = 50,
            State = HumidityState.Normal,
            MeasurementDate = DateTime.UtcNow,
            HumidityDeviceId = device.Id
        };

        _context.HumidityMeasurements.Add(measurement);
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.GetByIdAsync(measurement.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(measurement.Id, result.Id);
        Assert.Equal(50, result.HumidityPercentage);
        Assert.Equal(HumidityState.Normal, result.State);
    }

    [Fact]
    public async Task GetByIdAsync_WhenMeasurementDoesNotExist_ReturnsNull()
    {
        // Act
        var result = await _service.GetByIdAsync(999);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task DeleteAsync_WhenMeasurementExists_DeletesMeasurement()
    {
        // Arrange
        var device = await CreateDeviceAsync();

        var measurement = new HumidityMeasurement
        {
            HumidityPercentage = 50,
            State = HumidityState.Normal,
            MeasurementDate = DateTime.UtcNow,
            HumidityDeviceId = device.Id
        };

        _context.HumidityMeasurements.Add(measurement);
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.DeleteAsync(measurement.Id);

        // Assert
        Assert.True(result);

        var deletedMeasurement =
            await _context.HumidityMeasurements.FindAsync(measurement.Id);

        Assert.Null(deletedMeasurement);
    }

    [Fact]
    public async Task DeleteAsync_WhenMeasurementDoesNotExist_ReturnsFalse()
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




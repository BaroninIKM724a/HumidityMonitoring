using AutoMapper;
using HumidityMonitoring.Application.DTOs;
using HumidityMonitoring.Application.Interfaces;
using HumidityMonitoring.Domain.Entities;
using HumidityMonitoring.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HumidityMonitoring.Infrastructure.Services;

public class HumidityMeasurementService : IHumidityMeasurementService
{
    private readonly HumidityDbContext _context;
    private readonly IHumidityCalculationService _calculationService;
    private readonly IMapper _mapper;

    public HumidityMeasurementService(
        HumidityDbContext context,
        IHumidityCalculationService calculationService,
        IMapper mapper)
    {
        _context = context;
        _calculationService = calculationService;
        _mapper = mapper;
    }

    public async Task<HumidityMeasurementDto> CreateAsync(
        CreateHumidityMeasurementRequestDto request)
    {
        var device = await _context.HumidityDevices
            .FindAsync(request.HumidityDeviceId);

        if (device == null)
        {
            throw new ArgumentException("Humidity device not found.");
        }

        var state = _calculationService.CalculateState(
            request.HumidityPercentage);

        var measurement = new HumidityMeasurement
        {
            HumidityPercentage = request.HumidityPercentage,
            State = state,
            MeasurementDate = DateTime.UtcNow,
            HumidityDeviceId = request.HumidityDeviceId
        };

        _context.HumidityMeasurements.Add(measurement);

        await _context.SaveChangesAsync();

        return _mapper.Map<HumidityMeasurementDto>(measurement);
    }

    public async Task<IEnumerable<HumidityMeasurementDto>> GetAllAsync(
        int? humidityDeviceId = null)
    {
        var query = _context.HumidityMeasurements
            .AsNoTracking()
            .AsQueryable();

        if (humidityDeviceId.HasValue)
        {
            query = query.Where(
                measurement => measurement.HumidityDeviceId == humidityDeviceId.Value);
        }

        var measurements = await query
            .OrderByDescending(measurement => measurement.MeasurementDate)
            .ToListAsync();

        return _mapper.Map<IEnumerable<HumidityMeasurementDto>>(measurements);
    }

    public async Task<HumidityMeasurementDto?> GetByIdAsync(int id)
    {
        var measurement = await _context.HumidityMeasurements
            .AsNoTracking()
            .FirstOrDefaultAsync(measurement => measurement.Id == id);

        if (measurement == null)
        {
            return null;
        }

        return _mapper.Map<HumidityMeasurementDto>(measurement);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var measurement = await _context.HumidityMeasurements
            .FindAsync(id);

        if (measurement == null)
        {
            return false;
        }

        _context.HumidityMeasurements.Remove(measurement);

        await _context.SaveChangesAsync();

        return true;
    }
}



using AutoMapper;
using HumidityMonitoring.Application.DTOs;
using HumidityMonitoring.Application.Interfaces;
using HumidityMonitoring.Domain.Entities;
using HumidityMonitoring.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HumidityMonitoring.Infrastructure.Services;

public class HumidityDeviceService : IHumidityDeviceService
{
    private readonly HumidityDbContext _context;
    private readonly IMapper _mapper;

    public HumidityDeviceService(
        HumidityDbContext context,
        IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<HumidityDeviceDto> CreateAsync(
        CreateHumidityDeviceRequestDto request)
    {
        var device = _mapper.Map<HumidityDevice>(request);

        device.CreatedDate = DateTime.UtcNow;

        _context.HumidityDevices.Add(device);

        await _context.SaveChangesAsync();

        return _mapper.Map<HumidityDeviceDto>(device);
    }

    public async Task<IEnumerable<HumidityDeviceDto>> GetAllAsync()
    {
        var devices = await _context.HumidityDevices
            .AsNoTracking()
            .OrderBy(device => device.Name)
            .ToListAsync();

        return _mapper.Map<IEnumerable<HumidityDeviceDto>>(devices);
    }

    public async Task<HumidityDeviceDto?> GetByIdAsync(int id)
    {
        var device = await _context.HumidityDevices
            .AsNoTracking()
            .FirstOrDefaultAsync(device => device.Id == id);

        if (device == null)
        {
            return null;
        }

        return _mapper.Map<HumidityDeviceDto>(device);
    }

    public async Task<bool> UpdateAsync(
        int id,
        UpdateHumidityDeviceRequestDto request)
    {
        var device = await _context.HumidityDevices.FindAsync(id);

        if (device == null)
        {
            return false;
        }

        _mapper.Map(request, device);

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var device = await _context.HumidityDevices.FindAsync(id);

        if (device == null)
        {
            return false;
        }

        _context.HumidityDevices.Remove(device);

        await _context.SaveChangesAsync();

        return true;
    }
}



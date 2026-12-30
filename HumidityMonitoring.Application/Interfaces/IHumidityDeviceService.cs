using HumidityMonitoring.Application.DTOs;

namespace HumidityMonitoring.Application.Interfaces;

public interface IHumidityDeviceService
{
    Task<HumidityDeviceDto> CreateAsync(
        CreateHumidityDeviceRequestDto request);

    Task<IEnumerable<HumidityDeviceDto>> GetAllAsync();

    Task<HumidityDeviceDto?> GetByIdAsync(int id);

    Task<bool> UpdateAsync(
        int id,
        UpdateHumidityDeviceRequestDto request);

    Task<bool> DeleteAsync(int id);
}



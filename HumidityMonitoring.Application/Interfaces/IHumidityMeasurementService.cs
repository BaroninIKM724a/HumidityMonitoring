using HumidityMonitoring.Application.DTOs;

namespace HumidityMonitoring.Application.Interfaces;

public interface IHumidityMeasurementService
{
    Task<HumidityMeasurementDto> CreateAsync(
        CreateHumidityMeasurementRequestDto request);

    Task<IEnumerable<HumidityMeasurementDto>> GetAllAsync(
        int? humidityDeviceId = null);

    Task<HumidityMeasurementDto?> GetByIdAsync(int id);

    Task<bool> DeleteAsync(int id);
}



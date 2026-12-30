using HumidityMonitoring.Domain.Enums;

namespace HumidityMonitoring.Application.DTOs;

public class HumidityMeasurementDto
{
    public int Id { get; set; }

    public double HumidityPercentage { get; set; }

    public HumidityState State { get; set; }

    public DateTime MeasurementDate { get; set; }

    public int HumidityDeviceId { get; set; }
}



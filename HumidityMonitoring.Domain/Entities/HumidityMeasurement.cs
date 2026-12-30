namespace HumidityMonitoring.Domain.Entities;

using HumidityMonitoring.Domain.Enums;

public class HumidityMeasurement
{
    public int Id { get; set; }

    public double HumidityPercentage { get; set; }

    public HumidityState State { get; set; }

    public DateTime MeasurementDate { get; set; }

    public int HumidityDeviceId { get; set; }

    public HumidityDevice HumidityDevice { get; set; } = null!;
}



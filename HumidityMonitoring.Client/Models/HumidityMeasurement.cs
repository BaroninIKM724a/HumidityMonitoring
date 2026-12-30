namespace HumidityMonitoring.Client.Models;

public class HumidityMeasurement
{
    public int Id { get; set; }

    public double HumidityPercentage { get; set; }

    public int State { get; set; }

    public DateTime MeasurementDate { get; set; }

    public int HumidityDeviceId { get; set; }

    public string StateName => State switch
    {
        0 => "Dry",
        1 => "Normal",
        2 => "Humid",
        _ => "Unknown"
    };
}




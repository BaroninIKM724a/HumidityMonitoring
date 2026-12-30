namespace HumidityMonitoring.Client.Models;

public class CalculateHumidityResponse
{
    public double HumidityPercentage { get; set; }

    public int State { get; set; }

    public string Recommendation { get; set; } = string.Empty;

    public string StateName => State switch
    {
        0 => "Dry",
        1 => "Normal",
        2 => "Humid",
        _ => "Unknown"
    };
}



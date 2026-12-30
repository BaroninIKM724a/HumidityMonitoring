using HumidityMonitoring.Domain.Enums;

namespace HumidityMonitoring.Application.DTOs;

public class CalculateHumidityResponseDto
{
    public double HumidityPercentage { get; set; }

    public HumidityState State { get; set; }

    public string Recommendation { get; set; } = string.Empty;
}



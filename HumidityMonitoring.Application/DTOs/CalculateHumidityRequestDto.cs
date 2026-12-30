using System.ComponentModel.DataAnnotations;

namespace HumidityMonitoring.Application.DTOs;

public class CalculateHumidityRequestDto
{
    [Range(0, 100, ErrorMessage = "Humidity must be between 0 and 100 percent.")]
    public double HumidityPercentage { get; set; }
}



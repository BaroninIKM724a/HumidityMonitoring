using System.ComponentModel.DataAnnotations;

namespace HumidityMonitoring.Application.DTOs;

public class CreateHumidityMeasurementRequestDto
{
    [Range(0, 100,
        ErrorMessage = "Humidity must be between 0 and 100 percent.")]
    public double HumidityPercentage { get; set; }

    [Required]
    [Range(1, int.MaxValue,
        ErrorMessage = "A valid humidity device ID is required.")]
    public int HumidityDeviceId { get; set; }
}



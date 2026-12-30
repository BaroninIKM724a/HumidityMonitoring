using System.ComponentModel.DataAnnotations;

namespace HumidityMonitoring.Application.DTOs;

public class CreateHumidityDeviceRequestDto
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string Location { get; set; } = string.Empty;
}



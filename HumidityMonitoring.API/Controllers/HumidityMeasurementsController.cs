using HumidityMonitoring.Application.DTOs;
using HumidityMonitoring.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HumidityMonitoring.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class HumidityMeasurementsController : ControllerBase
{
    private readonly IHumidityMeasurementService _measurementService;

    public HumidityMeasurementsController(
        IHumidityMeasurementService measurementService)
    {
        _measurementService = measurementService;
    }

    [HttpPost]
    public async Task<ActionResult<HumidityMeasurementDto>> Create(
    [FromBody] CreateHumidityMeasurementRequestDto request)
    {
        try
        {
            var measurement = await _measurementService.CreateAsync(request);

            return CreatedAtAction(
                nameof(GetById),
                new { id = measurement.Id },
                measurement);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<HumidityMeasurementDto>>> GetAll(
    [FromQuery] int? humidityDeviceId = null)
    {
        var measurements = await _measurementService.GetAllAsync(
            humidityDeviceId);

        return Ok(measurements);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<HumidityMeasurementDto>> GetById(int id)
    {
        var measurement = await _measurementService.GetByIdAsync(id);

        if (measurement == null)
        {
            return NotFound();
        }

        return Ok(measurement);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _measurementService.DeleteAsync(id);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}



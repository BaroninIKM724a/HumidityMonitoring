using HumidityMonitoring.Application.DTOs;
using HumidityMonitoring.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HumidityMonitoring.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class HumidityDevicesController : ControllerBase
{
    private readonly IHumidityDeviceService _deviceService;

    public HumidityDevicesController(
        IHumidityDeviceService deviceService)
    {
        _deviceService = deviceService;
    }

    [HttpPost]
    public async Task<ActionResult<HumidityDeviceDto>> Create(
        [FromBody] CreateHumidityDeviceRequestDto request)
    {
        var device = await _deviceService.CreateAsync(request);

        return CreatedAtAction(
            nameof(GetById),
            new { id = device.Id },
            device);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<HumidityDeviceDto>>> GetAll()
    {
        var devices = await _deviceService.GetAllAsync();

        return Ok(devices);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<HumidityDeviceDto>> GetById(int id)
    {
        var device = await _deviceService.GetByIdAsync(id);

        if (device == null)
        {
            return NotFound();
        }

        return Ok(device);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdateHumidityDeviceRequestDto request)
    {
        var updated = await _deviceService.UpdateAsync(id, request);

        if (!updated)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _deviceService.DeleteAsync(id);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}



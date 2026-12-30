using HumidityMonitoring.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using HumidityMonitoring.Application.DTOs;
using HumidityMonitoring.Domain.Enums;

namespace HumidityMonitoring.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HumidityController : ControllerBase
    {
        private readonly IHumidityCalculationService _humidityCalculationService;

        public HumidityController(
            IHumidityCalculationService humidityCalculationService)
        {
            _humidityCalculationService = humidityCalculationService;
        }


        [HttpPost("calculate")]
        public ActionResult<CalculateHumidityResponseDto> Calculate(
            [FromBody] CalculateHumidityRequestDto request)
        {
            HumidityState state = _humidityCalculationService
                .CalculateState(request.HumidityPercentage);

            string recommendation = _humidityCalculationService
                .GetRecommendation(state);

            var response = new CalculateHumidityResponseDto
            {
                HumidityPercentage = request.HumidityPercentage,
                State = state,
                Recommendation = recommendation
            };

            return Ok(response);
        }

    }
}



using HumidityMonitoring.Domain.Enums;

namespace HumidityMonitoring.Application.Interfaces;

public interface IHumidityCalculationService
{
    HumidityState CalculateState(double humidityPercentage);

    string GetRecommendation(HumidityState state);
}




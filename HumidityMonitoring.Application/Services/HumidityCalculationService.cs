using System;
using HumidityMonitoring.Application.Interfaces;
using HumidityMonitoring.Domain.Enums;

namespace HumidityMonitoring.Application.Services;

public class HumidityCalculationService : IHumidityCalculationService
{

    public HumidityState CalculateState(double humidityPercentage)
    {
        if (humidityPercentage < 0 || humidityPercentage > 100)
        {
            throw new ArgumentOutOfRangeException(
                nameof(humidityPercentage),
                "Humidity must be between 0 and 100 percent.");
        }

        if (humidityPercentage < 40)
        {
            return HumidityState.Dry;
        }

        if (humidityPercentage <= 60)
        {
            return HumidityState.Normal;
        }

        return HumidityState.Humid;
    }

    public string GetRecommendation(HumidityState state)
    {
        return state switch
        {
            HumidityState.Dry =>
                "The air is too dry. Consider increasing humidity.",

            HumidityState.Normal =>
                "The humidity level is normal. No action is required.",

            HumidityState.Humid =>
                "The air is too humid. Consider reducing humidity.",

            _ => throw new ArgumentOutOfRangeException(nameof(state))
        };
    }

}




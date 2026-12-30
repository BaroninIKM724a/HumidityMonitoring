using HumidityMonitoring.Application.Services;
using HumidityMonitoring.Domain.Enums;

namespace HumidityMonitoring.Tests.Services;

public class HumidityCalculationServiceTests
{
    private readonly HumidityCalculationService _service = new();

    [Fact]
    public void CalculateState_WhenHumidityIs20_ReturnsDry()
    {
        // Arrange
        double humidity = 20;

        // Act
        HumidityState result = _service.CalculateState(humidity);

        // Assert
        Assert.Equal(HumidityState.Dry, result);
    }

    [Fact]
    public void CalculateState_WhenHumidityIs50_ReturnsNormal()
    {
        // Arrange
        double humidity = 50;

        // Act
        HumidityState result = _service.CalculateState(humidity);

        // Assert
        Assert.Equal(HumidityState.Normal, result);
    }

    [Fact]
    public void CalculateState_WhenHumidityIs80_ReturnsHumid()
    {
        // Arrange
        double humidity = 80;

        // Act
        HumidityState result = _service.CalculateState(humidity);

        // Assert
        Assert.Equal(HumidityState.Humid, result);
    }

    [Fact]
    public void CalculateState_WhenHumidityIs39_ReturnsDry()
    {
        // Arrange
        double humidity = 39;

        // Act
        HumidityState result = _service.CalculateState(humidity);

        // Assert
        Assert.Equal(HumidityState.Dry, result);
    }

    [Fact]
    public void CalculateState_WhenHumidityIs40_ReturnsNormal()
    {
        // Arrange
        double humidity = 40;

        // Act
        HumidityState result = _service.CalculateState(humidity);

        // Assert
        Assert.Equal(HumidityState.Normal, result);
    }

    [Fact]
    public void CalculateState_WhenHumidityIs60_ReturnsNormal()
    {
        // Arrange
        double humidity = 60;

        // Act
        HumidityState result = _service.CalculateState(humidity);

        // Assert
        Assert.Equal(HumidityState.Normal, result);
    }

    [Fact]
    public void CalculateState_WhenHumidityIs61_ReturnsHumid()
    {
        // Arrange
        double humidity = 61;

        // Act
        HumidityState result = _service.CalculateState(humidity);

        // Assert
        Assert.Equal(HumidityState.Humid, result);
    }

    [Fact]
    public void CalculateState_WhenHumidityIsNegative_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        double humidity = -1;

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(
            () => _service.CalculateState(humidity));
    }

    [Fact]
    public void CalculateState_WhenHumidityIsAbove100_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        double humidity = 101;

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(
            () => _service.CalculateState(humidity));
    }

    [Fact]
    public void GetRecommendation_WhenStateIsDry_ReturnsDryRecommendation()
    {
        // Arrange
        HumidityState state = HumidityState.Dry;

        // Act
        string result = _service.GetRecommendation(state);

        // Assert
        Assert.Equal(
            "The air is too dry. Consider increasing humidity.",
            result);
    }

    [Fact]
    public void GetRecommendation_WhenStateIsNormal_ReturnsNormalRecommendation()
    {
        // Arrange
        HumidityState state = HumidityState.Normal;

        // Act
        string result = _service.GetRecommendation(state);

        // Assert
        Assert.Equal(
            "The humidity level is normal. No action is required.",
            result);
    }

    [Fact]
    public void GetRecommendation_WhenStateIsHumid_ReturnsHumidRecommendation()
    {
        // Arrange
        HumidityState state = HumidityState.Humid;

        // Act
        string result = _service.GetRecommendation(state);

        // Assert
        Assert.Equal(
            "The air is too humid. Consider reducing humidity.",
            result);
    }

    [Fact]
    public void GetRecommendation_WhenStateIsInvalid_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        HumidityState state = (HumidityState)999;

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(
            () => _service.GetRecommendation(state));
    }
}




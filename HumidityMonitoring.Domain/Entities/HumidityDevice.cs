namespace HumidityMonitoring.Domain.Entities;

public class HumidityDevice
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public DateTime CreatedDate { get; set; }

    public ICollection<HumidityMeasurement> Measurements { get; set; }
    = new List<HumidityMeasurement>();
}



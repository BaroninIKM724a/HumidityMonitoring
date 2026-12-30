namespace HumidityMonitoring.Client.Models;

public class HumidityDevice
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public DateTime CreatedDate { get; set; }
}



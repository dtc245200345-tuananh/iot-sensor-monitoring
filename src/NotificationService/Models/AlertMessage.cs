
namespace NotificationService.Models;

public class AlertMessage
{
    public Guid SensorId { get; set; }
    public string SensorName { get; set; } = string.Empty;
    public double Value { get; set; }
    public double Threshold { get; set; }
    public DateTimeOffset MeasuredAtUtc { get; set; }
    public string Message { get; set; } = string.Empty;
}

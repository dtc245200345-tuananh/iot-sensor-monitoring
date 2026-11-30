
using Microsoft.AspNetCore.SignalR.Client;

var connection = new HubConnectionBuilder()
    .WithUrl("http://localhost:5001/hubs/alerts")
    .WithAutomaticReconnect()
    .Build();

// Đăng ký sự kiện nhận cảnh báo từ server
connection.On<AlertMessage>("ReceiveAlert", alert =>
{
    Console.WriteLine();
    Console.WriteLine("========== CANH BAO IOT ==========");
    Console.WriteLine($"Cam bien: {alert.SensorName}");
    Console.WriteLine($"Gia tri: {alert.Value}");
    Console.WriteLine($"Nguong: {alert.Threshold}");
    Console.WriteLine($"Thong bao: {alert.Message}");
    Console.WriteLine($"Thoi gian: {alert.MeasuredAtUtc}");
    Console.WriteLine("==================================");
});

// Theo dõi trạng thái kết nối
connection.Reconnecting += error =>
{
    Console.WriteLine("Dang ket noi lai SignalR...");
    return Task.CompletedTask;
};

connection.Reconnected += connectionId =>
{
    Console.WriteLine("Da ket noi lai SignalR!");
    return Task.CompletedTask;
};

try
{
    await connection.StartAsync();

    Console.WriteLine("Dashboard da ket noi SignalR!");
    Console.WriteLine("Dang cho nhan canh bao...");
    Console.WriteLine("Nhan Ctrl + C de dung.");

    await Task.Delay(Timeout.Infinite);
}
catch (Exception ex)
{
    Console.WriteLine($"Loi ket noi: {ex.Message}");
}

public class AlertMessage
{
    public Guid SensorId { get; set; }
    public string SensorName { get; set; } = string.Empty;
    public double Value { get; set; }
    public double Threshold { get; set; }
    public DateTimeOffset MeasuredAtUtc { get; set; }
    public string Message { get; set; } = string.Empty;
}

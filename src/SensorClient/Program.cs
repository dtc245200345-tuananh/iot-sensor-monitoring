
using System.Net.Http.Json;

var baseUrl = args.Length > 0 ? args[0] : "http://localhost:5000/";

using var httpClient = new HttpClient
{
    BaseAddress = new Uri(baseUrl)
};

// Khai báo các cảm biến cần mô phỏng
var sensorConfigs = new[]
{
    new CreateSensorRequest(
        "Cảm biến nhiệt độ phòng 01",
        "Temperature",
        "Phòng thực hành",
        40),

    new CreateSensorRequest(
        "Cảm biến độ ẩm phòng 01",
        "Humidity",
        "Phòng thực hành",
        70),

    new CreateSensorRequest(
        "Cảm biến nhiệt độ phòng 02",
        "Temperature",
        "Phòng máy",
        35)
};

var sensors = new List<SensorDto>();

Console.WriteLine("=== IOT SENSOR CLIENT ===");

// Đăng ký các cảm biến lên Sensor API
foreach (var config in sensorConfigs)
{
    using var response = await httpClient.PostAsJsonAsync(
        "sensors", config);

    if (!response.IsSuccessStatusCode)
    {
        var error = await response.Content.ReadAsStringAsync();
        Console.WriteLine($"Đăng ký thất bại: {error}");
        continue;
    }

    var sensor = await response.Content.ReadFromJsonAsync<SensorDto>();

    if (sensor is not null)
    {
        sensors.Add(sensor);
        Console.WriteLine($"Đã đăng ký: {sensor.Name} - ID: {sensor.Id}");
    }
}

if (sensors.Count == 0)
{
    Console.WriteLine("Không có cảm biến nào được đăng ký. Kết thúc.");
    return;
}

Console.WriteLine();
Console.WriteLine("Bắt đầu gửi dữ liệu. Nhấn Ctrl + C để dừng.");

// Liên tục gửi dữ liệu từ các cảm biến
while (true)
{
    foreach (var sensor in sensors)
    {
        double value = sensor.Type switch
        {
            "Temperature" => Random.Shared.NextDouble() * 20 + 25,
            "Humidity" => Random.Shared.NextDouble() * 50 + 40,
            _ => Random.Shared.NextDouble() * 100
        };

        var reading = new CreateReadingRequest(
            value,
            DateTimeOffset.UtcNow);

        using var response = await httpClient.PostAsJsonAsync(
            $"sensors/{sensor.Id}/readings", reading);

        if (response.IsSuccessStatusCode)
        {
            string status = value > sensor.AlertThreshold
                ? "VƯỢT NGƯỠNG"
                : "Bình thường";

            Console.WriteLine(
                $"[{DateTime.Now:HH:mm:ss}] {sensor.Name}: " +
                $"{value:F1} - {status}");
        }
        else
        {
            var error = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Gửi dữ liệu thất bại: {error}");
        }
    }

    Console.WriteLine("------------------------------");
    await Task.Delay(3000);
}

// Các DTO dùng để giao tiếp với Sensor API
public record CreateSensorRequest(
    string Name,
    string Type,
    string? Location,
    double AlertThreshold);

public record SensorDto(
    Guid Id,
    string Name,
    string Type,
    string? Location,
    double AlertThreshold,
    DateTimeOffset CreatedAtUtc);

public record CreateReadingRequest(
    double Value,
    DateTimeOffset? MeasuredAtUtc);

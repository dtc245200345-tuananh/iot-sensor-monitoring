
using Microsoft.AspNetCore.SignalR;
using NotificationService.Hubs;
using NotificationService.Models;

var builder = WebApplication.CreateBuilder(args);

// Đăng ký dịch vụ SignalR
builder.Services.AddSignalR();

var app = builder.Build();

app.MapGet("/", () => new
{
    service = "NotificationService",
    status = "Running"
});

// Endpoint nhận cảnh báo và phát đến DashboardClient
app.MapPost("/api/alerts", async (
    AlertMessage alert,
    IHubContext<AlertHub> hubContext) =>
{
    if (alert.SensorId == Guid.Empty ||
        string.IsNullOrWhiteSpace(alert.SensorName))
    {
        return Results.BadRequest("Thông tin cảm biến không hợp lệ.");
    }

    // Gửi cảnh báo đến nhóm client theo cảm biến
    await hubContext.Clients
        .Group(alert.SensorId.ToString())
        .SendAsync("ReceiveAlert", alert);

    // Đồng thời gửi đến tất cả client đang kết nối
    await hubContext.Clients
        .All
        .SendAsync("ReceiveAlert", alert);

    return Results.Ok(new
    {
        message = "Alert sent successfully",
        sensorId = alert.SensorId
    });
});

// Địa chỉ kết nối SignalR
app.MapHub<AlertHub>("/hubs/alerts");

app.Run();

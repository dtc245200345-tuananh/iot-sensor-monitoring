
using Microsoft.AspNetCore.SignalR;

namespace NotificationService.Hubs;

public class AlertHub : Hub
{
    public async Task JoinSensorGroup(string sensorId)
    {
        await Groups.AddToGroupAsync(
            Context.ConnectionId,
            sensorId);
    }

    public async Task LeaveSensorGroup(string sensorId)
    {
        await Groups.RemoveFromGroupAsync(
            Context.ConnectionId,
            sensorId);
    }
}

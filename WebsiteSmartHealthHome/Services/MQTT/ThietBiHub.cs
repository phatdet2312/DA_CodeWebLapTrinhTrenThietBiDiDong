//services/MQTT/ThietBiHub.cs
using Microsoft.AspNetCore.SignalR;
using System.Text.RegularExpressions;

namespace WebsiteSmartHealthHome.Services.MQTT
{
    public class ThietBiHub : Hub
    {
        // Client sẽ gọi ConnectToRoom để tham gia nhóm theo phòng
        public async Task JoinRoom(int maPhong)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"Phong_{maPhong}");
        }

        public async Task LeaveRoom(int maPhong)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"Phong_{maPhong}");
        }
    }
}

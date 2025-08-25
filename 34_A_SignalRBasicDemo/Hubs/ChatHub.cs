using Microsoft.AspNetCore.SignalR;

namespace _34_A_SignalRBasicDemo.Hubs
{
    public class ChatHub : Hub
    {
        public async Task SendMessage(string user, string message)
        {
            // Clients.All sends the message to all clients connected to this hub
            await Clients.All.SendAsync("ReceiveMessage", user, message);
        }
    }
}

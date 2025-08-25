using Microsoft.AspNetCore.SignalR;

namespace _34_SignalRChatDemo.Hubs
{
    public class ChatHub : Hub<IChatCLient>
    {
        // Method callable by clients
        public async Task SendMessage(string user, string message)
        {
            // Call a method named "ReceiveMessage" on all connected clients
            await Clients.All.ReceiveMessage(user, message);
           
        }

        // You can override OnConnectedAsync and OnDisconnectedAsync for custom logic
        public override async Task OnConnectedAsync()
        {
            Console.WriteLine($"Client connected: {Context.ConnectionId}");
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            Console.WriteLine($"Client disconnected: {Context.ConnectionId}");
            await base.OnDisconnectedAsync(exception);
        }
    }
}

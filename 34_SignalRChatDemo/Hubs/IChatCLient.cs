namespace _34_SignalRChatDemo.Hubs
{
    public interface IChatCLient
    {
        Task ReceiveMessage(string user, string message);

        Task RequestConfirmation(string question);
    }
}

using Microsoft.AspNetCore.SignalR;
using System.Text.RegularExpressions;

namespace ScoreManagement.Hubs
{
    public class NotifyHub : Hub
    {
        public override async Task OnConnectedAsync()
        {
            var email = Context.User?.Claims
                .FirstOrDefault(c => c.Type == "email")?.Value;

            if (!string.IsNullOrEmpty(email))
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, email);
                Console.WriteLine($"Email {email} joined group");
            }

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var email = Context.User?.Claims
                .FirstOrDefault(c => c.Type == "email")?.Value;

            if (!string.IsNullOrEmpty(email))
            {
                await Groups.RemoveFromGroupAsync(Context.ConnectionId, email);
            }

            await base.OnDisconnectedAsync(exception);
        }
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;
namespace ScoreManagement.Hubs
{
        [AllowAnonymous] 
        public class NotificationHub : Hub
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

        // ส่งข้อความถึงผู้ใช้คนเดียว
        public async Task SendNotifyToUser(string username, string message)
        {
            Console.WriteLine($"user : {username} \n message : {message}");
            await Clients.Group(username).SendAsync("ReceiveNotification", message);
        }

        // ส่งข้อความถึงทุกคน
        public async Task SendNotifyToAll(string message)
        {
            await Clients.All.SendAsync("ReceiveNotification", message);
        }

        public async Task JoinGroup(string studentId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, studentId);
        }

    }

}

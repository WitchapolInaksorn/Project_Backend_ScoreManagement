using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using ScoreManagement.Controllers.Base;
using ScoreManagement.Hubs;
using ScoreManagement.Interfaces;
using ScoreManagement.Model;

namespace ScoreManagement.Controllers
{
    [AllowAnonymous]
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationController : BaseController
    {
        private readonly INotificationQuery _notificationQuery;

        public NotificationController(INotificationQuery notificationQuery)
        {
            _notificationQuery = notificationQuery;
        }

        [HttpGet("test-signalr")]
        public async Task<IActionResult> TestSignalR(
    [FromServices] IHubContext<NotificationHub> hub)
        {
            var data = new
            {
                subjectName = "TEST SUBJECT",
                subjectId = "999999",
                section = "1",
                semester = "1",
                academicYear = "2567",
                sendDesc = "🔥 SignalR WORK แล้ว",
                sendTime = DateTime.Now
            };

            Console.WriteLine("🔥 Sending SignalR...");

            await hub.Clients.All.SendAsync("ReceiveNotification", data);

            return Ok("sent");
        }

        [HttpGet("GetNotify/{username}")]
        public async Task<IActionResult> GetNotifications(string username)
        {
            HttpContext pathBase = HttpContext;
            bool isSuccess = false;
            string message = string.Empty;
            List<NotificationResponse<string>> notifications = new List<NotificationResponse<string>>();
            try
            {
                if (string.IsNullOrEmpty(username))
                {
                    return StatusCode(400, new
                    {
                        isSuccess = isSuccess,
                        message = "username is required"
                    });
                }
                // Send notification using the service (which could be NotificationHub)
                notifications = await _notificationQuery.GetNotifications(username);
                isSuccess = true;
            }
            catch(Exception ex)
            {
                message = ex.Message;
                _webEvent.WriteLogException(username, message, ex, pathBase);
            }
            var response = ApiResponse(
                isSuccess: isSuccess,
                messageDescription: message,
                objectResponse: notifications
            );
            return StatusCode(200,response);
        }


    }
}

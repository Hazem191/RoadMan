using Hangfire;
using Microsoft.AspNetCore.SignalR;

namespace RoadMan.Hubs
{
    public class NotificationHub : Hub
    {
        // هنا بنحفظ كل الاتصال المستخدم مع التطبيق
        private static List<string> connections = new List<string>();

        // عند الاتصال بالـ Hub بنضيف ConnectionId
        public override Task OnConnectedAsync()
        {
            connections.Add(Context.ConnectionId);
            return base.OnConnectedAsync();
        }

        // عند الانفصال بنزيل ConnectionId
        public override Task OnDisconnectedAsync(Exception? exception)
        {
            connections.Remove(Context.ConnectionId);
            return base.OnDisconnectedAsync(exception);
        }

        // إرسال رسالة تحفيزية
        public async Task SendMotivation(int userId)
        {
            string message = "Keep going! You're on the right track!";
            await Clients.User(userId.ToString()).SendAsync("ReceiveMotivation", message);
        }

        // إرسال تذكير بالدرس
        public async Task SendLessonReminder(int userId)
        {
            string message = "Reminder: Don't forget to study your lesson today!";
            await Clients.User(userId.ToString()).SendAsync("ReceiveLessonReminder", message);
        }

        // إرسال رسالة عامة (اختياري)
        public async Task SendMessage(string user, string message)
        {
            await Clients.All.SendAsync("ReceiveMessage", user, message);
        }
    }
}

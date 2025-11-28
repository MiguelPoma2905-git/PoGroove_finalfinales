using System;
using System.Threading.Tasks;

namespace PoGroove.Desktop.Services
{
    public class NotificationService : INotificationService
    {
        public event Action<string>? NotificationRaised;

        public void Show(string message)
        {
            try
            {
                NotificationRaised?.Invoke(message);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ [NotificationService] Error raising notification: {ex.Message}");
            }
        }
    }
}
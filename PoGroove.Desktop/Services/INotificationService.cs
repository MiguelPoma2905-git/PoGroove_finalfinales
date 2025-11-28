using System;

namespace PoGroove.Desktop.Services
{
    public interface INotificationService
    {
        event Action<string>? NotificationRaised;
        void Show(string message);
    }
}
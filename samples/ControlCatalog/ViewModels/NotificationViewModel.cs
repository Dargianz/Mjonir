using Mjonir.Controls.Notifications;
using MiniMvvm;

namespace ControlCatalog.ViewModels
{
    public class NotificationViewModel
    {
        public WindowNotificationManager? NotificationManager { get; set; }
        private int MaxNotificationType = (int)NotificationType.Error + 1;
        private int CurrentNotificationType = 0;

        public NotificationViewModel()
        {
            ShowCustomManagedNotificationCommand = MiniCommand.Create(() =>
            {
                NotificationManager?.Show(new NotificationViewModel() { Title = "Hey There!", Message = "Did you know that Mjonir now supports Custom In-Window Notifications?" , NotificationManager = NotificationManager}, NotificationType.Warning);
            });

            ShowManagedNotificationCommand = MiniCommand.Create(() =>
            {
                var notificationType = (NotificationType)CurrentNotificationType;
                CurrentNotificationType = (++CurrentNotificationType) % MaxNotificationType;
                NotificationManager?.Show(new Mjonir.Controls.Notifications.Notification("Welcome", "Mjonir now supports Notifications.", notificationType));
            });

            YesCommand = MiniCommand.Create(() =>
            {
                NotificationManager?.Show(new Mjonir.Controls.Notifications.Notification("Mjonir Notifications", "Start adding notifications to your app today."));
            });

            NoCommand = MiniCommand.Create(() =>
            {
                NotificationManager?.Show(new Mjonir.Controls.Notifications.Notification("Mjonir Notifications", "Start adding notifications to your app today. To find out more visit..."));
            });
        }

        public string? Title { get; set; }
        public string? Message { get; set; }

        public MiniCommand YesCommand { get; }

        public MiniCommand NoCommand { get; }

        public MiniCommand ShowCustomManagedNotificationCommand { get; }

        public MiniCommand ShowManagedNotificationCommand { get; }
    }
}

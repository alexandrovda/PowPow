using System;
using System.Threading;
using System.Threading.Tasks;
using Autofac;
using log4net;
using PowAlertTelegramBot.DI;
using PowAlertTelegramBot.Services;

namespace PowAlertTelegramBot
{
    class Program
    {
        static void Main(string[] args)
        {
            var container = ContainerFactory.ConfigureContainer();
            var log = container.Resolve<ILog>();
            
            var messageService = container.Resolve<MessageService>();
            messageService.StartHandlingMessages();

            var notificationService = container.Resolve<NotificationService>();
            Task.Run(() => NotificationLoop(notificationService, log, CancellationToken.None));
            
            Thread.Sleep(Timeout.Infinite);
        }

        private static async Task NotificationLoop(NotificationService notificationService,ILog log, CancellationToken cancellationToken)
        {
            while (true)
            {
                log.Info("Notification loop iteration running");
                try
                {
                    await notificationService.NotifyUsers(cancellationToken);
                }
                catch (Exception e)
                {
                    log.Error(e);
                }

                await Task.Delay(TimeSpan.FromHours(1), cancellationToken);
            }
        }
    }
}
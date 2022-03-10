using System;
using System.Threading;
using System.Threading.Tasks;
using Autofac;
using Infrastructure;
using log4net;
using PowAlertTelegramBot.DI;
using PowAlertTelegramBot.Handlers;
using PowAlertTelegramBot.Services;
using Telegram.Bot;
using Telegram.Bot.Extensions.Polling;
using Telegram.Bot.Types.Enums;

namespace PowAlertTelegramBot
{
    class Program
    {
        static void Main(string[] args)
        {
            var container = ContainerFactory.ConfigureContainer();
            var log = container.Resolve<ILog>();
            
            log.Info("Starting Telegram bot!");

            var secrets = container.Resolve<Secrets>();
            var bot = container.Resolve<ITelegramBotClient>();
            var receiverOptions = new ReceiverOptions { AllowedUpdates = new[] { UpdateType.Message } };
            var updateHandler = container.Resolve<UpdateHandler>();
            var errorHandler = container.Resolve<ErrorHandler>();
            
            bot.StartReceiving(updateHandler.HandleUpdate, errorHandler.HandleError, receiverOptions);

            var notificationService = container.Resolve<NotificationService>();
            Task.Run(() => NotificationLoop(notificationService, log, CancellationToken.None));
            
            log.Info("Bot is running!");
            Thread.Sleep(Timeout.Infinite);
        }

        private static async Task NotificationLoop(NotificationService notificationService,ILog log, CancellationToken cancellationToken)
        {
            while (true)
            {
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
using System.Threading;
using Autofac;
using Infrastructure;
using log4net;
using PowAlertTelegramBot.DI;
using PowAlertTelegramBot.Handlers;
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
            var bot = new TelegramBotClient(secrets.Telegram.Token);
            var receiverOptions = new ReceiverOptions { AllowedUpdates = new[] { UpdateType.Message } };
            var updateHandler = container.Resolve<UpdateHandler>();
            var errorHandler = container.Resolve<ErrorHandler>();
            
            bot.StartReceiving(updateHandler.HandleUpdate, errorHandler.HandleError, receiverOptions);
            
            log.Info("Bot is running!");
            Thread.Sleep(Timeout.Infinite);
        }
    }
}
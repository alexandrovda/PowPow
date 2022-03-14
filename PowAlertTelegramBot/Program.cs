using System.Threading;
using System.Threading.Tasks;
using Autofac;
using PowAlertTelegramBot.DI;
using PowAlertTelegramBot.Services;

namespace PowAlertTelegramBot
{
    class Program
    {
        static async Task Main(string[] args)
        {
            var container = ContainerFactory.ConfigureContainer();
            
            var powderBotService = container.Resolve<PowderBotService>();
            powderBotService.StartHandlingMessages();
            powderBotService.StartSendingNotifications();
            
            await Task.Delay(Timeout.Infinite);
        }
    }
}
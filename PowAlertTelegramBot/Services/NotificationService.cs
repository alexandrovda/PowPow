using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Core.Domain;
using log4net;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace PowAlertTelegramBot.Services
{
    public class NotificationService
    {
        private const int NotificationHour = 10;
        private readonly UserManager _userManager;
        private readonly ITelegramBotClient _botClient;
        private readonly IPowderDayMessageProvider _powderDayMessageProvider;
        private readonly ILog _log;

        public NotificationService(UserManager userManager, ITelegramBotClient botClient, IPowderDayMessageProvider powderDayMessageProvider, ILog log)
        {
            _userManager = userManager;
            _botClient = botClient;
            _powderDayMessageProvider = powderDayMessageProvider;
            _log = log;
        }

        public async Task NotifyUsers(CancellationToken cancellationToken)
        {
            var usersToNotify = await _userManager.GetUsersToNotify();
            _log.Info($"Users count to notify [{usersToNotify.Count}]");
            if(!usersToNotify.Any())
                return;

            var message = await _powderDayMessageProvider.GetPowderDaysMessage();
            message += "\r\nОтписаться от рассылки: " + TelegramCommands.Unsubscribe; 
            foreach (var user in usersToNotify)
            {
                await _botClient.SendTextMessageAsync(new ChatId(user.TelegramId), message, ParseMode.MarkdownV2,
                    cancellationToken: cancellationToken);//todo chatId or userName

                await _userManager.UpdateUserNextPowderDayNotification(user, DateTime.UtcNow, NotificationHour);
                
                _log.Info($"User [{user.TelegramId}/({user.FirstName}_{user.LastName})] notified");
                await Task.Delay(TimeSpan.FromSeconds(30), cancellationToken);
            }
        }
    }
}
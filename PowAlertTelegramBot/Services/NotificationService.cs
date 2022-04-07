using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Core.Domain;
using Infrastructure;
using log4net;

namespace PowAlertTelegramBot.Services
{
    public class NotificationService
    {
        private const int NotificationHour = 10;
        private const string Unsubscribe = "\r\nОтписаться от рассылки: " + TelegramCommands.Unsubscribe;
        private readonly UserManager _userManager;
        private readonly MessageService _messageService;
        private readonly IPowderDayMessageProvider _powderDayMessageProvider;
        private readonly Settings _settings;
        private readonly ILog _log;

        public NotificationService(UserManager userManager, MessageService messageService, IPowderDayMessageProvider powderDayMessageProvider, ILog log, Settings settings)
        {
            _userManager = userManager;
            _messageService = messageService;
            _powderDayMessageProvider = powderDayMessageProvider;
            _log = log;
            _settings = settings;
        }

        public async Task NotifyUsers(CancellationToken cancellationToken)
        {
            var usersToNotify = await _userManager.GetUsersToNotify();
            //_log.Info($"Users count to notify [{usersToNotify.Count}]");
            if(!usersToNotify.Any())
                return;

            var message = await _powderDayMessageProvider.GetPowderDaysMessage(_settings.Snow.DesiredSnowCm);

            foreach (var user in usersToNotify)
            {
                if (!string.IsNullOrEmpty(message))
                {
                    await _messageService.SendTextMessage(message + Unsubscribe, user.TelegramId, cancellationToken); //todo chatId or userName
                    _log.Info($"User [{user.TelegramId}/({user.UserName}_{user.FirstName}_{user.LastName})] notified");
                }

                await _userManager.UpdateUserNextPowderDayNotification(user, DateTime.UtcNow, NotificationHour); //todo do not update if there is no forecast data
                
                await Task.Delay(TimeSpan.FromSeconds(10), cancellationToken);
            }
        }
    }
}
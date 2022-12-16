using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Core.Storage;
using log4net;
using Telegram.Bot.Types;
using User = Core.Domain.User;

namespace PowAlertTelegramBot.Services
{
    public class UserManager
    {
        private readonly MongoStorage<User> _userStorage;
        private readonly ILog _log;

        public UserManager(MongoStorage<User> userStorage, ILog log)
        {
            _userStorage = userStorage;
            _log = log;
        }

        public Task<List<User>> GetUsersToNotify()
        {
            return _userStorage.GetItems(user => user.Subscribed
                                                 && (!user.NextPowderDayNotificationUTC.HasValue
                                                     || user.NextPowderDayNotificationUTC.Value <= DateTime.UtcNow));
        }

        public Task UpdateUserNextPowderDayNotification(User user, DateTime dateUtc, int notificationHour)
        {
            user.NextPowderDayNotificationUTC = dateUtc.Date.AddDays(1).AddHours(notificationHour).AddHours(-user.TimeZone);
            return _userStorage.UpdateItem(user);
        }

        public async Task<Response> SetUserSubscription(Chat chat, bool subscribe)
        {
            var successMessage = subscribe
                ? "Подписали на рассылку прогноза ❄️❄️❄️"
                : "Отписали от рассылки прогноза ❄️❄️❄";
            
            var users = await _userStorage.GetItems(user => user.TelegramId == chat.Id);
            var user = users.SingleOrDefault();

            if (user is null)
            {
                await _userStorage.AddItem(new User
                {
                    TelegramId = chat.Id,
                    UserName = chat.Username,
                    FirstName = chat.FirstName,
                    LastName = chat.LastName,
                    Subscribed = subscribe,
                    TimeZone = 5 //todo ask user for timezone
                });
            }
            else
            {
                if (user.Subscribed == subscribe)
                {
                    return new Response {Message = successMessage};
                }

                user.Subscribed = subscribe;
                await _userStorage.UpdateItem(user);
            }

            _log.Info($"User [{chat.Id}:{chat.Username}_{chat.FirstName}_{chat.LastName}] subscription changed to [{subscribe}]"); //todo move to infra code
            
            return new Response {Message = successMessage};
        }

        public async Task AddUser(Chat chat)
        {
            var users = await _userStorage.GetItems(user => user.TelegramId == chat.Id);
            var user = users.SingleOrDefault();

            if (user is null)
            {
                await _userStorage.AddItem(new User
                {
                    TelegramId = chat.Id,
                    UserName = chat.Username,
                    FirstName = chat.FirstName,
                    LastName = chat.LastName,
                    Subscribed = false,
                    TimeZone = 5 //todo ask user for timezone
                });
                _log.Info($"User [{chat.Id}:{chat.Username}_{chat.FirstName}_{chat.LastName}] added"); 
            }
        }
    }
}
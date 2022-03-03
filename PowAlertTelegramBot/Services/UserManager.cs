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

        public async Task<string> SetUserSubscription(Chat chat, bool subscribe)
        {
            const string successMessage = "Подписали на рассылку прогноза ❄️❄️❄️";
            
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
                    Subscribed = subscribe
                });
            }
            else
            {
                if (user.Subscribed == subscribe)
                {
                    return successMessage;
                }

                user.Subscribed = subscribe;
                await _userStorage.UpdateItem(user);
            }

            _log.Info($"User [{chat.Id}] subscription changed to [{subscribe}]"); //todo move to infra code
            
            return successMessage;
        }
    }
}
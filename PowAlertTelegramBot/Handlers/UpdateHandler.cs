using System.Threading.Tasks;
using Core.Domain;
using log4net;
using PowAlertTelegramBot.Services;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace PowAlertTelegramBot.Handlers
{
    public class UpdateHandler
    {
        private readonly LocationDescriptionProvider _locationDescriptionProvider;
        private readonly IPowderDayMessageProvider _powderDayMessageProvider;
        private readonly ILog _log;
        private readonly UserManager _userManager;
        private const string HelpMessage = 
@"Привет! 

Этот бот создан, чтобы упростить жизнь простому любителю раскатать свежий снег.
Пользуясь им, можно не просматривать снова и снова погодные сайты для каждого из своих любимых спотов в ожидании снега.

Бот собирает прогнозы погоды для заданных мест. Текущий список можно посмотреть с помощью команды /locations

Команда /subscribe позволяет подписаться на уведомления о снегопадах. 
Если в течении следующих 14 дней где-то обещают выпадение более 7 см снега за день, то бот пришлет оповещение.

Команда /forecast покажет прогноз на 14 дней для всех локаций.

Команда /unsubscribe отпишет от рассылки.

Пока список мест ограничен Уральским регионом.

Для добавления новых локаций можно связаться с автором по email snailonfuji@yandex.ru
Также можно присылать свои замечания и пожелания.";

        public UpdateHandler(LocationDescriptionProvider locationDescriptionProvider, IPowderDayMessageProvider powderDayMessageProvider, ILog log, UserManager userManager)
        {
            _locationDescriptionProvider = locationDescriptionProvider;
            _powderDayMessageProvider = powderDayMessageProvider;
            _log = log;
            _userManager = userManager;
        }

        public async Task<string> HandleUpdate(Update update)
        {
            var chat = update.Message.Chat;
            await _userManager.AddUser(chat); //adding all users
            
            if (update.Type != UpdateType.Message || update.Message == null)
            {
                _log.Info($"Recieved update with type [{update.Type}]");
                return null;
            }

            var messageText = update.Message.Text;
            _log.Info(
                $"Recieved message with text [{messageText}] from [{chat.Id}:{chat.Username}_{chat.FirstName}_{chat.LastName}]");

            var response = messageText switch
            {
                TelegramCommands.Locations => await _locationDescriptionProvider.GetLocations(),
                TelegramCommands.Forecast => await _powderDayMessageProvider.GetPowderDaysMessage(1, true), //todo do not send notification if forecast was requested before
                TelegramCommands.Subscribe => await _userManager.SetUserSubscription(chat, true),
                TelegramCommands.Unsubscribe => await _userManager.SetUserSubscription(chat, false),
                TelegramCommands.Start => HelpMessage,
                TelegramCommands.Help => HelpMessage,
                _ => "Неизвестная команда. Используй /help, чтобы ознакомиться с командами."
            };

            return response;
        }
    }
}
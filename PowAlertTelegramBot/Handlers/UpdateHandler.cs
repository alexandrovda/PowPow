using System;
using System.Linq;
using System.Threading.Tasks;
using Core.Domain;
using Infrastructure;
using JetBrains.Annotations;
using log4net;
using Newtonsoft.Json;
using PowAlertTelegramBot.Providers;
using PowAlertTelegramBot.Services;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

namespace PowAlertTelegramBot.Handlers
{
    public class UpdateHandler
    {
        private readonly LocationDescriptionProvider _locationDescriptionProvider;
        private readonly IPowderDayMessageProvider _powderDayMessageProvider;
        private readonly ILog _log;
        private readonly UserManager _userManager;
        private readonly ForecastSiteLinkProvider _forecastSiteLinkProvider;
        private readonly Settings _settings;

        private const string HelpMessage = 
@"Привет! 

Этот бот создан, чтобы упростить жизнь простому любителю раскатать свежий снег.
Пользуясь им, можно не просматривать снова и снова погодные сайты для каждого из своих любимых спотов в ожидании снега.

Бот собирает прогнозы погоды для заданных мест. Текущий список можно посмотреть с помощью команды /locations

Команда /subscribe позволяет подписаться на уведомления о снегопадах. 
Если в течении следующих 14 дней где-то обещают выпадение более 7 см снега за день, то бот пришлет оповещение.

Команда /forecast покажет прогноз для всех локаций.

Команда /unsubscribe отпишет от рассылки.

Пока список мест ограничен Уральским регионом.

Для добавления новых локаций можно связаться с автором по email snailonfuji@yandex.ru
Также можно присылать свои замечания и пожелания.";

        public UpdateHandler(LocationDescriptionProvider locationDescriptionProvider, IPowderDayMessageProvider powderDayMessageProvider, ILog log, UserManager userManager, ForecastSiteLinkProvider forecastSiteLinkProvider, Settings settings)
        {
            _locationDescriptionProvider = locationDescriptionProvider;
            _powderDayMessageProvider = powderDayMessageProvider;
            _log = log;
            _userManager = userManager;
            _forecastSiteLinkProvider = forecastSiteLinkProvider;
            _settings = settings;
        }

        public async Task<Response[]> HandleUpdate([NotNull]Update update)
        {
            switch (update.Type)
            {
                case UpdateType.Message:
                {
                    var chat = update.Message.Chat;
                    await _userManager.AddUser(chat); //adding all users

                    if (update.Message == null)
                    {
                        _log.Info($"Recieved update type [{UpdateType.Message}] with empty message");
                        return null;
                    }

                    var messageText = update.Message.Text;
                    _log.Info(
                        $"Recieved message with text [{messageText}] from [{chat.Id}:{chat.Username}|{chat.FirstName}|{chat.LastName}]");

                    var responses = messageText switch
                    {
                        TelegramCommands.Locations => new [] {await _locationDescriptionProvider.GetLocations()},
                        TelegramCommands.Forecast => await _powderDayMessageProvider
                            .GetPowderDaysMessage(_settings.Snow.DesiredSnowCm, true), //todo do not send notification if forecast was requested before
                        TelegramCommands.Subscribe => new [] {await _userManager.SetUserSubscription(chat, true)},
                        TelegramCommands.Unsubscribe => new [] {await _userManager.SetUserSubscription(chat, false)},
                        TelegramCommands.Start => new [] {new Response {Message = HelpMessage}},
                        TelegramCommands.Help => new [] {new Response {Message = HelpMessage}},
                        _ => new [] {new Response
                            {Message = "Неизвестная команда. Используй /help, чтобы ознакомиться с командами."}}
                    };

                    return responses;
                }
                case UpdateType.CallbackQuery:
                {
                    var chat = update.CallbackQuery.Message.Chat;
                    _log.Info(
                        $"Recieved message with CallbackData [{update.CallbackQuery.Data}] from [{chat.Id}:{chat.Username}|{chat.FirstName}|{chat.LastName}]");

                    if (update.CallbackQuery.Data == "#")
                        return null;
                    var data = JsonConvert.DeserializeObject<CallbackData>(update.CallbackQuery.Data);
                    switch (data.CallbackRoute)
                    {
                        case CallbackRoute.GetLocationStuff:
                        {
                            var locationId = data.EntityId;
                            var location = await _locationDescriptionProvider.GetLocationLinkWithName(locationId);
                            var map = InlineKeyboardButton.WithUrl("🗺️Карта", location.url);

                            var forecastButtons = (await _forecastSiteLinkProvider.GetLinks(locationId))
                                .Select(l => InlineKeyboardButton.WithUrl(l.name, l.url));

                            var forecastHistoryButton = new InlineKeyboardButton("📈История прогнозов")
                            {
                                CallbackData = JsonConvert.SerializeObject(new CallbackData
                                    {CallbackRoute = CallbackRoute.GetLocationForecastHistory, EntityId = locationId})
                            };
                            return new [] {new Response{Message = $"🏔{location.name}🏔", Keyboard = new InlineKeyboardMarkup(new []
                            {
                                new[] {map}, 
                                forecastButtons.ToArray(),
                                new [] {forecastHistoryButton}
                            })}};
                        }
                        case CallbackRoute.GetLocationForecastHistory:
                            return new [] {await _powderDayMessageProvider.GetLocationForecastsHistory(data.EntityId, _settings.Snow.DesiredSnowCm, 5)};
                        default:
                            throw new ArgumentOutOfRangeException();
                    }
                }
                default:
                    return null;
            }
        }
    }
}
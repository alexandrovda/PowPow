using System;
using System.Linq;
using System.Threading.Tasks;
using Core.Domain;
using Core.Storage;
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
        private readonly MongoStorage<Core.Domain.Location> _locationStorage;

        private const string HelpMessage = 
@"Привет! 

Этот бот создан, чтобы упростить жизнь простому любителю раскатать свежий снег.
Пользуясь им, можно не просматривать снова и снова погодные сайты для каждого из своих любимых спотов в ожидании снега.

Бот собирает прогнозы погоды для заданных мест. Текущий список можно посмотреть с помощью команды /locations

Команда /forecast покажет прогноз для локаций, где ожидается снег.

Команда /subscribe позволяет подписаться на уведомления о снегопадах. 
Если в течении следующих 10 дней где-то обещают выпадение более 7 см снега за день, то бот пришлет оповещение.

Команда /unsubscribe отпишет от рассылки.

Пока список мест ограничен Уральским регионом.

Для добавления новых локаций можно связаться с автором по email snailonfuji@yandex.ru
Также можно присылать свои замечания и пожелания.";

        public UpdateHandler(LocationDescriptionProvider locationDescriptionProvider, IPowderDayMessageProvider powderDayMessageProvider, ILog log, UserManager userManager, ForecastSiteLinkProvider forecastSiteLinkProvider, Settings settings, MongoStorage<Core.Domain.Location> locationStorage)
        {
            _locationDescriptionProvider = locationDescriptionProvider;
            _powderDayMessageProvider = powderDayMessageProvider;
            _log = log;
            _userManager = userManager;
            _forecastSiteLinkProvider = forecastSiteLinkProvider;
            _settings = settings;
            _locationStorage = locationStorage;
        }

        public async Task<IResponse> HandleUpdate([NotNull]Update update)
        {
            switch (update.Type)
            {
                case UpdateType.Message:
                {
                    var chat = update.Message!.Chat;
                    var user = await _userManager.GetOrAddUser(chat); //adding all users

                    if (update.Message == null)
                    {
                        _log.Info($"Recieved update type [{UpdateType.Message}] with empty message");
                        return null;
                    }

                    var messageText = update.Message.Text;
                    _log.Info(
                        $"Recieved message with text [{messageText}] from [{chat.Id}:{chat.Username}|{chat.FirstName}|{chat.LastName}]");

                    var response = messageText switch
                    {
                        TelegramCommands.Locations => await _locationDescriptionProvider.GetLocations(chat.Id),
                        TelegramCommands.Forecast => await _powderDayMessageProvider
                            .GetPowderDaysMessage(_settings.Snow!.DesiredSnowCm, user.FavoriteLocationIds, true), //todo do not send notification if forecast was requested before
                        TelegramCommands.Subscribe => await _userManager.SetUserSubscription(chat, true),
                        TelegramCommands.Unsubscribe => await _userManager.SetUserSubscription(chat, false),
                        TelegramCommands.Start => new TextResponse {Message = HelpMessage},
                        TelegramCommands.Help => new TextResponse {Message = HelpMessage},
                        _ => new TextResponse {Message = "Неизвестная команда. Используй /help, чтобы ознакомиться с командами."}
                    };

                    return response;
                }
                case UpdateType.CallbackQuery:
                {
                    var chat = update.CallbackQuery!.Message!.Chat;
                    _log.Info(
                        $"Recieved message with CallbackData [{update.CallbackQuery.Data}] from [{chat.Id}:{chat.Username}|{chat.FirstName}|{chat.LastName}]");

                    if (update.CallbackQuery.Data == "#")
                        return null;
                    var data = JsonConvert.DeserializeObject<CallbackData>(update.CallbackQuery.Data!);
                    switch (data!.R)
                    {
                        case CallbackRoute.GetLocationStuff:
                        {
                            var locationId = data.Id;
                            var location = await _locationStorage.GetItem(locationId);
                            var loc = await _locationDescriptionProvider.GetLocationLinkWithName(locationId);
                            var map = InlineKeyboardButton.WithUrl("🗺️ Карта", loc.url);
                            var windy = InlineKeyboardButton.WithUrl("❄ Windy (глубина снега)",
                                location.GetWindyLink());

                            var forecastButtons = (await _forecastSiteLinkProvider.GetLinks(locationId))
                                .Select(l => InlineKeyboardButton.WithUrl(l.name, l.url));
                            
                            var webcamButtons = location.WebcamLinks
                                ?.Select(l => InlineKeyboardButton.WithUrl("Web cams", l.Link));

                            var forecastHistoryButton = new InlineKeyboardButton("📈 Прогноз")
                            {
                                CallbackData = JsonConvert.SerializeObject(new CallbackData
                                    {R = CallbackRoute.GetLocationForecast, Id = locationId})
                            };
                            
                            var locationSnowFallHistoryButton = new InlineKeyboardButton("📈 История")
                            {
                                CallbackData = JsonConvert.SerializeObject(new CallbackData
                                    {R = CallbackRoute.GetLocationSnowFallHistory, Id = locationId})
                            };
                            
                            return new TextResponse
                            {
                                Message = $"🏔{loc.name}🏔", Keyboard = new InlineKeyboardMarkup(new[]
                                {
                                    new[] {map, windy},
                                    forecastButtons.ToArray(),
                                    webcamButtons?.ToArray(),
                                    new[] {forecastHistoryButton},
                                    new[] {locationSnowFallHistoryButton}
                                }
                                    .Where(r => r != null)
                                    .ToArray())
                            };
                        }
                        case CallbackRoute.GetLocationForecast:
                            return await _powderDayMessageProvider.GetLocationForecast(data.Id);
                        case CallbackRoute.GetLocationDateForecastHistory:
                            return await _powderDayMessageProvider.GetLocationForecastsHistory(data.Id, data.DT!.Value, 5);
                        case CallbackRoute.FlipLocationFavorite:
                        {
                            await _userManager.FlipUserFavoriteLocation(chat.Id, data.Id);
                            return await _locationDescriptionProvider.GetLocations(chat.Id);
                        }
                        case CallbackRoute.GetLocationSnowFallHistory:
                            return await _powderDayMessageProvider.GetLocationSnowFallHistory(data.Id);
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
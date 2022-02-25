using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Domain.Domain;
using Domain.Storage;
using Infrastructure;
using log4net;
using Telegram.Bot;
using Telegram.Bot.Extensions.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Location = Domain.Domain.Location;

namespace PowAlertTelegramBot
{
    class Program
    {
        private static readonly ILog Log = LogManager.GetLogger("PowAlertTelegramBot");
        private static MongoWeatherStorage _weatherStorage;
        private const double DesiredSnowCm = 5.0;

        static void Main(string[] args)
        {
            Log.Info("Starting Telegram bot!");

            var secrets = SettingsProvider.GetSecrets();
            var settings = SettingsProvider.GetSettings();
            var bot = new TelegramBotClient(secrets.Telegram.Token);
            
            _weatherStorage = new MongoWeatherStorage(secrets.Mongo.ConnectionString, settings.Mongo.DataBaseName);

            var receiverOptions = new ReceiverOptions { AllowedUpdates = new[] { UpdateType.Message } };
            bot.StartReceiving(UpdateHandler, ErrorHandler, receiverOptions);
            
            Log.Info("Bot is running!");
            Thread.Sleep(Timeout.Infinite);
        }

        private static Task ErrorHandler(ITelegramBotClient telegramBotClient, Exception exception, CancellationToken cancellationToken)
        {
            Log.Error(exception);
            return Task.CompletedTask;
        }

        private static async Task<Message> UpdateHandler(ITelegramBotClient client, Update update, CancellationToken cancellationToken)
        {
            string response = null;
            try
            {
                if (update.Type != UpdateType.Message || update.Message == null)
                {
                    Log.Info($"Recived update with type [{update.Type}]");
                    return null;
                }

                var messageText = update.Message.Text;
                Log.Info($"Recived message with text [{messageText}] from [{update.Message.Chat.Id}:{update.Message.Chat.Username}]");

                response = messageText switch
                {
                    "/locations" => await GetLocations(),
                    "/forecast" => await GetPowderDaysMessage(),
                    _ => "Используй /locations или /forecast"
                };

                //Characters '_', '*', '[', ']', '(', ')', '~', '`', '>', '#', '+', '-', '=', '|', '{', '}', '.', '!' are reserved and must be escaped with the preceding '\'
                if (string.IsNullOrEmpty(response))
                {
                    response = "Пока снега не обещают, ждем..";
                }
            }
            catch (Exception e)
            {
                Log.Error(e);
                response = "Произошла внутренняя ошибка. Будем разбираться =\\)";//todo
            }
            response = response.Replace(".", "\\.")
                .Replace("#", "\\#")
                .Replace("-", "\\-")
                //.Replace("(", "\\(")
                //.Replace(")", "\\)")
                .Replace("=", "\\=");//todo
            return await client.SendTextMessageAsync(update.Message.Chat.Id, response,  ParseMode.MarkdownV2, cancellationToken: cancellationToken);
            
        }

        private static async Task<string> GetLocations()
        {
            var locations = await _weatherStorage.GetLocations();
            var message = string.Join("\r\n",
                locations
                    .OrderBy(location => location.Name)
                    .Select(GetLocationNameWithLink));
            return message;
        }

        private static string GetLocationNameWithLink(Location location)
        {
            return $"🏔[{location.Name}](https://opentopomap.org/#map=14/{location.Latitude.ToString(CultureInfo.InvariantCulture)}/{location.Longitude.ToString(CultureInfo.InvariantCulture)})";
        }

        private static async Task<string> GetPowderDaysMessage()
        {
            var obtainedAt = DateTime.Now.Date.AddDays(0);
            var forecasts = await _weatherStorage.GetForecasts(obtainedAt);
            Log.Info($"At [{obtainedAt}] we had [{forecasts.Count}] forecasts");
            if (forecasts.Count == 0)
            {
                return "Сегодня прогноз еще не получили, попробуй позже..";
            }
            var powderDays = FindPowderDays(forecasts);
            var message = string.Join("\r\n",
                powderDays
                    .Select(pd => $"`[{pd.powderDay.date:d}]` подсыплет `[{pd.powderDay.snow}]` см в {GetLocationNameWithLink(pd.location)}"));
            return message;
        }

        private static IEnumerable<(Location location, (DateTime date, double? snow) powderDay)> FindPowderDays(IEnumerable<Forecast> forecasts)
        {
            return forecasts
                .SelectMany(forecast => forecast.Periods.Select(period => (forecast.Location, period)))
                .Where(locationWithPeriod => locationWithPeriod.period.SnowCM >= DesiredSnowCm)
                .OrderBy(locationWithPeriod => locationWithPeriod.period.Date)
                .Select(locationWithPeriod => (locationWithPeriod.Location,
                    (locationWithPeriod.period.Date, locationWithPeriod.period.SnowCM)));
        }
    }
}
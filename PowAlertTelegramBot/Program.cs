using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Domain.Domain;
using Domain.Storage;
using Infrastructure;
using Telegram.Bot;
using Telegram.Bot.Extensions.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace PowAlertTelegramBot
{
    class Program
    {
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger("PowAlertTelegramBot");
        private static MongoWeatherStorage _weatherStorage;
        private const double DesiredSnowCm = 5.0;

        static void Main(string[] args)
        {
            Log.Info("Starting Telegram bot!");

            var secrets = SettingsProvider.GetSecrets();
            var settings = SettingsProvider.GetSettings();
            var bot = new TelegramBotClient(secrets.Telegram.Token);
            
            _weatherStorage = new MongoWeatherStorage(secrets.Mongo.ConnectionString, settings.Mongo.DataBaseName);

            async Task<Message> UpdateHandler(ITelegramBotClient client, Update update, CancellationToken cancellationToken)
            {
                if (update.Type != UpdateType.Message || update.Message == null)
                    return null;
                Log.Info(
                    $"Recived message with text [{update.Message.Text}] from [{update.Message.Chat.Id}:{update.Message.Chat.Username}]");
                
                var obtainedAt = DateTime.Now.Date.AddDays(0);
                var forecasts = await _weatherStorage.GetForecasts(obtainedAt);
                Log.Info($"At [{obtainedAt}]UTC we had [{forecasts.Count}] forecasts");

                var powderDays = FindPowderDays(forecasts);
                var message = string.Join("\r\n",
                    powderDays.Select((pd) =>
                        $"For [{pd.locationName}] found PowderDay at [{pd.powderDay.date}] with [{pd.powderDay.snow}] cm of snow"));
                
                return await client.SendTextMessageAsync(update.Message.Chat.Id, message,
                    cancellationToken: cancellationToken);
            }
            
            Task ErrorHandler(ITelegramBotClient telegramBotClient, Exception exception,
                CancellationToken cancellationToken)
            {
                Log.Error(exception);
                return Task.CompletedTask;
            }
            
            var receiverOptions = new ReceiverOptions { AllowedUpdates = new[] { UpdateType.Message } };
            bot.StartReceiving(UpdateHandler, ErrorHandler, receiverOptions);
            
            Log.Info("Bot is running!");
            Thread.Sleep(Timeout.Infinite);
        }

        private static (string locationName, (DateTime date, double? snow) powderDay)[] FindPowderDays(IEnumerable<Forecast> forecasts)
        {
            return forecasts
                .Select(forecast =>
                    (locationName: forecast.Location.Name,
                        powderDays: forecast.Periods
                            .Where(period => period.SnowCM >= DesiredSnowCm)
                            .Select(period => (date: period.Date, snow: period.SnowCM))
                            .OrderBy(powderDay => powderDay.date)
                            .ToArray()
                    ))
                .SelectMany(powderDaysForLocation => powderDaysForLocation.powderDays.Select(powderDay =>
                    (locationName: powderDaysForLocation.locationName, powderDay: powderDay)))
                .ToArray();
        }
    }
}
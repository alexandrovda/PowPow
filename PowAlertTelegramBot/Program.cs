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
using PowAlertTelegramBot.Services;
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
        private static IPowderDayMessageProvider _powderDayMessageProvider;
        
        static void Main(string[] args)
        {
            Log.Info("Starting Telegram bot!");

            var settingsProvider = new SettingsProvider("settings.json", "secrets.json");
            var settings = settingsProvider.GetSettings();
            var secrets = settingsProvider.GetSecrets();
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
            string response;
            try
            {
                if (update.Type != UpdateType.Message || update.Message == null)
                {
                    Log.Info($"Recieved update with type [{update.Type}]");
                    return null;
                }

                var messageText = update.Message.Text;
                Log.Info($"Recieved message with text [{messageText}] from [{update.Message.Chat.Id}:{update.Message.Chat.Username}]");

                response = messageText switch
                {
                    "/locations" => await GetLocations(),
                    "/forecast" => await _powderDayMessageProvider.GetPowderDaysMessage(),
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
    }
}
using System;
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

        public UpdateHandler(LocationDescriptionProvider locationDescriptionProvider, IPowderDayMessageProvider powderDayMessageProvider, ILog log, UserManager userManager)
        {
            _locationDescriptionProvider = locationDescriptionProvider;
            _powderDayMessageProvider = powderDayMessageProvider;
            _log = log;
            _userManager = userManager;
        }

        public async Task<string> HandleUpdate(Update update)
        {
            string response;
            try
            {
                if (update.Type != UpdateType.Message || update.Message == null)
                {
                    _log.Info($"Recieved update with type [{update.Type}]");
                    return null;
                }

                var messageText = update.Message.Text;
                _log.Info($"Recieved message with text [{messageText}] from [{update.Message.Chat.Id}:{update.Message.Chat.Username}]");

                response = messageText switch
                {
                    TelegramCommands.Locations => await _locationDescriptionProvider.GetLocations(),
                    TelegramCommands.Forecast => await _powderDayMessageProvider.GetPowderDaysMessage(1),//todo do not send notification if forecast was requested before
                    TelegramCommands.Subscribe => await _userManager.SetUserSubscription(update.Message.Chat, true),
                    TelegramCommands.Unsubscribe => await _userManager.SetUserSubscription(update.Message.Chat, false),
                    TelegramCommands.Help => "Поддерживаемые команды: /locations, /forecast, /subscribe, /unsubscribe",
                    _ => ""//"Неизвестная команда. Используй /help, чтобы ознакомиться с командами."
                };

                if (string.IsNullOrEmpty(response))
                {
                    _log.Error("Hmmm, empty message to responde");
                    return null;
                }
            }
            catch (Exception e)
            {
                _log.Error(e);
                response = "Произошла внутренняя ошибка. Будем разбираться =\\)"; //todo send message to tg chat with errors to debug
                //todo special symbols
            }

            return response;
        }
    }
}
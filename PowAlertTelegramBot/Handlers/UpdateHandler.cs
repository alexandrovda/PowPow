using System;
using System.Threading;
using System.Threading.Tasks;
using log4net;
using PowAlertTelegramBot.Services;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace PowAlertTelegramBot.Handlers
{
    class UpdateHandler
    {
        private readonly LocationDescriptionProvider _locationDescriptionProvider;
        private readonly IPowderDayMessageProvider _powderDayMessageProvider;
        private readonly ILog _log;
        private UserManager _userManager;

        public UpdateHandler(LocationDescriptionProvider locationDescriptionProvider, IPowderDayMessageProvider powderDayMessageProvider, ILog log, UserManager userManager)
        {
            _locationDescriptionProvider = locationDescriptionProvider;
            _powderDayMessageProvider = powderDayMessageProvider;
            _log = log;
            _userManager = userManager;
        }

        public async Task<Message> HandleUpdate(ITelegramBotClient client, Update update, CancellationToken cancellationToken)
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
                    "/locations" => await _locationDescriptionProvider.GetLocations(),
                    "/forecast" => await _powderDayMessageProvider.GetPowderDaysMessage(),
                    "/subscribe" => await _userManager.SetUserSubscription(update.Message.Chat, true),
                    "/unsubscribe" => await _userManager.SetUserSubscription(update.Message.Chat, false),
                    "/help" => "Поддерживаемые команды: /locations, /forecast, /subscribe, /unsubscribe",
                    _ => "Неизвестная команда. Используй /help, чтобы ознакомиться с командами."
                };

                //Characters '_', '*', '[', ']', '(', ')', '~', '`', '>', '#', '+', '-', '=', '|', '{', '}', '.', '!' are reserved and must be escaped with the preceding '\'
                if (string.IsNullOrEmpty(response))
                {
                    response = "Пока снега не обещают, но вы держитесь..";
                }
            }
            catch (Exception e)
            {
                _log.Error(e);
                response = "Произошла внутренняя ошибка. Будем разбираться =\\)"; //todo send message to tg chat with errors to debug
                //special symbols
            }
            response = response.Replace(".", "\\.")
                .Replace("#", "\\#")
                .Replace("-", "\\-")
                //.Replace("(", "\\(")
                //.Replace(")", "\\)")
                .Replace("=", "\\=");//todo
            return await client.SendTextMessageAsync(update.Message.Chat.Id, response,  ParseMode.MarkdownV2, cancellationToken: cancellationToken);
        }
    }
}
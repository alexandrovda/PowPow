using System;
using System.Threading;
using System.Threading.Tasks;
using log4net;
using PowAlertTelegramBot.Handlers;
using Telegram.Bot;
using Telegram.Bot.Extensions.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace PowAlertTelegramBot.Services
{
    public class MessageService
    {
        private readonly ITelegramBotClient _telegramBotClient;
        private readonly UpdateHandler _updateHandler;
        private readonly ErrorHandler _errorHandler;
        private readonly ILog _log;

        public MessageService(ITelegramBotClient telegramBotClient, UpdateHandler updateHandler, ErrorHandler errorHandler, ILog log)
        {
            _telegramBotClient = telegramBotClient;
            _updateHandler = updateHandler;
            _errorHandler = errorHandler;
            _log = log;
        }

        public void StartHandlingMessages()
        {
            _log.Info("Starting Telegram bot!");
            var receiverOptions = new ReceiverOptions { AllowedUpdates = new[] { UpdateType.Message } };
            _telegramBotClient.StartReceiving(HandleUpdate, _errorHandler.HandleError, receiverOptions);
            _log.Info("Bot is running!");

        }

        private async Task<Message> HandleUpdate(ITelegramBotClient client, Update update,
            CancellationToken cancellationToken)
        {
            var message = string.Empty;
            try
            {
                message = await _updateHandler.HandleUpdate(update);
            }
            catch (Exception e)
            {
                _log.Error(e);
                message = "Произошла внутренняя ошибка. Будем разбираться =\\)"; //todo send message to tg chat with errors to debug
                //todo special symbols
            }
            
            if (string.IsNullOrEmpty(message))
            {
                _log.Error("Hmmm, empty message to responde");
                return null;
            }

            return await SendTextMessage(message, update.Message.Chat.Id, cancellationToken);
        }

        public Task<Message> SendTextMessage(string message, long chatId, CancellationToken cancellationToken)
        {
            //Characters '_', '*', '[', ']', '(', ')', '~', '`', '>', '#', '+', '-', '=', '|', '{', '}', '.', '!' are reserved and must be escaped with the preceding '\'
            message = message.Replace(".", "\\.")
                .Replace("#", "\\#")
                .Replace("-", "\\-")
                //.Replace("(", "\\(")
                //.Replace(")", "\\)")
                .Replace("=", "\\=");//todo
            return _telegramBotClient.SendTextMessageAsync(chatId, message, ParseMode.MarkdownV2, cancellationToken: cancellationToken);
        }
    }

    public static class MessageProcessing
    {
        
    }
}
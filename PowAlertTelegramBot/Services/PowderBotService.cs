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
    public class PowderBotService
    {
        private const string ErrorMessage = "Произошла внутренняя ошибка. Будем разбираться =\\)";
        private readonly ITelegramBotClient _telegramBotClient;
        private readonly UpdateHandler _updateHandler;
        private readonly ErrorHandler _errorHandler;
        private readonly ILog _log;
        private readonly NotificationService _notificationService;
        private readonly MessageService _messageService;

        public PowderBotService(ITelegramBotClient telegramBotClient, UpdateHandler updateHandler,
            ErrorHandler errorHandler, NotificationService notificationService, ILog log, MessageService messageService)
        {
            _telegramBotClient = telegramBotClient;
            _updateHandler = updateHandler;
            _errorHandler = errorHandler;
            _log = log;
            _messageService = messageService;
            _notificationService = notificationService;
        }

        public void StartHandlingMessages()
        {
            _log.Info("Starting Telegram bot!");
            var receiverOptions = new ReceiverOptions { AllowedUpdates = new[] { UpdateType.Message, UpdateType.CallbackQuery } };
            _telegramBotClient.StartReceiving(HandleUpdate, _errorHandler.HandleError, receiverOptions);
            _log.Info("Bot is running!");

        }

        public void StartSendingNotifications()
        {
            Task.Run(() => NotificationLoop(_log, CancellationToken.None));
        }

        private async Task HandleUpdate(ITelegramBotClient client, Update update,
            CancellationToken cancellationToken)
        {
            var chatIdResult = TryGetChatId(update, out var chatId);
            if(!chatIdResult)
                return;

            try
            {
                var response = await _updateHandler.HandleUpdate(update);
                if(response == null)
                    return;
                switch (response)
                {
                    case TextResponse textResponse:
                        if (string.IsNullOrEmpty(textResponse.Message))
                        {
                            _log.Error("Hmmm, empty message to responde");
                            response = new TextResponse {Message = ErrorMessage};
                        }

                        await _messageService.SendTextMessage(textResponse, chatId, cancellationToken);
                        break;
                    case ImageResponse imageResponse:
                        await _messageService.SendImageMessage(imageResponse, chatId, cancellationToken);
                        break;
                }
                
            }
            catch (Exception e)
            {
                _log.Error(e);
                await _messageService.SendTextMessage(new TextResponse {Message = ErrorMessage}, chatId, cancellationToken);
            }
        }

        private bool TryGetChatId(Update update, out long chatId)
        {
            long? tmpChatId = update.Type switch
            {
                UpdateType.Message => update.Message!.Chat.Id,
                UpdateType.CallbackQuery => update.CallbackQuery!.Message!.Chat.Id,
                _ => null
            };
            if (tmpChatId != null)
            {
                chatId = tmpChatId.Value;
                return true;
            }

            _log.Error($"Unknown UpdateType [{update.Type}]");
            throw new ArgumentOutOfRangeException();
        }

        private async Task NotificationLoop(ILog log, CancellationToken cancellationToken)
        {
            while (true)
            {
                try
                {
                    await _notificationService.NotifyUsers(cancellationToken);
                }
                catch (Exception e)
                {
                    log.Error(e);
                }

                await Task.Delay(TimeSpan.FromMinutes(20), cancellationToken);
            }
            // ReSharper disable once FunctionNeverReturns
        }
    }
}
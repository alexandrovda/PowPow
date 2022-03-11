using System;
using System.Threading;
using System.Threading.Tasks;
using log4net;
using Telegram.Bot;

namespace PowAlertTelegramBot.Handlers
{
    public class ErrorHandler
    {
        private readonly ILog _log;

        public ErrorHandler(ILog log)
        {
            _log = log;
        }

        public Task HandleError(ITelegramBotClient telegramBotClient, Exception exception, CancellationToken cancellationToken)
        {
            _log.Error(exception);
            return Task.CompletedTask; //todo send message to user
        }
    }
}
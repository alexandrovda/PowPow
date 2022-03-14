using System.Threading;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace PowAlertTelegramBot.Services
{
    public class MessageService
    {
        private readonly ITelegramBotClient _telegramBotClient;
        private const int maxMessageLength = 4096;

        public MessageService(ITelegramBotClient telegramBotClient)
        {
            _telegramBotClient = telegramBotClient;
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
}
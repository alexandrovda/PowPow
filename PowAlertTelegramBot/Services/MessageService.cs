using System.Threading;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Types.Enums;

namespace PowAlertTelegramBot.Services
{
    public class MessageService
    {
        private readonly ITelegramBotClient _telegramBotClient;
        private static readonly ParseMode ParseMode = ParseMode.MarkdownV2;

        public MessageService(ITelegramBotClient telegramBotClient)
        {
            _telegramBotClient = telegramBotClient;
        }

        public async Task SendTextMessage(Response[] responses, long chatId, CancellationToken cancellationToken)
        {
            foreach (var response in responses)
            {
                var markdownMessage = EscapeMarkDown2ReservedSymbols(response.Message);
                
                await _telegramBotClient.SendTextMessageAsync(chatId,
                    markdownMessage,
                    ParseMode,
                    replyMarkup: response.Keyboard,
                    cancellationToken: cancellationToken);
            }
        }

        private static string EscapeMarkDown2ReservedSymbols(string message)
        {
            //Characters '_', '*', '[', ']', '(', ')', '~', '`', '>', '#', '+', '-', '=', '|', '{', '}', '.', '!' are reserved and must be escaped with the preceding '\'
            return message.Replace(".", "\\.")
                .Replace("#", "\\#")
                .Replace("-", "\\-")
                .Replace("!", "\\!")
                .Replace("|", "\\|")
                //.Replace("(", "\\(")
                //.Replace(")", "\\)")
                .Replace("=", "\\="); //todo
        }
    }
}
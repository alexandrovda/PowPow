using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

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

        public async Task SendTextMessage(TextResponse textResponse, long chatId, CancellationToken cancellationToken)
        {
            textResponse.Message = EscapeMarkDown2ReservedSymbols(textResponse.Message);

            var result = SplitByMaxKeyboardLength(textResponse).ToArray();
            foreach (var res in result)
            {
                await _telegramBotClient.SendTextMessageAsync(chatId,
                    res.Message,
                    ParseMode,
                    replyMarkup: res.Keyboard,
                    cancellationToken: cancellationToken);
            }
        }
        
        public async Task SendImageMessage(ImageResponse response, long chatId, CancellationToken cancellationToken)
        {
             await _telegramBotClient.SendPhotoAsync(chatId,
                    response.ImageUrl,
                    cancellationToken: cancellationToken);
        }
        
        private static IEnumerable<TextResponse> SplitByMaxKeyboardLength(TextResponse textResponse)
        {
            if (textResponse.Keyboard == null || textResponse.Keyboard.InlineKeyboard.Count() <= MaxKeyboardLength)
            {
                yield return textResponse;
                yield break;
            }

            for (var i = 0; i < textResponse.Keyboard.InlineKeyboard.Count(); i+=MaxKeyboardLength)
            {
                var text = i == 0 ? textResponse.Message : "\\.\\.\\.";
                yield return new TextResponse
                {
                    Message = text,
                    Keyboard = new InlineKeyboardMarkup(textResponse.Keyboard.InlineKeyboard.Skip(i).Take(MaxKeyboardLength))
                };
            }
        }

        private const int MaxKeyboardLength = 20;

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
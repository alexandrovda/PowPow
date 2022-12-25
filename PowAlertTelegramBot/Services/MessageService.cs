using System;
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

        public async Task SendTextMessage(Response response, long chatId, CancellationToken cancellationToken)
        {
            response.Message = EscapeMarkDown2ReservedSymbols(response.Message);

            var result = SplitByMaxKeyboardLength(response).ToArray();
            foreach (var res in result)
            {
                await _telegramBotClient.SendTextMessageAsync(chatId,
                    res.Message,
                    ParseMode,
                    replyMarkup: res.Keyboard,
                    cancellationToken: cancellationToken);
            }
        }
        
        private static IEnumerable<Response> SplitByMaxKeyboardLength(Response response)
        {
            if (response.Keyboard == null || response.Keyboard.InlineKeyboard.Count() <= MaxKeyboardLength)
            {
                yield return response;
                yield break;
            }

            for (var i = 0; i < response.Keyboard.InlineKeyboard.Count(); i+=MaxKeyboardLength)
            {
                var text = i == 0 ? response.Message : "\\.\\.\\.";
                yield return new Response
                {
                    Message = text,
                    Keyboard = new InlineKeyboardMarkup(response.Keyboard.InlineKeyboard.Skip(i).Take(MaxKeyboardLength))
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
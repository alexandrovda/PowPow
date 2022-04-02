using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Types.Enums;

namespace PowAlertTelegramBot.Services
{
    public class MessageService
    {
        private readonly ITelegramBotClient _telegramBotClient;
        private static readonly int MaxMessageLength = 4096;
        private static readonly ParseMode ParseMode = ParseMode.MarkdownV2;

        public MessageService(ITelegramBotClient telegramBotClient)
        {
            _telegramBotClient = telegramBotClient;
        }

        public async Task SendTextMessage(string message, long chatId, CancellationToken cancellationToken)
        {
            var markdownMessage = EscapeMarkDown2ReservedSymbols(message);
            var messageBlocks = SplitByMaxMessageLength(markdownMessage).ToList();
            
            foreach (var block in messageBlocks)
            {
                await _telegramBotClient.SendTextMessageAsync(chatId, block, ParseMode, cancellationToken: cancellationToken);
            }
        }
        
        private static IEnumerable<string> SplitByMaxMessageLength(string message)
        {
            if (string.IsNullOrEmpty(message) || message.Length <= MaxMessageLength)
            {
                yield return message;
                yield break;
            }

            int lastNewLine;
            for (var i = 0; i < message.Length; i+=lastNewLine)
            {
                var block = message.Substring(i, Math.Min(MaxMessageLength, message.Length - i));
                if (block.Length < MaxMessageLength)
                {
                    yield return block;
                    yield break;
                }
                lastNewLine = block.LastIndexOf(Environment.NewLine);
                if (lastNewLine == -1)
                {
                    yield return block;
                    yield break;
                }
                yield return block[..lastNewLine];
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
                .Replace("=", "\\=");//todo
        }
    }
}
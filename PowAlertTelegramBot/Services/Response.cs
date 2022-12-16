using Telegram.Bot.Types.ReplyMarkups;

namespace PowAlertTelegramBot.Services
{
    public class Response
    {
        public string Message;
        public InlineKeyboardMarkup Keyboard;
        public long? ChatId;
    }
}
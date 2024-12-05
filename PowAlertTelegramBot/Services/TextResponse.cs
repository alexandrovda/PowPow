using Telegram.Bot.Types.ReplyMarkups;

namespace PowAlertTelegramBot.Services
{
    public class TextResponse : IResponse
    {
        public string Message;
        public InlineKeyboardMarkup Keyboard;
    }
}
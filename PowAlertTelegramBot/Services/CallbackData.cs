using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using PowAlertTelegramBot.Handlers;

namespace PowAlertTelegramBot.Services
{
    public class CallbackData
    {
        public CallbackRoute R; //CallBackRoute
        public string Id;       //EntityId
        [JsonConverter(typeof(DateFormatConverter), "yyyy-MM-dd")]
        public DateTime? DT;    //DateTime
    }
    
    public class DateFormatConverter : IsoDateTimeConverter
    {
        public DateFormatConverter(string format)
        {
            DateTimeFormat = format;
        }
    }
}
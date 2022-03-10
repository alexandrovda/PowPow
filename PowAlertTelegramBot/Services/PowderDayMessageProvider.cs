using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Storage;
using Infrastructure;
using log4net;

namespace PowAlertTelegramBot.Services
{
    public interface IPowderDayMessageProvider
    {
        Task<string> GetPowderDaysMessage();
    }
    class PowderDayMessageProvider : IPowderDayMessageProvider
    {
        private readonly IWeatherStorage _weatherStorage;
        private readonly LocationDescriptionProvider _locationDescriptionProvider;
        private readonly ILog _log;
        private static int DesiredSnowCm;

        public PowderDayMessageProvider(IWeatherStorage weatherStorage, LocationDescriptionProvider locationDescriptionProvider, Settings settings, ILog log)
        {
            _weatherStorage = weatherStorage;
            _locationDescriptionProvider = locationDescriptionProvider;
            _log = log;
            DesiredSnowCm = settings.Snow.DesiredSnowCm;
        }

        public async Task<string> GetPowderDaysMessage()
        {
            var obtainedAt = DateTime.Now.Date.AddDays(0);
            var forecasts = await _weatherStorage.GetForecasts(obtainedAt); 
            _log.Info($"At [{obtainedAt}] we had [{forecasts.Count}] forecasts");
            if (forecasts.Count == 0)
            {
                return "Сегодня прогноз еще не получили, попробуй позже..";
            }

            var stringBuilder = new StringBuilder();
            foreach (var forecast in forecasts)
            {
                var powderDays = forecast.Periods.Where(period => period.SnowCM >= DesiredSnowCm).ToArray();
                if(powderDays.Length == 0)
                    continue;
                stringBuilder.AppendLine(_locationDescriptionProvider.GetLocationNameWithLink(forecast.Location));
                foreach (var powderDay in powderDays)
                {
                    stringBuilder.AppendLine($"{powderDay.Date:yy-MMM-dd [ddd]} ❄️ подсыплет ❄️ {powderDay.SnowCM:00} см"); //todo snow higher then 1m
                }

                stringBuilder.AppendLine("~-----------------------------------------------------------~");
            }
            
            var message = stringBuilder.ToString();
            if (string.IsNullOrEmpty(message))
                message = "Пока снега не обещают, но вы держитесь\\.\\.";
            return message;
        }
    }
}
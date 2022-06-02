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
        Task<string> GetPowderDaysMessage(double? DesiredSnowCm, bool withNoSnowMessage = false);
    }
    class PowderDayMessageProvider : IPowderDayMessageProvider
    {
        private readonly IWeatherStorage _weatherStorage;
        private readonly LocationDescriptionProvider _locationDescriptionProvider;
        private readonly ILog _log;
        private readonly ForecastSiteLinkProvider _forecastSiteLinkProvider;

        public PowderDayMessageProvider(IWeatherStorage weatherStorage, LocationDescriptionProvider locationDescriptionProvider, Settings settings, ILog log, ForecastSiteLinkProvider forecastSiteLinkProvider)
        {
            _weatherStorage = weatherStorage;
            _locationDescriptionProvider = locationDescriptionProvider;
            _log = log;
            _forecastSiteLinkProvider = forecastSiteLinkProvider;
        }

        public async Task<string> GetPowderDaysMessage(double? DesiredSnowCm, bool withNoSnowMessage = false)
        {
            var obtainedAt = DateTime.Now.Date.AddDays(0);
            var forecasts = await _weatherStorage.GetForecasts(obtainedAt); 
            _log.Info($"At [{obtainedAt}] we had [{forecasts.Count}] forecasts");
            if (forecasts.Count == 0)
            {
                return "Сегодня прогноз еще не получили, попробуй позже.."; //todo not for notification
            }

            var stringBuilder = new StringBuilder();
            foreach (var forecast in forecasts)
            {
                var powderDays = forecast.Periods.Where(period => period.SnowCM >= DesiredSnowCm).ToArray();
                if(powderDays.Length == 0)
                    continue;
                stringBuilder.AppendLine(await _locationDescriptionProvider.GetLocationNameWithLink(forecast.LocationId));
                
                var forecastSiteLinks = await _forecastSiteLinkProvider.GetLinks(forecast.LocationId);
                if (forecastSiteLinks!=null)
                {
                    stringBuilder.AppendJoin(" | ", forecastSiteLinks);
                    stringBuilder.AppendLine();    
                }

                foreach (var powderDay in powderDays)
                {
                    stringBuilder.AppendLine($"{powderDay.Date:dd-MMM-yy [ddd]} ❄️ подсыплет ❄️ {powderDay.SnowCM:00} см"); //todo snow higher then 1m
                }

                stringBuilder.AppendLine("~-----------------------------------------------------------~");
            }

            var powderDaysMessage = stringBuilder.ToString();
            if (withNoSnowMessage && string.IsNullOrEmpty(powderDaysMessage))
            {
                powderDaysMessage = "Снега пока не обещают, но вы держитесь!";
            }
            return powderDaysMessage;
        }
    }
}
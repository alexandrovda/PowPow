using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Domain.Domain;
using Domain.Storage;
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
            var powderDays = FindPowderDays(forecasts);
            var message = string.Join("\r\n",
                powderDays.Select(pd =>
                {
                    var location = _locationDescriptionProvider.GetLocationNameWithLink(pd.location);
                    return
                        $"{pd.powderDay.date:yy-MMM-dd ddd} подсыплет {pd.powderDay.snow:00} см в {location}";
                }));
            return message;
        }

        private static IEnumerable<(Location location, (DateTime date, double? snow) powderDay)> FindPowderDays(IEnumerable<Forecast> forecasts)
        {
            return forecasts
                .SelectMany(forecast => forecast.Periods.Select(period => (forecast.Location, period)))
                .Where(locationWithPeriod => locationWithPeriod.period.SnowCM >= DesiredSnowCm)
                .OrderBy(locationWithPeriod => locationWithPeriod.period.Date)
                .Select(locationWithPeriod => (locationWithPeriod.Location,
                    (locationWithPeriod.period.Date, locationWithPeriod.period.SnowCM)));
        }
    }
}
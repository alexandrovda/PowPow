using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Domain;
using Core.Storage;
using log4net;
using PowAlertTelegramBot.Services;

namespace PowAlertTelegramBot.Providers
{
    public interface IPowderDayMessageProvider
    {
        Task<Response[]> GetPowderDaysMessage(double? desiredSnowCm, bool withNoSnowMessage = false);
        Task<Response> GetLocationForecastsHistory(string locationId, double? desiredSnowCm, int fromDaysBack);
    }
    class PowderDayMessageProvider : IPowderDayMessageProvider
    {
        private readonly IWeatherStorage _weatherStorage;
        private readonly LocationDescriptionProvider _locationDescriptionProvider;
        private readonly ILog _log;
        private readonly MongoStorage<Location> _locationStorage;

        public PowderDayMessageProvider(IWeatherStorage weatherStorage, LocationDescriptionProvider locationDescriptionProvider, ILog log, MongoStorage<Location> locationStorage)
        {
            _weatherStorage = weatherStorage;
            _locationDescriptionProvider = locationDescriptionProvider;
            _log = log;
            _locationStorage = locationStorage;
        }

        public async Task<Response[]> GetPowderDaysMessage(double? desiredSnowCm, bool withNoSnowMessage = false)
        {
            var result = new List<Response>();
            var obtainedAt = DateTime.Now.Date.AddDays(0);
            var forecasts = await _weatherStorage.GetForecasts(obtainedAt); 
            _log.Info($"At [{obtainedAt}] we had [{forecasts.Count}] forecasts");
            if (forecasts.Count == 0)
            {
                return new [] {new Response{Message = "Сегодня прогноз еще не получили, попробуй позже.."}}; //todo not for notification
            }

            foreach (var forecast in forecasts)
            {
                var stringBuilder = new StringBuilder();
                var location = await _locationStorage.GetItem(forecast.LocationId);
                stringBuilder.AppendLine($"🏔{location.Name}🏔");
                var powderDays = forecast.Periods.Where(period => period.SnowCM >= desiredSnowCm).ToArray();
                if(powderDays.Length == 0)
                    continue;

                foreach (var powderDay in powderDays)
                {
                    stringBuilder.AppendLine($"{powderDay.Date:dd-MMM-yy [ddd]} ❄️ подсыплет ❄️ {powderDay.SnowCM:00} см"); //todo snow higher then 1m
                }
                result.Add(new Response
                {
                    Message = stringBuilder.ToString(), 
                    Keyboard = await _locationDescriptionProvider.GetLocationButton(location.Id, $"{location.Name} . . .")
                });
            }

            if (withNoSnowMessage && !result.Any())
            {
                return new [] {new Response{Message = "Снега пока не обещают, но вы держитесь!"}};
            }

            return result.ToArray();
        }

        public Task<Response> GetLocationForecastsHistory(string locationId, double? desiredSnowCm, int fromDaysBack)
        {
            var range = Enumerable.Range(0, fromDaysBack);
            var forecastHistoryTasks = range.Select(async i =>
                await _weatherStorage.GetForecastsForLocation(locationId, DateTime.Now.Date.Subtract(TimeSpan.FromDays(i))));

            var forecastHistory = forecastHistoryTasks.Select(t => t.Result).ToArray();

            var datesForecastHistory = forecastHistory
                .Where(f => f != null)
                .SelectMany(h => h.Periods.Select(p => (h.ObtainedAt, p.Date, p.SnowCM)))
                .Where(x => x.SnowCM >= desiredSnowCm)
                .GroupBy(x => x.Date)
                .OrderBy(x => x.Key)
                .Select(x => $"{x.Key:dd-MMM-yy [ddd]}:  {string.Join("❄",x.OrderBy(f => f.ObtainedAt).Select(f => $"{f.SnowCM:00} см"))}");

            return Task.FromResult(new Response {Message = $"Динамика изменения прогноза на дату: \r\n{string.Join("\n", datesForecastHistory)}"});
        }
    }
}
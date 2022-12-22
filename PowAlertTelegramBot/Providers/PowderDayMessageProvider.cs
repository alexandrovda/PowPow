using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Domain;
using Core.Storage;
using log4net;
using PowAlertTelegramBot.Services;
using Telegram.Bot.Types.ReplyMarkups;

namespace PowAlertTelegramBot.Providers
{
    public interface IPowderDayMessageProvider
    {
        Task<Response[]> GetPowderDaysMessage(decimal? desiredSnowCm, bool withNoSnowMessage = false);
        Task<Response> GetLocationForecastsHistory(string locationId, decimal? desiredSnowCm, int fromDaysBack);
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

        public async Task<Response[]> GetPowderDaysMessage(decimal? desiredSnowCm, bool withNoSnowMessage = false)
        {
            var result = new List<Response>();
            var obtainedAt = DateTime.Now.Date.AddDays(0);
            var forecasts = await _weatherStorage.GetForecasts(obtainedAt); 
            _log.Info($"At [{obtainedAt}] we had [{forecasts.Count}] forecasts");
            if (forecasts.Count == 0)
            {
                return new [] {new Response{Message = "Сегодня прогноз еще не получили, попробуй позже.."}}; //todo not for notification
            }

            var buttons = forecasts
                .Where(f => f.Periods.Any(period => period.SnowCM >= desiredSnowCm))
                .OrderByDescending(f => f.Periods.Sum(p => p.SnowCM))
                .Select(async f =>
                {
                    var location = await _locationStorage.GetItem(f.LocationId);
                    var header = await _locationDescriptionProvider.GetLocationButton(location.Id, $"🏔{location.Name}🏔");

                    var datesRow1 = new List<string> (f.Periods.Take(5).Select(p => $"{p.Date.Date:dd.MM}")).Prepend("📅");
                    var snowRow1 = new List<string> (f.Periods.Take(5).Select(p => $"{(int)p.SnowCM}")).Prepend("❄");
                    var datesRow2 = new List<string> (f.Periods.Skip(5).Take(5).Select(p => $"{p.Date.Date:dd.MM}")).Prepend("📅");
                    var snowRow2 = new List<string> (f.Periods.Skip(5).Take(5).Select(p => $"{(int)p.SnowCM}")).Prepend("❄");
                    var rows = new List<InlineKeyboardButton[]>
                    {
                        new[] {header},
                        datesRow1.Select(d => new InlineKeyboardButton(d){CallbackData = "#"}).ToArray(),
                        snowRow1.Select(d => new InlineKeyboardButton(d){CallbackData = "#"}).ToArray(),
                        datesRow2.Select(d => new InlineKeyboardButton(d){CallbackData = "#"}).ToArray(),
                        snowRow2.Select(d => new InlineKeyboardButton(d){CallbackData = "#"}).ToArray()
                    };
                    return rows;
                });
            result.Add(new Response
            {
                Message = "Прогноз снегопадов в порядке уменьшения количества выпадающего снега:",
                Keyboard = new InlineKeyboardMarkup(buttons.SelectMany(b => b.Result))
            });
            if (withNoSnowMessage && !result.Any())
            {
                return new [] {new Response{Message = "Снега пока не обещают, но вы держитесь!"}};
            }

            return result.ToArray();
        }

        public async Task<Response> GetLocationForecastsHistory(string locationId, decimal? desiredSnowCm, int fromDaysBack)
        {
            var location = await _locationStorage.GetItem(locationId);
            var range = Enumerable.Range(0, fromDaysBack);
            var forecastHistoryTasks = range.Select(async i =>
                await _weatherStorage.GetForecastsForLocation(locationId, DateTime.Now.Date.Subtract(TimeSpan.FromDays(i))));

            var forecastHistory = forecastHistoryTasks.Select(t => t.Result).ToArray();

            var datesForecastHistory = forecastHistory
                .Where(f => f != null)
                .SelectMany(h => h.Periods
                    .Where(p => p.Date >= DateTime.Now.Date)
                    .Select(p => (h.ObtainedAt, p.Date, p.SnowCM)))
                .GroupBy(x => x.Date)
                .OrderBy(x => x.Key)
                .Where(x => x.Max(a => a.SnowCM) >= desiredSnowCm)
                .Select(x => $"`{x.Key:ddMMMyy[ddd]}: {GetHistoryGraph(x.ToArray(), desiredSnowCm)}`")
                .ToArray();

            return new Response {Message = $"\\[🏔{location.Name}🏔\\] Динамика изменения прогноза снегопада\\(см\\) за последние {fromDaysBack} дней на дату: \r\n{string.Join("\n", datesForecastHistory)}"};
        }

        private static string GetHistoryGraph(IEnumerable<(DateTime ObtainedAt, DateTime Date, decimal? SnowCM)> data,
            decimal? desiredSnowCm)
        {
            string GetValue(decimal? snow)
            {
                return snow >= desiredSnowCm ? $"{snow:00}" : $"\\_\\_";  
            }
            
            var snowArray = data.OrderBy(d => d.ObtainedAt).Select(d => d.SnowCM).ToArray();
            
            var stringBuilder = new StringBuilder();
            
            for (var i = 0; i < snowArray.Length-1; i++)
            {
                stringBuilder.Append($"{GetValue(snowArray[i])}");

                if (snowArray[i] < desiredSnowCm && snowArray[i + 1] < desiredSnowCm)
                {
                    stringBuilder.Append(" → ");
                }
                else
                {
                    stringBuilder.Append((int)snowArray[i] < (int)snowArray[i + 1] ? " ↑ " : (int)snowArray[i] == (int)snowArray[i + 1] ? " → " : " ↓ ");
                }
            }
            stringBuilder.Append($"{GetValue(snowArray.Last())}");

            return stringBuilder.ToString();
        }
    }
}
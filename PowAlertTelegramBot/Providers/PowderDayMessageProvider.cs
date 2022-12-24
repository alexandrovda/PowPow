using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Domain;
using Core.Storage;
using log4net;
using Newtonsoft.Json;
using PowAlertTelegramBot.Handlers;
using PowAlertTelegramBot.Services;
using Telegram.Bot.Types.ReplyMarkups;

namespace PowAlertTelegramBot.Providers
{
    public interface IPowderDayMessageProvider
    {
        Task<Response[]> GetPowderDaysMessage(decimal? desiredSnowCm, bool withNoSnowMessage = false);
        Task<Response> GetLocationForecastsHistory(string locationId, decimal? desiredSnowCm, int fromDaysBack);
        Task<Response> GetLocationForecastsHistory(string locationId, decimal? desiredSnowCm, DateTime forDate, int fromDaysBack);
        public Task<Response[]> GetLocationForecast(string locationId);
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
            var obtainedAt = DateTime.Now.Date;
            var forecasts = await _weatherStorage.GetForecasts(obtainedAt);
            _log.Info($"At [{obtainedAt}] we had [{forecasts.Count}] forecasts");
            if (forecasts.Count == 0)
            {
                return new[]
                {
                    new Response {Message = "Сегодня прогноз еще не получили, попробуй позже.."}
                }; //todo not for notification
            }

            var tasks = forecasts
                .Where(f => f.Periods.Any(period => period.SnowCM >= desiredSnowCm))
                .OrderByDescending(f => f.Periods.Sum(p => p.SnowCM))
                .Select(async f => await GetLocationForecastButtons(f))
                .ToArray();

            if (withNoSnowMessage && !tasks.Any())
            {
                return new[] {new Response {Message = "Снега пока не обещают, но вы держитесь!"}};
            }

            var buttons = tasks.SelectMany(t => t.Result).ToArray();

            return new[]
            {
                new Response
                {
                    Message = $"Прогноз снегопадов от {obtainedAt:dd.MM} в порядке уменьшения количества выпадающего снега:",
                    Keyboard = new InlineKeyboardMarkup(buttons)
                }
            };
        }

        public async Task<Response[]> GetLocationForecast(string locationId)
        {
            var location = await _locationStorage.GetItem(locationId);
            var forecast = await _weatherStorage.GetForecastsForLocation(locationId, DateTime.Now.Date);
            var buttons = await GetLocationForecastButtons(forecast);
            
            return new[]
            {
                new Response
                {
                    Message = $"Прогноз снегопадов для 🏔{location.Name}🏔 от {forecast.ObtainedAt:dd.MM}:",
                    Keyboard = new InlineKeyboardMarkup(buttons)
                }
            };
        }

        private async Task<List<InlineKeyboardButton[]>> GetLocationForecastButtons(Forecast locationForecast)
        {
            var location = await _locationStorage.GetItem(locationForecast.LocationId);
            var header = await _locationDescriptionProvider.GetLocationButton(location.Id, $"🏔{location.Name}🏔");

            var datesRow1 = locationForecast.Periods
                .Take(5)
                .Select(p => CreateInlineKeyboardButton($"{p.Date:dd.MM}", "#"))
                .Prepend(CreateInlineKeyboardButton("📅", "#"));
            var snowRow1 = locationForecast.Periods
                .Take(5)
                .Select(p => CreateInlineKeyboardButton(
                    $"{SnowCmToString(p)}",
                    CreateCallbackDataWithForecastHistory(location, p)))
                .Prepend(CreateInlineKeyboardButton("❄👆", "#"));
            var datesRow2 = locationForecast.Periods
                .Skip(5)
                .Take(5)
                .Select(p => CreateInlineKeyboardButton($"{p.Date:dd.MM}", "#"))
                .Prepend(CreateInlineKeyboardButton("📅", "#"));
            var snowRow2 = locationForecast.Periods
                .Skip(5)
                .Take(5)
                .Select(p => CreateInlineKeyboardButton($"{SnowCmToString(p)}",
                    CreateCallbackDataWithForecastHistory(location, p)))
                .Prepend(CreateInlineKeyboardButton("❄👆", "#"));
            var rows = new List<InlineKeyboardButton[]>
            {
                new[] {header},
                datesRow1.ToArray(),
                snowRow1.ToArray(),
                datesRow2.ToArray(),
                snowRow2.ToArray()
            };

            return rows;
        }

        private static string CreateCallbackDataWithForecastHistory(Location location, OnePeriodForecast p)
        {
            return JsonConvert.SerializeObject(
                new CallbackData
                {
                    Id = location.Id, 
                    DT = p.Date, 
                    R = CallbackRoute.GetLocationDateForecastHistory
                });
        }

        private static InlineKeyboardButton CreateInlineKeyboardButton(string text, string callbackData)
        {
            return new InlineKeyboardButton(text){CallbackData = callbackData};
        }

        private static string SnowCmToString(OnePeriodForecast p)
        {
            var snowCm = (int)p.SnowCM;
            return snowCm == 0 ? "-" : snowCm.ToString();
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
        
        public async Task<Response> GetLocationForecastsHistory(string locationId, decimal? desiredSnowCm, DateTime forDate, int fromDaysBack)
        {
            var location = await _locationStorage.GetItem(locationId);
            var range = Enumerable.Range(0, fromDaysBack).ToArray();
            var forecastHistoryTasks = range.Select(async i =>
                await _weatherStorage.GetForecastsForLocation(locationId, DateTime.Now.Date.Subtract(TimeSpan.FromDays(i))));

            var forecastHistory = forecastHistoryTasks.Select(t => t.Result).ToArray();

            var dateForecastHistory = forecastHistory
                .SelectMany(h => h.Periods
                    .Where(p => p.Date.Date == forDate.Date)
                    .Select(p => (h.ObtainedAt, p.SnowCM)))
                .OrderBy(x => x.ObtainedAt)
                .ToArray();

            var daysRow =  dateForecastHistory
                .Select(f => CreateInlineKeyboardButton($"-{(int)(DateTime.Now.Date - f.ObtainedAt).TotalDays}", "#"))
                .Prepend(CreateInlineKeyboardButton("📅", "#"));
            var snowRow = dateForecastHistory
                .Select(x => CreateInlineKeyboardButton($"{(int)x.SnowCM}", "#"))
                .Prepend(CreateInlineKeyboardButton("❄", "#"));
            return new Response
            {
                Message = $"🏔{location.Name}🏔 \r\nДинамика изменения прогноза снегопада\\(см\\) за последние {fromDaysBack} дней на {forDate:dd.MM}:",
                Keyboard = new InlineKeyboardMarkup(new[]
                {
                    daysRow.ToArray(),
                    snowRow.ToArray()
                })
            };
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
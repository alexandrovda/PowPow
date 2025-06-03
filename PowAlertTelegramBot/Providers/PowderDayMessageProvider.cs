using System;
using System.Collections.Generic;
using System.Linq;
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
        Task<TextResponse> GetPowderDaysMessage(decimal? desiredSnowCm, List<string> favoriteLocations, bool withNoSnowMessage = false);
        Task<TextResponse> GetLocationForecastsHistory(string locationId, DateTime forDate, int fromDaysBack);
        public Task<TextResponse> GetLocationForecast(string locationId);
        public Task<ImageResponse> GetLocationSnowFallHistory(string locationId);
    }
    class PowderDayMessageProvider : IPowderDayMessageProvider
    {
        private readonly IWeatherStorage _weatherStorage;
        private readonly LocationDescriptionProvider _locationDescriptionProvider;
        private readonly ILog _log;
        private readonly MongoStorage<Location> _locationStorage;
        private static readonly TextResponse NoForecastYetTextResponse = new TextResponse {Message = "Сегодня прогноз еще не получили, попробуй позже"};
        private const int DaysToShow = 10;

        public PowderDayMessageProvider(IWeatherStorage weatherStorage, LocationDescriptionProvider locationDescriptionProvider, ILog log, MongoStorage<Location> locationStorage)
        {
            _weatherStorage = weatherStorage;
            _locationDescriptionProvider = locationDescriptionProvider;
            _log = log;
            _locationStorage = locationStorage;
        }

        public async Task<TextResponse> GetPowderDaysMessage(decimal? desiredSnowCm, List<string> favoriteLocations,
            bool withNoSnowMessage = false)
        {
            var obtainedAt = DateTime.Now.Date;
            var forecasts = await _weatherStorage.GetForecasts(obtainedAt);
            forecasts = forecasts.Where(x => x.Periods.OrderByDescending(p => p.Date).First().Date >= DateTime.Now.Date).ToList(); //почему-то yr.no отдает данные за сильно старые дни. Берем прогноз, только если самая поздняя дата в прогнозе больше и равна текущей
            _log.Info($"At [{obtainedAt}] we had [{forecasts.Count}] forecasts");
            if (forecasts.Count == 0)
            {
                return NoForecastYetTextResponse; //todo not for notification
            }

            var filteredForecasts = forecasts
                .Where(f => f.Periods.Take(DaysToShow).Any(period => period.SnowCM >= desiredSnowCm))
                .ToArray();

            if (favoriteLocations != null && favoriteLocations.Any())
                filteredForecasts = filteredForecasts.Where(f => favoriteLocations.Contains(f.LocationId)).ToArray();

            var tasks = filteredForecasts
                .OrderByDescending(f => f.Periods.Take(DaysToShow).Sum(p => p.SnowCM))
                .Select(async f => await GetLocationForecastButtons(f))
                .ToArray();

            if (withNoSnowMessage && !tasks.Any())
                return new TextResponse {Message = "Снега пока не обещают, но вы держитесь!"};

            var buttons = tasks.SelectMany(t => t.Result).ToArray();

            return new TextResponse
            {
                Message = $"Прогноз снегопадов от {obtainedAt:dd.MM} в порядке уменьшения количества выпадающего снега:",
                Keyboard = new InlineKeyboardMarkup(buttons)
            };
        }

        public async Task<TextResponse> GetLocationForecast(string locationId)
        {
            var location = await _locationStorage.GetItem(locationId);
            var forecast = await _weatherStorage.GetForecastsForLocation(locationId, DateTime.Now.Date);
            if (forecast == null)
            {
                return NoForecastYetTextResponse; //todo not for notification
            }
            var buttons = await GetLocationForecastWithTempButtons(forecast);

            return new TextResponse
            {
                Message = $"Прогноз снегопадов для 🏔{location.Name}🏔 от {forecast.ObtainedAt:dd.MM}:",
                Keyboard = new InlineKeyboardMarkup(buttons)
            };
        }

        private async Task<List<InlineKeyboardButton[]>> GetLocationForecastButtons(Forecast locationForecast)
        {
            var location = await _locationStorage.GetItem(locationForecast.LocationId);
            var header = await _locationDescriptionProvider.GetLocationButton(location.Id, $"{location.Name}👆");

            var periods = locationForecast.Periods;
            if (periods.Count < DaysToShow)
            {
                foreach (var _ in Enumerable.Range(0, DaysToShow-periods.Count))
                {
                    periods.Add(new OnePeriodForecast
                    {
                        Date = periods.Last().Date.AddDays(1),
                    });    
                }
            }
            
            var datesRow1 = periods
                .Take(5)
                .Select(p => CreateInlineKeyboardButton($"{p.Date:dd.MM}", "#"))
                .Prepend(CreateInlineKeyboardButton("📅", "#"));
            var snowRow1 = periods
                .Take(5)
                .Select(p => CreateInlineKeyboardButton(
                    $"{SnowCmToString(p)}",
                    CreateCallbackDataWithForecastHistory(location, p)))
                .Prepend(CreateInlineKeyboardButton("❄👆", "#"));
            var datesRow2 = periods
                .Skip(5)
                .Take(5)
                .Select(p => CreateInlineKeyboardButton($"{p.Date:dd.MM}", "#"))
                .Prepend(CreateInlineKeyboardButton("📅", "#"));
            var snowRow2 = periods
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

        private async Task<List<InlineKeyboardButton[]>> GetLocationForecastWithTempButtons(Forecast locationForecast)
        {
            IEnumerable<InlineKeyboardButton> GetTemperatureRow(int skip, int take, Func<OnePeriodForecast, int?> temperatureGetter, string minMaxMark)
            {
                return locationForecast.Periods
                    .Skip(skip)
                    .Take(take)
                    .Select(p => CreateInlineKeyboardButton($"{TempToString(temperatureGetter(p))}", "#"))
                    .Prepend(CreateInlineKeyboardButton($"{minMaxMark}🌡℃", "#"));
            }

            var buttonsList = await GetLocationForecastButtons(locationForecast);
            var tempRow1 = GetTemperatureRow(0, 5, forecast => forecast.MaxTemp, "↑");
            var tempRow2 = GetTemperatureRow(0, 5, forecast => forecast.MinTemp, "↓");
            var tempRow3 = GetTemperatureRow(5, 5, forecast => forecast.MaxTemp, "↑");
            var tempRow4 = GetTemperatureRow(5, 5, forecast => forecast.MinTemp, "↓");
            buttonsList.Insert(3, tempRow1.ToArray());
            buttonsList.Insert(4, tempRow2.ToArray());
            buttonsList.Add(tempRow3.ToArray());
            buttonsList.Add(tempRow4.ToArray());
            return buttonsList;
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
            if (!p.SnowCM.HasValue)
                return "-";
            var snowCm = decimal.ToInt32(p.SnowCM!.Value);
            return snowCm == 0 ? "-" : snowCm.ToString();
        }
        
        private static string TempToString(int? temp)
        {
            if (!temp.HasValue)
                return "-";
            return $"{decimal.ToInt32(temp!.Value)}";
        }

        public async Task<TextResponse> GetLocationForecastsHistory(string locationId, DateTime forDate, int fromDaysBack)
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
                .Select(x => CreateInlineKeyboardButton($"{decimal.ToInt32(x.SnowCM!.Value)}", "#"))
                .Prepend(CreateInlineKeyboardButton("❄", "#"));
            return new TextResponse
            {
                Message = $"🏔{location.Name}🏔 \r\nДинамика изменения прогноза снегопада\\(см\\) за последние {fromDaysBack} дней на {forDate:dd.MM}:",
                Keyboard = new InlineKeyboardMarkup(new[]
                {
                    daysRow.ToArray(),
                    snowRow.ToArray()
                })
            };
        }

        public async Task<ImageResponse> GetLocationSnowFallHistory(string locationId)
        {
            var location = await _locationStorage.GetItem(locationId);
            var year = DateTime.Now.Date.Month < 9 ? DateTime.Now.Date.Year - 1 : DateTime.Now.Date.Year;
            var firstOfSeptember = new DateTime(year, 9, 1);
            var forecastHistory = await _weatherStorage.GetForecastsFromDateForLocation(locationId, firstOfSeptember);
            
            var dateForecastHistory = forecastHistory
                .Where(x => x != null && x.Periods.Any())
                .Select(h => h.Periods.OrderBy(x => x.Date).First())
                .Select(p => new
                {
                    p.Date.Date,
                    p.SnowCM,
                    p.MaxTemp,
                    p.MinTemp,
                    avarageTemp = (p.MaxTemp + p.MinTemp) / 2
                })
                .OrderBy(x => x.Date)
                .SkipWhile(x => x.SnowCM < 1)
                .ToArray();

            return new ImageResponse
            {
                ImageUrl = "https://quickchart.io/chart?c=" + 
                           "{" +
                                "type:'bar',"+ 
                                "data:" +
                                "{" +
                                    "labels:" + $"[{string.Join(',', dateForecastHistory.Select(x => $"'{x.Date:d}'"))}]," +
                                    "datasets:" +
                                    "[" +
                                        "{" +
                                            "label:" + "'Snow(cm)'," + 
                                            "data:" + $"[{string.Join(',', dateForecastHistory.Select(x => $"{(int)x.SnowCM}"))}]" + 
                                        "}," +
                                        "{" +
                                            "type: 'line'," +
                                            "fill: false," +
                                            "borderWidth: 2," +
                                            "radius: 1," +
                                            "borderColor: 'rgb(200, 0, 0)'," +
                                            "label:" + "'Max temperature(°C)'," + 
                                            "data:" + $"[{string.Join(',', dateForecastHistory.Select(x => $"{(int)x.MaxTemp}"))}]" + 
                                        "}," +
                                        "{" +
                                            "type: 'line'," +
                                            "fill: false," +
                                            "borderWidth: 2," +
                                            "radius: 1," +
                                            "borderColor: 'rgb(0, 0, 200)'," +
                                            "label:" + "'Min temperature(°C)'," + 
                                            "data:" + $"[{string.Join(',', dateForecastHistory.Select(x => $"{(int)x.MinTemp}"))}]" + 
                                        "}" +
                                    "]" +
                                "}," +
                                "options: {title: {display: true,text: "+ $"'{location.Name} - Total(cm):{dateForecastHistory.Sum(x => x.SnowCM)}'" + "}}" +
                           "}"
            };
        }
    }
}
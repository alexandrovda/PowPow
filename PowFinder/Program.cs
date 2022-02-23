using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Domain.Domain;
using Domain.Storage;
using Infrastructure;

namespace PowFinder
{
    class Program
    {
        private static MongoWeatherStorage WeatherStorage;
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger("PowFinder");
        private const int DesiredSnowCm = 5;


        static async Task Main(string[] args)
        {
            while (true)
            {
                Log.Info("It's time to find some powder days!!!");
                try
                {
                    var settings = SettingsProvider.Get();
                    WeatherStorage = new MongoWeatherStorage(settings.MongoConnectionString, settings.MongoDataBase); //todo to ISettings

                    //для каждого powderDay найти прогноз, полученный сегодня
                    //записать его в коллекцию PowderDays {location, PowDate, [{obtainedDate, snowCm}, ...]}
                    //var powderDays = await WeatherStorage.GetAllPowderDaysAfter(DateTime.Now);

                    //для каждой локации запросить прогноз, полученный сегодня
                    //в каждом прогнозе поискать день с заданным кол-вом снега
                    //если день нашелся и его нет в PowderDays, записать его в коллекцию PowderDays {location, PowDate, [{obtainedDate, snowCm}, ...]}

                    var obtainedAt = DateTime.Now.Date.AddDays(-0);
                    var forecasts = await WeatherStorage.GetForecasts(obtainedAt);
                    
                    Log.Info($"At [{obtainedAt}]UTC we had [{forecasts.Count}] forecasts");
                    
                    foreach (var forecast in forecasts)
                    {
                        var locationForecast = forecast.Periods.Where(period => period.SnowCM >= DesiredSnowCm)
                            .Select(period =>
                                (locationName: forecast.Location.Name, date: period.Date, snow: period.SnowCM))
                            .OrderBy(powderDay => powderDay.date)
                            .ToList();
                        //.ToDictionary(period => period.locationName, period => (date: period.date, snow: period.snow));
                        foreach (var powderDay in locationForecast)
                        {
                            Log.Info($"For [{powderDay.locationName}] found PowderDay at [{powderDay.date}] with [{powderDay.snow}] cm of snow");
                        }
                    }
                }
                catch (Exception e)
                {
                    Log.Error(e);
                }
                Thread.Sleep(TimeSpan.FromHours(12));
            }
        }
    }
}
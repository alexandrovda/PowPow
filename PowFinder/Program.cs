using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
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
                    var settingsProvider = new SettingsProvider("settings.json", "secrets.json");
                    var settings = settingsProvider.GetSettings();
                    var secrets = settingsProvider.GetSecrets();
                    WeatherStorage = new MongoWeatherStorage(secrets.Mongo.ConnectionString, settings.Mongo.DataBaseName); //todo to ISettings

                    //для каждого powderDay найти прогноз, полученный сегодня
                    //записать его в коллекцию PowderDays {location, PowDate, [{obtainedDate, snowCm}, ...]}
                    //var powderDays = await WeatherStorage.GetAllPowderDaysAfter(DateTime.Now);

                    //для каждой локации запросить прогноз, полученный сегодня
                    //в каждом прогнозе поискать день с заданным кол-вом снега
                    //если день нашелся и его нет в PowderDays, записать его в коллекцию PowderDays {location, PowDate, [{obtainedDate, snowCm}, ...]}

                    var obtainedAt = DateTime.Now.Date.AddDays(0);
                    var forecasts = await WeatherStorage.GetForecasts(obtainedAt);

                    Log.Info($"At [{obtainedAt}] we had [{forecasts.Count}] forecasts");

                    var powderDayInfos = forecasts
                        .Select(forecast =>
                            (locationName: forecast.Location.Name,
                                powderDays: forecast.Periods
                                    .Where(period => period.SnowCM >= DesiredSnowCm)
                                    .Select(period => (date: period.Date, snow: period.SnowCM))
                                    .OrderBy(powderDay => powderDay.date)
                                    .ToArray()
                            ))
                        .SelectMany(powderDaysForLocation => powderDaysForLocation.powderDays.Select(powderDay =>
                            (locationName: powderDaysForLocation.locationName, powderDay: powderDay)))
                        .ToArray();
                    foreach (var (locationName, (date, snow)) in powderDayInfos)
                    {
                        Log.Info($"For [{locationName}] found PowderDay at [{date}] with [{snow}] cm of snow");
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
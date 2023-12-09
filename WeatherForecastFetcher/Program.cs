using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Core.Storage;
using Infrastructure;
using WeatherForecastFetcher.YrNo;
using Location = Core.Domain.Location;

namespace WeatherForecastFetcher
{
    class Program
    {
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger("ForecastFetcher");
        private static IWeatherClient _weatherClient;

        static async Task Main()
        {
            Log.Info("WeatherForecastFetcher started");
            var settingsProvider = new SettingsProvider("settings.json", "secrets.json");
            var settings = settingsProvider.GetSettings();
            var secrets = settingsProvider.GetSecrets();

            _weatherClient = new YrNoWeatherClient();
            var weatherStorage = new MongoWeatherStorage(secrets.Mongo!.ConnectionString, settings.Mongo!.DataBaseName);
            var locationStorage = new MongoStorage<Location>(secrets.Mongo.ConnectionString, settings.Mongo.DataBaseName);

            while (true)
            {
                try
                {
                    Log.Info("Starting to get forecasts");

                    var locations = await locationStorage.GetAllItems();
                    var forecastsGotToday = await weatherStorage.GetForecasts(DateTime.Now.Date);
                    var locationsToGetForecastToday = locations
                        .Where(location => forecastsGotToday
                            .Select(forecast => forecast.LocationId)
                            .All(id => id != location.Id))
                        .ToArray();

                    Log.Info($"Will get forecats for [{locationsToGetForecastToday.Length}] location(s)");

                    var todayGotForecastsCount = 0;
                    foreach (var location in locationsToGetForecastToday)
                    {
                        try
                        {
                            var forecast = await _weatherClient.GetForecast(location);
                        
                            await weatherStorage.AddForecast(forecast);
                            todayGotForecastsCount++;
                        }
                        catch (ClientException)
                        {
                        }
                    }

                    Log.Info($"Finished!\r\n Obtained forecasts for [{todayGotForecastsCount}] location(s)");
                }
                catch (Exception e)
                {
                    Log.Error(e);
                }   

                Thread.Sleep(TimeSpan.FromHours(1));
            }
            // ReSharper disable once FunctionNeverReturns
        }
    }
}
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

                    foreach (var location in locations)
                    {

                        var forecast = await _weatherClient.GetForecast(location);
                        var todayForecast = forecastsGotToday.FirstOrDefault(f => f.LocationId == location.Id);
                        switch (todayForecast)
                        {
                            case null:
                                await weatherStorage.AddForecast(forecast);
                                Log.Info($"Added forecast for [{location.Name}]");
                                break;
                            default:
                                forecast.Id = todayForecast.Id;
                                await weatherStorage.UpdateForecast(forecast);
                                Log.Info($"Updated forecast for [{location.Name}]");
                                break;
                        }

                    }
                }
                catch (Exception e)
                {
                    Log.Error(e);
                    if (e is TooManyRequestsException)
                        Thread.Sleep(TimeSpan.FromHours(8));
                }

                Log.Info("Going to sleep for an hour");
                Thread.Sleep(TimeSpan.FromHours(1));
            }
            // ReSharper disable once FunctionNeverReturns
        }
    }
}
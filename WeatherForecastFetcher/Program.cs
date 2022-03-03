using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Domain.Domain;
using Domain.Storage;
using Infrastructure;
using WeatherForecastFetcher.AerisWeather;
using Location = Domain.Domain.Location;

namespace WeatherForecastFetcher
{
    class Program
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger("ForecastFetcher");

        static async Task Main(string[] args)
        {
            var settingsProvider = new SettingsProvider("settings.json", "secrets.json");
            var settings = settingsProvider.GetSettings();
            var secrets = settingsProvider.GetSecrets();

            var weatherClient = new AerisWeatherClient(secrets.RapidApi.Host, secrets.RapidApi.ApiKey);
            var weatherStorage = new MongoWeatherStorage(secrets.Mongo.ConnectionString, settings.Mongo.DataBaseName);
            var locationStorage = new MongoStorage<Location>(secrets.Mongo.ConnectionString, settings.Mongo.DataBaseName);

            while (true)
            {
                var needRetry = false;
                try
                {
                    log.Info("Starting to get forecasts");

                    var locations = await locationStorage.GetItems();
                    var forecastsGotToday = await weatherStorage.GetForecasts(DateTime.Now.Date);
                    var locationsToGetForecastToday = locations
                        .Where(location => forecastsGotToday
                            .Select(forecast => forecast.Location.Name)
                            .All(name => name != location.Name));

                    log.Info($"Will get forecats for [{locationsToGetForecastToday.Count()}] location(s)");

                    var todayGotForecasts = locationsToGetForecastToday.Select(async location =>
                    {
                        var forecastResponse = await weatherClient.GetForecast(location);
                        if (!forecastResponse.Success)
                            return null; //todo log
                        var locationForecast = forecastResponse.Data[0];
                        return new Forecast
                        {
                            Interval = locationForecast.Interval,
                            Location = location,
                            ObtainedAt = DateTime.Now.Date,
                            Periods = locationForecast.Periods.Select(period => new OnePeriodForecast
                            {
                                Date = period.ValidTime,
                                MaxTemp = period.MaxTempC,
                                MinTemp = period.MinTempC,
                                PrecipitationMM = period.PrecipMM,
                                SnowCM = period.SnowCM,
                                SunriseAt = period.Sunrise,
                                SunsetAt = period.Sunset,
                                WindDir = period.WindDir,
                                WindSpeedKPH = period.WindSpeedKPH
                            }).ToList()
                        };
                    }).ToArray();
                    Task.WaitAll(todayGotForecasts);

                    foreach (var forecast in todayGotForecasts.Select(task => task.Result)
                                 .Where(forecast => forecast != null).ToArray())
                    {
                        await weatherStorage.AddForecast(forecast);
                    }

                    log.Info($"Finished!\r\n Obtained forecasts for [{todayGotForecasts.Length}] location(s)");
                }
                catch (Exception e)
                {
                    log.Error(e);
                    needRetry = false; //todo 
                }

                Thread.Sleep(needRetry ? TimeSpan.FromSeconds(10) : TimeSpan.FromHours(1));
            }
        }
    }
}
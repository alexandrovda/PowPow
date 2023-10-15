using System;
using System.Linq;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using Core.Domain;
using Core.Storage;
using Infrastructure;
using WeatherForecastFetcher.AerisWeather;
using Location = Core.Domain.Location;

namespace WeatherForecastFetcher
{
    class Program
    {
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger("ForecastFetcher");

        static async Task Main()
        {
            Log.Info("WeatherForecastFetcher started");
            var settingsProvider = new SettingsProvider("settings.json", "secrets.json");
            var settings = settingsProvider.GetSettings();
            var secrets = settingsProvider.GetSecrets();

            var weatherClient = new AerisWeatherClient(secrets.RapidApi!.Host, secrets.RapidApi.ApiKey);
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
                        var forecastResponse = await weatherClient.GetForecast(location);
                        if (forecastResponse.StatusCode != HttpStatusCode.OK)
                        {
                            Log.Error($"StatusCode: '{forecastResponse.StatusCode}', message: '{forecastResponse.ErrorString}'");
                            if (forecastResponse.StatusCode == HttpStatusCode.TooManyRequests)
                            {
                                Log.Info("Waiting 12 hours for next request");
                                Thread.Sleep(TimeSpan.FromHours(12));
                            }
                            continue;
                        }
                        if (!forecastResponse.Response.Success)
                        {
                            Log.Error($"{forecastResponse.Response.Error?.ToString() ?? "empty"}");
                            continue;
                        }

                        var locationForecast = forecastResponse.Response.Data[0];
                        
                        var forecast = new Forecast
                        {
                            Interval = locationForecast.Interval,
                            LocationId = location.Id,
                            ObtainedAt = DateTime.Now.Date,
                            Periods = locationForecast.Periods.Select(period => new OnePeriodForecast
                            {
                                Date = period.ValidTime,
                                MaxTemp = period.MaxTempC,
                                MinTemp = period.MinTempC,
                                PrecipitationMM = period.PrecipMm,
                                SnowCM = period.SnowCm,
                                SunriseAt = period.Sunrise,
                                SunsetAt = period.Sunset,
                                WindDir = period.WindDir,
                                WindSpeedKPH = period.WindSpeedKph
                            }).ToList()
                        };
                        await weatherStorage.AddForecast(forecast);
                        todayGotForecastsCount++;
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
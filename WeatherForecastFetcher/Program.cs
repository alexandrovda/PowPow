using System;
using System.Linq;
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
                var waitOnTooManyRequsts = false;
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

                    var todayGotForecasts = locationsToGetForecastToday.Select(async location =>
                    {
                        var forecastResponse = await weatherClient.GetForecast(location);
                        if (!forecastResponse.Success)
                            return null; //todo log
                        var locationForecast = forecastResponse.Data[0];
                        return new Forecast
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
                    }).ToArray();
                    // ReSharper disable once CoVariantArrayConversion
                    Task.WaitAll(todayGotForecasts);

                    foreach (var forecast in todayGotForecasts.Select(task => task.Result)
                                 .Where(forecast => forecast != null).ToArray())
                    {
                        await weatherStorage.AddForecast(forecast);
                    }

                    Log.Info($"Finished!\r\n Obtained forecasts for [{todayGotForecasts.Length}] location(s)");
                }
                catch (AerisTooManyRequestException e)
                {
                    Log.Error(e);
                    Thread.Sleep(TimeSpan.FromHours(12));    
                    break;
                }
                catch (Exception e)
                {
                    Log.Error(e);
                }

                // ReSharper disable once ConditionIsAlwaysTrueOrFalse
                Thread.Sleep(TimeSpan.FromHours(1));
            }
            // ReSharper disable once FunctionNeverReturns
        }
    }
}
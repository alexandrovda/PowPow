using System;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Core.Domain;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;

namespace WeatherForecastFetcher.AerisWeather
{
    public class AerisWeatherClient : IWeatherClient
    {
        private readonly string _rapidApiHost;
        private readonly string _rapidApiApiKey;
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger("ForecastFetcher");

        public AerisWeatherClient(string rapidApiHost, string rapidApiApiKey)
        {
            _rapidApiHost = rapidApiHost;
            _rapidApiApiKey = rapidApiApiKey;
        }

        public async Task<Forecast> GetForecast(Core.Domain.Location location)
        {
            var forecastResponse = await GetForecastResponse(location);

            if (forecastResponse.StatusCode != HttpStatusCode.OK)
            {
                Log.Error($"StatusCode: '{forecastResponse.StatusCode}', message: '{forecastResponse.ErrorString}'");
                if (forecastResponse.StatusCode == HttpStatusCode.TooManyRequests)
                {
                    Log.Info("Waiting 12 hours for next request");
                    Thread.Sleep(TimeSpan.FromHours(12));
                }
                throw new TooManyRequestsException();
            }
            if (!forecastResponse.Response.Success)
            {
                Log.Error($"{forecastResponse.Response.Error?.ToString() ?? "empty"}");
                throw new EmptyResponseException();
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
                    WindSpeedMPS = 0 
                }).ToList()
            };

            return forecast;
        }

        public async Task<ApiResponse<AerisResponse<LocationForecast>>> GetForecastResponse(Core.Domain.Location location)
        {
            var client = new HttpClient();
            var periodsToGet = 14;

            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Get,
                RequestUri =
                    new Uri(
                        $"https://aerisweather1.p.rapidapi.com/forecasts/{location.Latitude.ToString("G", CultureInfo.InvariantCulture)},{location.Longitude.ToString("G", CultureInfo.InvariantCulture)}?plimit={periodsToGet}"),
                Headers =
                {
                    {"x-rapidapi-host", _rapidApiHost},
                    {"x-rapidapi-key", _rapidApiApiKey},
                }
            };

            using var responseString = await client.SendAsync(request);

            var body = await responseString.Content.ReadAsStringAsync();

            var jsonSerializerSettings = new JsonSerializerSettings
            {
                Converters = {new StringEnumConverter(typeof(SnakeCaseNamingStrategy))}
            };
            var response = JsonConvert.DeserializeObject<AerisResponse<LocationForecast>>(body, jsonSerializerSettings);

            var forecastResponse = new ApiResponse<AerisResponse<LocationForecast>>(response, responseString.StatusCode,
                !responseString.IsSuccessStatusCode ? body : null);
            return forecastResponse;
        }
    }
}
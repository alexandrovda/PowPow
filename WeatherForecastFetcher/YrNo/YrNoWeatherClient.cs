using System;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Core.Domain;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;

namespace WeatherForecastFetcher.YrNo
{
    public class YrNoWeatherClient : IWeatherClient
    {
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger("ForecastFetcher");

        public async Task<Forecast> GetForecast(Location location)
        {
            var forecastResponse = await GetForecastResponse(location);

            if (forecastResponse.StatusCode != HttpStatusCode.OK)
            {
                Log.Error($"StatusCode: '{forecastResponse.StatusCode}', message: '{forecastResponse.ErrorString}'");
                throw new TooManyRequestsException();
            }

            var locationForecast = forecastResponse.Response;
                        
            var forecast = new Forecast
            {
                LocationId = location.Id,
                ObtainedAt = DateTime.Now.Date,
                Periods = locationForecast.dayIntervals.Skip(1).Select(interval =>
                {
                    var rainToSnowCoef = 15;
                    var averageTemp = (decimal.ToInt32(interval.temperature.max.Value) + Decimal.ToInt32(interval.temperature.min.Value)) / 2;
                    return new OnePeriodForecast
                    {
                        Date = interval.start,
                        MaxTemp = Decimal.ToInt32(interval.temperature.max.Value),
                        MinTemp = Decimal.ToInt32(interval.temperature.min.Value),
                        PrecipitationMM = interval.precipitation.value,
                        SnowCM = averageTemp < 0 ? interval.precipitation.value * rainToSnowCoef / 10 : 0, //перевод из мм жидких осадков в см снега 
                        WindSpeedMPS = Decimal.ToInt32(interval.wind.max.Value)
                    };
                }).ToList()
            };

            return forecast;
        }

        public async Task<ApiResponse<YrNoResponse>> GetForecastResponse(Location location)
        {
            var client = new HttpClient();

            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Get,
                RequestUri =
                    new Uri(
                        $"https://www.yr.no/api/v0/locations/{location.Latitude.ToString("###.####", CultureInfo.InvariantCulture)},{location.Longitude.ToString("###.####", CultureInfo.InvariantCulture)}/forecast")
            };
            
            request.Headers.TryAddWithoutValidation("User-Agent",
                "https://t.me/powalertbot d.alexandrov12@gmail.com");

            using var responseMessage = await client.SendAsync(request);
            if (!responseMessage.IsSuccessStatusCode)
                throw new TooManyRequestsException($"Got error response: '{responseMessage}");

            var body = await responseMessage.Content.ReadAsStringAsync();

            var jsonSerializerSettings = new JsonSerializerSettings
            {
                Converters = {new StringEnumConverter(typeof(SnakeCaseNamingStrategy))}
            };
            var response = JsonConvert.DeserializeObject<YrNoResponse>(body, jsonSerializerSettings);

            var forecastResponse = new ApiResponse<YrNoResponse>(response, responseMessage.StatusCode,
                !responseMessage.IsSuccessStatusCode ? body : null);
            return forecastResponse;
        }
    }
}
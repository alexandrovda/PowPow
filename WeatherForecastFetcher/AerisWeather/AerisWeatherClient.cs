using System;
using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;

namespace WeatherForecastFetcher.AerisWeather
{
    public class AerisWeatherClient
    {
        private readonly string _rapidApiHost;
        private readonly string _rapidApiApiKey;

        public AerisWeatherClient(string rapidApiHost, string rapidApiApiKey)
        {
            _rapidApiHost = rapidApiHost;
            _rapidApiApiKey = rapidApiApiKey;
        }

        public async Task<Response<LocationForecast>> GetForecast(Core.Domain.Location location)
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
            if (responseString.StatusCode == HttpStatusCode.TooManyRequests)
                throw new AerisTooManyRequestException(responseString.ToString());
            responseString.EnsureSuccessStatusCode();
            var body = await responseString.Content.ReadAsStringAsync();
            
            var jsonSerializerSettings = new JsonSerializerSettings
            {
                Converters = { new StringEnumConverter(typeof(SnakeCaseNamingStrategy))}
            };
            var response = JsonConvert.DeserializeObject<Response<LocationForecast>>(body, jsonSerializerSettings);
            
            return response;
        }
    }
}
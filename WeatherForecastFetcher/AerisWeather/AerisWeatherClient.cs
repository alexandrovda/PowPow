using System;
using System.Globalization;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;
using Domain.Domain;

namespace WeatherForecastFetcher.AerisWeather
{
    public class AerisWeatherClient
    {
        public async Task<Response<LocationForecast>> GetForecast(Domain.Domain.Location location)
        {
            var client = new HttpClient();
            var periodsToGet = 14;
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri($"https://aerisweather1.p.rapidapi.com/forecasts/{location.Latitude.ToString("G", CultureInfo.InvariantCulture)},{location.Longitude.ToString("G", CultureInfo.InvariantCulture)}?plimit={periodsToGet}"),
                Headers =
                {
                    { "x-rapidapi-host", "aerisweather1.p.rapidapi.com" },
                    { "x-rapidapi-key", "3d90403a07msh62be60690872612p1e2bd2jsn1aab00f3d90b" },
                }
            };

            using var responseString = await client.SendAsync(request);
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
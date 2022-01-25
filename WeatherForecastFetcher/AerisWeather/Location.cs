using Newtonsoft.Json;

namespace WeatherForecastFetcher.AerisWeather
{
    public class Location
    {
        [JsonProperty("lat")]
        public double Latitude { get; set; }
        [JsonProperty("long")]
        public double Longitude { get; set; }
    }
}
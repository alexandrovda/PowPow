using System.Collections.Generic;
using Newtonsoft.Json;

namespace WeatherForecastFetcher.AerisWeather
{
    public class LocationForecast
    {
        [JsonProperty("loc")]
        public Location Location { get; set; }
        
        [JsonProperty("interval")]
        public string Interval { get; set; }
        
        [JsonProperty("periods")]
        public List<ForecastData> Periods { get; set; }
    }
}
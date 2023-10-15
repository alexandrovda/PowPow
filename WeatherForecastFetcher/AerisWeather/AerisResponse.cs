using System.Collections.Generic;
using Newtonsoft.Json;

namespace WeatherForecastFetcher.AerisWeather
{
    public class AerisResponse<T> where T : class 
    {
        public bool Success { get; set; }
        public Error Error { get; set; }
        
        [JsonProperty("response")]
        public List<T> Data { get; set; }
    }
}
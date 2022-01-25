using System.Collections.Generic;
using Newtonsoft.Json;

namespace WeatherForecastFetcher.AerisWeather
{
    public class Response<T> where T : class 
    {
        public bool Success { get; set; }
        public Error Error { get; set; }
        
        [JsonProperty("response")]
        public List<T> Data { get; set; }
    }
}
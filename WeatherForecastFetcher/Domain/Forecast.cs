using System;
using System.Collections.Generic;
using WeatherForecastFetcher.AerisWeather;
using WeatherForecastFetcher.Storage;

namespace WeatherForecastFetcher.Domain
{
    public class Forecast
    {
        public long ObtainedAt { get; set; }
        public Location Location { get; set; }
        public int MaxTemp { get; set; }
        public int MinTemp { get; set; }
        public int PrecipitationMM { get; set; }
        public int SnowCM { get; set; }
        public int WindSpeedKPH { get; set; }
        public string WindDir { get; set; }
        public long SunriseAt { get; set; }
        public long SunsetAt { get; set; }
    }
    
    public class Forecast1 : MongoStored
    {
        public DateTime ObtainedAt { get; set; }
        public List<ForecastData>  Periods { get; set; }
        public string Interval { get; set; }
        public Location Location { get; set; }
    }
}
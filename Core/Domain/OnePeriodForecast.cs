using System;

namespace Core.Domain
{
    public class OnePeriodForecast
    {
        public DateTime Date { get; set; }
        public int? MaxTemp { get; set; }
        public int? MinTemp { get; set; }
        public decimal? PrecipitationMM { get; set; }
        public decimal? SnowCM { get; set; }
        public int? WindSpeedKPH { get; set; }
        public string WindDir { get; set; }
        public long? SunriseAt { get; set; }
        public long? SunsetAt { get; set; }
    }
}
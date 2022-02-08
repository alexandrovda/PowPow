using System;

namespace Domain.Domain
{
    public class OnePeriodForecast
    {
        public DateTime Date { get; set; }
        public int? MaxTemp { get; set; }
        public int? MinTemp { get; set; }
        public double? PrecipitationMM { get; set; }
        public double? SnowCM { get; set; }
        public int? WindSpeedKPH { get; set; }
        public string WindDir { get; set; }
        public long? SunriseAt { get; set; }
        public long? SunsetAt { get; set; }
    }
}
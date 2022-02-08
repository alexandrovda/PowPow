using System;
using System.Collections.Generic;
using Domain.Storage;

namespace Domain.Domain
{
    public class Forecast : MongoStored
    {
        public DateTime ObtainedAt { get; set; }
        public List<OnePeriodForecast>  Periods { get; set; }
        public string Interval { get; set; }
        public Location Location { get; set; }
    }
    
    public class PowderDay : MongoStored
    {
        public DateTime Date { get; set; }
        public List<PowderDayForecast>  Periods { get; set; }
        public Location Location { get; set; }
    }
    
    public class PowderDayForecast 
    {
        public DateTime ObtainedAt { get; set; }
        public int? MaxTemp { get; set; }
        public int? MinTemp { get; set; }
        public double? SnowCM { get; set; }
    }
}
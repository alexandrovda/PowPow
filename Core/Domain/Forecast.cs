using System;
using System.Collections.Generic;
using Core.Storage;
using Domain.Storage;

namespace Core.Domain
{
    public class Forecast : IMongoStored
    {
        public DateTime ObtainedAt { get; set; }
        public List<OnePeriodForecast>  Periods { get; set; }
        public string Interval { get; set; }
        
        [Obsolete] //todo remove
        public Location Location { get; set; }
        
        public string LocationId
        {
            get => Location.Id;
            set => LocationId = value;
        }

        public string Id { get; set; }
    }
    
    [CollectionName("powderdays")]
    public class PowderDay : IMongoStored
    {
        public DateTime Date { get; set; }
        public List<PowderDayForecast>  Periods { get; set; }
        public Location Location { get; set; }
        public string Id { get; set; }
    }
    
    public class PowderDayForecast 
    {
        public DateTime ObtainedAt { get; set; }
        public int? MaxTemp { get; set; }
        public int? MinTemp { get; set; }
        public double? SnowCM { get; set; }
    }
}
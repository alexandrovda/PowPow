using System;
using System.Collections.Generic;

namespace WeatherForecastFetcher.YrNo
{
    public class YrNoResponse
    {
        public List<DayIntervals> dayIntervals;
    }

    public class DayIntervals
    {
        public DateTime start;
        public DateTime end;
        public Temperature temperature;
        public Precipitation precipitation;
        public Wind wind;
    }

    public class Precipitation
    {
        public decimal? value;
    }

    public class Temperature
    {
        public decimal? value;
        public decimal? min;
        public decimal? max;
    }
    
    public class Wind
    {
        public decimal? min;
        public decimal? max;
    }
}
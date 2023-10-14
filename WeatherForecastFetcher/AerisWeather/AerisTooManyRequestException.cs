using System;

namespace WeatherForecastFetcher.AerisWeather
{
    public class AerisTooManyRequestException : Exception
    {
        public AerisTooManyRequestException(string message) : base(message)
        {
        }
    }
}
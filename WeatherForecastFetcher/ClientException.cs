using System;

namespace WeatherForecastFetcher
{
    public class ClientException : Exception
    {
    }

    public class EmptyResponseException : ClientException
    {
    }

    public class TooManyRequestsException : ClientException
    {
    }
}
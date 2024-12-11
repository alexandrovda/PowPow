using System;

namespace WeatherForecastFetcher
{
    public class ClientException : Exception
    {
        public ClientException()
        {
        }

        public ClientException(string message) : base(message) 
        {
        }
    }

    public class EmptyResponseException : ClientException
    {
        public EmptyResponseException(string message) : base(message)
        {
        }

        public EmptyResponseException()
        {
        }
    }

    public class TooManyRequestsException : ClientException
    {
        public TooManyRequestsException(string message) : base(message)
        {
        }

        public TooManyRequestsException()
        {
        }
    }
}
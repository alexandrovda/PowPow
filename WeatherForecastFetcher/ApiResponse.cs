using System.Net;

namespace WeatherForecastFetcher
{
    public class ApiResponse<T>
    {
        public T Response { get; }
        public HttpStatusCode StatusCode { get; }
        public string ErrorString { get; }

        public ApiResponse(T response, HttpStatusCode statusCode, string errorString)
        {
            Response = response;
            StatusCode = statusCode;
            ErrorString = errorString;
        }
    }
}
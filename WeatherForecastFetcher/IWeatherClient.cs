using System.Threading.Tasks;
using Core.Domain;

namespace WeatherForecastFetcher
{
    public interface IWeatherClient
    {
        Task<Forecast> GetForecast(Location location);
    }
}
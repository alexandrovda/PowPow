using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using WeatherForecastFetcher.Domain;

namespace WeatherForecastFetcher.Storage
{
    public interface IWeatherStorage
    {
        Task<List<Location>> GetLocations();
        Task AddLocation(Location location);
        Task DeleteLocation(Location location);
        
        Task<List<Forecast1>> GetForecastsForLocation(Location location, DateTime? obtainedAt = null);
        Task AddForecast(Forecast1 forecast);
    }
}
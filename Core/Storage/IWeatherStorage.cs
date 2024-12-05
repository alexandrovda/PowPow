using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Core.Domain;

namespace Core.Storage
{
    public interface IWeatherStorage
    {
        Task<Forecast> GetForecastsForLocation(string locationId, DateTime? obtainedAt = null);

        Task<List<Forecast>> GetForecasts(DateTime obtainedAt);

        Task<List<Forecast>> GetForecastsFromDateForLocation(string locationId, DateTime dateFrom);
        
        Task AddForecast(Forecast forecast);

        PowderDay GetPowderDay(Location location, DateTime date);
        Task AddPowderDay(PowderDay powderDay);
        Task UpdatePowderDay(PowderDay powderDay);

        Task<List<PowderDay>> GetAllPowderDaysAfter(DateTime date);
    }
}
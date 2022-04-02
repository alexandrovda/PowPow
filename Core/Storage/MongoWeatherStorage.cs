using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Core.Domain;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Core.Storage
{
    public class MongoWeatherStorage : IWeatherStorage
    {
        private readonly IMongoClient _mongoClient;
        private readonly string _dataBaseName;
        private readonly IMongoDatabase _database; //todo use  MongoStorage<Forecast>

        public MongoWeatherStorage(string connectionString, string dataBaseName)
        {
            _dataBaseName = dataBaseName;
            _mongoClient = new MongoClient(connectionString);
            _database = _mongoClient.GetDatabase(_dataBaseName);
        }

        public Task<List<Forecast>> GetForecastsForLocation(Location location, DateTime? obtainedAt = null)
        {
            return _database.GetCollection<Forecast>("forecast")
                .Find(forecast => forecast.LocationId == location.Id && (!obtainedAt.HasValue || forecast.ObtainedAt == obtainedAt))
                .ToListAsync();
        }
        
        public Task<List<Forecast>> GetForecasts(DateTime obtainedAt)
        {
            return _database.GetCollection<Forecast>("forecast")
                .Find(forecast => forecast.ObtainedAt == obtainedAt)
                .ToListAsync();
        }

        public Task AddForecast(Forecast forecast)
        {
            forecast.Id = ObjectId.GenerateNewId().ToString();
            return _database.GetCollection<Forecast>("forecast").InsertOneAsync(forecast);
        }

        public PowderDay GetPowderDay(Location location, DateTime date)
        {
            return _database.GetCollection<PowderDay>("powderday")
                .Find(powderDay => powderDay.Location.Name == location.Name).ToList().SingleOrDefault();
        }

        public Task AddPowderDay(PowderDay powderDay)
        {
            if (powderDay.Id != null)
            {
                throw new InvalidOperationException("Creating powderDay with not null Id");
            }
            powderDay.Id = ObjectId.GenerateNewId().ToString();
            return _database.GetCollection<PowderDay>("powderday").InsertOneAsync(powderDay);
        }

        public Task UpdatePowderDay(PowderDay powderDay)
        {
            if (powderDay.Id == null)
            {
                throw new InvalidOperationException("Updating powderDay with null Id");
            }

            var updateDefinition = Builders<PowderDay>.Update.Set(pday => pday.Periods, powderDay.Periods);
            return _database.GetCollection<PowderDay>("powderday").UpdateOneAsync(day => day.Id == powderDay.Id,
                updateDefinition
            );
        }

        public Task<List<PowderDay>> GetAllPowderDaysAfter(DateTime date)
        {
            return _database.GetCollection<PowderDay>("powderday")
                .Find(powderDay => powderDay.Date >= date.Date)
                .ToListAsync();        
        }
    }
}
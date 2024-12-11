using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Core.Domain;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;

namespace Core.Storage
{
    public class MongoWeatherStorage : IWeatherStorage
    {
        private readonly IMongoDatabase _database; //todo use  MongoStorage<Forecast>

        public MongoWeatherStorage(string connectionString, string dataBaseName)
        {
            IMongoClient mongoClient = new MongoClient(connectionString);
            _database = mongoClient.GetDatabase(dataBaseName);
            
            BsonSerializer.RegisterSerializer(typeof(DateTime), new MyMongoDbDateTimeSerializer());
        }

        public async Task<Forecast> GetForecastsForLocation(string locationId, DateTime? obtainedAt = null)
        {
            var forecastsForLocation = await _database.GetCollection<Forecast>("forecast")
                .Find(forecast => forecast.LocationId == locationId && (!obtainedAt.HasValue || forecast.ObtainedAt == obtainedAt))
                .ToListAsync();
            return forecastsForLocation.FirstOrDefault();
        }
        
        public Task<List<Forecast>> GetForecasts(DateTime obtainedAt)
        {
            return _database.GetCollection<Forecast>("forecast")
                .Find(forecast => forecast.ObtainedAt == obtainedAt)
                .ToListAsync();
        }
        
        public Task<List<Forecast>> GetForecastsFromDateForLocation(string locationId, DateTime dateFrom)
        {
            return _database.GetCollection<Forecast>("forecast")
                .Find(forecast => forecast.LocationId == locationId && forecast.ObtainedAt >= dateFrom.Date)
                .ToListAsync();
        }

        public Task AddForecast(Forecast forecast)
        {
            forecast.Id = ObjectId.GenerateNewId().ToString();
            return _database.GetCollection<Forecast>("forecast").InsertOneAsync(forecast);
        }
        
        public Task UpdateForecast(Forecast forecast)
        {
            if (forecast.Id == null)
            {
                throw new InvalidOperationException("Updating forecast with null Id");
            }

            var updateDefinition = Builders<Forecast>.Update.Set(f => f.Periods, forecast.Periods);
            return _database.GetCollection<Forecast>("forecast")
                .UpdateOneAsync(f => f.Id == forecast.Id, updateDefinition);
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
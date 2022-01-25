using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MongoDB.Bson;
using MongoDB.Driver;
using WeatherForecastFetcher.Domain;

namespace WeatherForecastFetcher.Storage
{
    public class MongoWeatherStorage : IWeatherStorage
    {
        private readonly IMongoClient _mongoClient;
        private readonly string _dataBase;
        private readonly IMongoDatabase _database;

        public MongoWeatherStorage(string connectionString, string dataBase)
        {
            _dataBase = dataBase;
            _mongoClient = new MongoClient(connectionString);
            _database = _mongoClient.GetDatabase(_dataBase);
        }

        public Task<List<Location>> GetLocations()
        {
            return _database.GetCollection<Location>("locations").Find(_ => true).ToListAsync();
        }

        public Task AddLocation(Location location)
        {
            location.Id = ObjectId.GenerateNewId().ToString();
            return _database.GetCollection<Location>("locations").InsertOneAsync(location);
        }

        public Task DeleteLocation(Location location)
        {
            return _database.GetCollection<Location>("locations")
                .DeleteOneAsync(dbLocation => dbLocation.Id == location.Id);
        }
        
        public Task<List<Forecast1>> GetForecastsForLocation(Location location, DateTime? obtainedAt = null)
        {
            return _database.GetCollection<Forecast1>("forecast")
                .Find(forecast => forecast.Location.Name == location.Name && (!obtainedAt.HasValue || forecast.ObtainedAt == obtainedAt))
                .ToListAsync();
        }
        
        public Task<List<Forecast1>> GetForecasts(DateTime obtainedAt)
        {
            return _database.GetCollection<Forecast1>("forecast")
                .Find(forecast => forecast.ObtainedAt == obtainedAt)
                .ToListAsync();
        }

        public Task AddForecast(Forecast1 forecast)
        {
            forecast.Id = ObjectId.GenerateNewId().ToString();
            return _database.GetCollection<Forecast1>("forecast").InsertOneAsync(forecast);
        }
    }
}
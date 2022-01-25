using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using MongoDB.Driver;
using NUnit.Framework;
using WeatherForecastFetcher;
using WeatherForecastFetcher.AerisWeather;
using WeatherForecastFetcher.Domain;
using WeatherForecastFetcher.Storage;
using Location = WeatherForecastFetcher.Domain.Location;

namespace IntegrationTests
{
    public class MongoPersistenceTests
    {
        private const string ConnectionString = "mongodb://powpow:183264@localhost:27017";
        private const string DataBase = "testPowPow";

        [Test]
        public async Task ShouldPerformLocationCreateReadDelete()
        {
            var storage = new MongoWeatherStorage(ConnectionString, DataBase);
            var name = Guid.NewGuid().ToString();
            await storage.AddLocation(new Location { Latitude = 1.2, Longitude = 2.1, Name = name });

            var locations = await storage.GetLocations();
            locations.Where(location => location.Name == name).Should().HaveCount(1);
            locations.Where(location => location.Id == null).Should().BeEmpty();

            await storage.DeleteLocation(locations[0]);
            locations = await storage.GetLocations();
            locations.Any(location => location.Name == name).Should().BeFalse();
        }
        
        [Test]
        public async Task ShouldPerformForecastCreateRead()
        {
            var storage = new MongoWeatherStorage(ConnectionString, DataBase);
            var intervalString = Guid.NewGuid().ToString();
            var location = new Location { Latitude = 1.2, Longitude = 2.1, Name = "name" };
            await storage.AddForecast(new Forecast1
            {
                Interval = intervalString,
                Location = location,
                ObtainedAt = new DateTime(1,1,1),
                Periods = new List<ForecastData>{new ForecastData{SnowCM = 100}, new ForecastData{SnowIN = 40}}
            });

            var dbForecasts = await storage.GetForecastsForLocation(location, new DateTime(1,1,1));
            dbForecasts.Where(forecast => forecast.Interval == intervalString).Should().HaveCount(1);
            
            var dbForecasts1 = await storage.GetForecastsForLocation(location, new DateTime(2,2,2));
            dbForecasts1.Should().BeEmpty();
        }

    }
}
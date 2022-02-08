using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Domain.Domain;
using Domain.Storage;
using FluentAssertions;
using NUnit.Framework;
using WeatherForecastFetcher.AerisWeather;
using Location = Domain.Domain.Location;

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
            await storage.AddForecast(new Forecast
            {
                Interval = intervalString,
                Location = location,
                ObtainedAt = new DateTime(1, 1, 1),
                Periods = new List<OnePeriodForecast>
                    { new OnePeriodForecast { SnowCM = 100 }, new OnePeriodForecast { PrecipitationMM = 40 } }
            });

            var dbForecasts = await storage.GetForecastsForLocation(location, new DateTime(1, 1, 1));
            dbForecasts.Where(forecast => forecast.Interval == intervalString).Should().HaveCount(1);

            var dbForecasts1 = await storage.GetForecastsForLocation(location, new DateTime(2, 2, 2));
            dbForecasts1.Should().BeEmpty();
        }

        [Test]
        public async Task ShouldPerformPowderDayCreateReadUpdate()
        {
            var storage = new MongoWeatherStorage(ConnectionString, DataBase);
            var location = new Location { Latitude = 1.2, Longitude = 2.1, Name = Guid.NewGuid().ToString() };
            var date = new DateTime(1, 1, 12);
            var powderDay = new PowderDay
            {
                Date = date,
                Location = location,
                Periods = new List<PowderDayForecast>
                    { new PowderDayForecast { ObtainedAt = new DateTime(1, 1, 1), SnowCM = 1 } }
            };
            await storage.AddPowderDay(powderDay);
            var day = storage.GetPowderDay(location, date);
            day.Periods.Single().SnowCM.Should().Be(1);

            day.Periods.Add(new PowderDayForecast
            {
                ObtainedAt = new DateTime(1, 1, 2), SnowCM = 2
            });
            await storage.UpdatePowderDay(day);
            var day2 = (await storage.GetAllPowderDaysAfter(date)).Single(pday => pday.Id == day.Id);
            day2.Periods.Count().Should().Be(2);
            day2.Periods[1].SnowCM.Should().Be(2);
        }
    }
}
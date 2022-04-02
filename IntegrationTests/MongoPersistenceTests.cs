using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Core.Domain;
using Core.Storage;
using Domain.Domain;
using FluentAssertions;
using Infrastructure;
using NUnit.Framework;
using Location = Core.Domain.Location;

namespace IntegrationTests
{
    public class MongoPersistenceTests
    {
        private string _connectionString;
        private string _dataBase;


        [OneTimeSetUp]
        public void Setup()
        {
            var settingsProvider = new SettingsProvider("settings.json", "secrets.json");
            var settings = settingsProvider.GetSettings();
            var secrets = settingsProvider.GetSecrets();
            _connectionString = secrets.Mongo.ConnectionString;
            _dataBase = settings.Mongo.DataBaseName;
        }
         
        [Test]
        public async Task ShouldPerformLocationCreateReadDelete()
        {
            var storage = new MongoStorage<Location>(_connectionString, _dataBase);
            var name = Guid.NewGuid().ToString();
            await storage.AddItem(new Location
            {
                Latitude = 1.2, 
                Longitude = 2.1, 
                Name = name, 
                ForecastLinks = new []{ new ForecastLink {MeteoProviderName = "rp5", Link = "https://rp5.ru/%D0%9F%D0%BE%D0%B3%D0%BE%D0%B4%D0%B0_%D0%B2_%D0%9A%D1%8B%D1%82%D0%BB%D1%8B%D0%BC%D0%B5"}}
            });

            var locations = await storage.GetAllItems();
            var loc = locations.Single(location => location.Name == name);
            
            var loc1 = await storage.GetItem(loc.Id);
            loc1.Name.Should().Be(loc.Name);
            
            loc.ForecastLinks[0].MeteoProviderName.Should().Be("rp5");
            
            locations.Where(location => location.Id == null).Should().BeEmpty();

            await storage.DeleteItem(loc);
            locations = await storage.GetAllItems();
            locations.Any(location => location.Name == name).Should().BeFalse();
        }

        [Test]
        public async Task ShouldPerformForecastCreateRead()
        {
            var storage = new MongoWeatherStorage(_connectionString, _dataBase);
            var intervalString = Guid.NewGuid().ToString();
            var location = new Location { Latitude = 1.2, Longitude = 2.1, Name = "name" };
            await storage.AddForecast(new Forecast
            {
                Interval = intervalString,
                LocationId = location.Id,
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
            var storage = new MongoStorage<PowderDay>(_connectionString, _dataBase);
            var location = new Location { Latitude = 1.2, Longitude = 2.1, Name = Guid.NewGuid().ToString() };
            var date = new DateTime(1, 1, 12);
            var powderDay = new PowderDay
            {
                Date = date,
                Location = location,
                Periods = new List<PowderDayForecast>
                    { new PowderDayForecast { ObtainedAt = new DateTime(1, 1, 1), SnowCM = 1 } }
            };
            await storage.AddItem(powderDay);
            var day = (await storage.GetItems(pd => pd.Location.Name == location.Name)).Single();
            day.Periods.Single().SnowCM.Should().Be(1);

            day.Periods.Add(new PowderDayForecast
            {
                ObtainedAt = new DateTime(1, 1, 2), SnowCM = 2
            });
            await storage.UpdateItem(day);
            var day2 = (await storage.GetItems(pd => pd.Date >= date)).Single(pday => pday.Id == day.Id);
            day2.Periods.Count().Should().Be(2);
            day2.Periods[1].SnowCM.Should().Be(2);
        }
        
        [Test]
        public async Task ShouldForecastUrlTemplateCreateRead()
        {
            var storage = new MongoStorage<ForecastUrlTemplate>(_connectionString, _dataBase);

            await storage.AddItem(new ForecastUrlTemplate
                {UrlTemplate = "https://www.meteoblue.com/en/weather/14-days/{0}N{1}E"}); //todo N E
            await storage.AddItem(new ForecastUrlTemplate
                {UrlTemplate = "https://www.yr.no/en/forecast/graph/{0},{1}"}); //todo N E
            
            //read
        }
    }
}
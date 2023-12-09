using System;
using System.Threading.Tasks;
using FluentAssertions;
using Infrastructure;
using NUnit.Framework;
using WeatherForecastFetcher.AerisWeather;
using Location = Core.Domain.Location;

namespace IntegrationTests
{
    public class AerisWeatherTests
    {
        private Secrets _secrets;

        [OneTimeSetUp]
        public void Setup()
        {
            var settingsProvider = new SettingsProvider("settings.json", "secrets.json");
            _secrets = settingsProvider.GetSecrets();
        }

        [Test]
        public async Task ShouldGetForecast()
        {
            var location = new Location {Latitude = 57.4497, Longitude = 59.9667};
            var forecast = await new AerisWeatherClient(_secrets.RapidApi.Host, _secrets.RapidApi.ApiKey).GetForecastResponse(location);
            
            forecast.Response.Success.Should().BeTrue();
            forecast.Response.Data[0].Periods[0].Weather.Should().NotBeNullOrEmpty();
            forecast.Response.Data[0].Periods[0].ValidTime.Date.Should().Be(DateTime.Now.Date);
        }
    }
}
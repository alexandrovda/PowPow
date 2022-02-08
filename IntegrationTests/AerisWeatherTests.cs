using System;
using System.Threading.Tasks;
using FluentAssertions;
using NUnit.Framework;
using WeatherForecastFetcher.AerisWeather;
using Location = Domain.Domain.Location;

namespace IntegrationTests
{
    public class AerisWeatherTests
    {
        [Test]
        public async Task ShouldGetForecast()
        {
            var location = new Location {Latitude = 57.4497, Longitude = 59.9667};
            var a = await new AerisWeatherClient().GetForecast(location);
            
            a.Success.Should().BeTrue();
            a.Data[0].Periods[0].Weather.Should().NotBeNullOrEmpty();
            a.Data[0].Periods[0].ValidTime.Date.Should().Be(DateTime.Now.Date);
        }
    }
}
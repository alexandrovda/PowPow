using System.Threading.Tasks;
using FluentAssertions;
using NUnit.Framework;
using WeatherForecastFetcher.YrNo;
using Location = Core.Domain.Location;

namespace IntegrationTests
{
    public class YrNoWeatherTests
    {
        [Test]
        public async Task ShouldGetForecast()
        {
            var location = new Location {Latitude = 57.4497, Longitude = 59.9667};
            var forecast = await new YrNoWeatherClient().GetForecastResponse(location);
            
            forecast.Response.dayIntervals.Count.Should().Be(10);
        }
    }
}
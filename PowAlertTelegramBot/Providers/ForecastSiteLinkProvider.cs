using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Core.Domain;
using Core.Storage;

namespace PowAlertTelegramBot.Providers
{
    public class ForecastSiteLinkProvider
    {
        private readonly MongoStorage<Location> _locationStorage;
        private readonly MongoStorage<ForecastUrlTemplate> _forecastTemplatesStorage;

        public ForecastSiteLinkProvider(MongoStorage<Location> locationStorage, MongoStorage<ForecastUrlTemplate> forecastTemplatesStorage)
        {
            _locationStorage = locationStorage;
            _forecastTemplatesStorage = forecastTemplatesStorage;
        }

        public async Task<IEnumerable<(string name, string url)>> GetLinks(string locationId)
        {
            var location = await _locationStorage.GetItem(locationId);
            var result= new List<(string name, string url)>();
            var settlementLinks = location.ForecastLinks?.Select(GetForecastLink);
            var coordinatesLinks = await GetCoordinatesLinks(location);
            if (settlementLinks!=null)
            {
                result.AddRange(settlementLinks);
            }

            if (coordinatesLinks != null)
            {
                result.AddRange(coordinatesLinks);
            }
            return result;
        }

        private async Task<IEnumerable<(string name, string url)>> GetCoordinatesLinks(Location location)
        {
            var urlTemplatesList = await _forecastTemplatesStorage.GetAllItems();

            return urlTemplatesList.Select(template =>(template.Name, $"{string.Format(template.UrlTemplate, location.Latitude.ToString(CultureInfo.InvariantCulture), location.Longitude.ToString(CultureInfo.InvariantCulture))}"));
        }

        private (string name, string url) GetForecastLink(ForecastLink forecastLink)
        {
            return (forecastLink.MeteoProviderName, $"{forecastLink.Link}");
        }
    }
}
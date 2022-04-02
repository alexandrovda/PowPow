using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Core.Domain;
using Core.Storage;
using log4net;

namespace PowAlertTelegramBot.Services
{
    public class LocationDescriptionProvider
    {
        private readonly MongoStorage<Location> _locationStorage;
        private readonly ILog _log;

        public LocationDescriptionProvider(MongoStorage<Location> locationStorage, ILog log)
        {
            _locationStorage = locationStorage;
            _log = log;
        }
        
        public  async Task<string> GetLocations()
        {
            var locations = await _locationStorage.GetAllItems();
            var message = string.Join("\r\n",
                locations
                    .OrderBy(location => location.Name)
                    .Select(GetLocationNameWithLink));
            return message;
        }

        public async Task<string> GetLocationNameWithLink(string locationId)
        {
            var location = await _locationStorage.GetItem(locationId);
            return GetLocationNameWithLink(location);
        }

        private string GetLocationNameWithLink(Location location)
        {
            return $"🏔[{location.Name}](https://opentopomap.org/#map=14/{location.Latitude.ToString(CultureInfo.InvariantCulture)}/{location.Longitude.ToString(CultureInfo.InvariantCulture)})";
        }
    }
}
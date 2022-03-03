using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Domain.Domain;
using Domain.Storage;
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
            var locations = await _locationStorage.GetItems();
            var message = string.Join("\r\n",
                locations
                    .OrderBy(location => location.Name)
                    .Select(GetLocationNameWithLink));
            return message;
        }

        public string GetLocationNameWithLink(Location location)
        {
            return $"🏔[{location.Name}](https://opentopomap.org/#map=14/{location.Latitude.ToString(CultureInfo.InvariantCulture)}/{location.Longitude.ToString(CultureInfo.InvariantCulture)})";
        }
    }
}
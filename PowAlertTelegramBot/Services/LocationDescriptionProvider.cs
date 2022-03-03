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
        private readonly IWeatherStorage _weatherStorage;
        private readonly ILog _log;

        public LocationDescriptionProvider(IWeatherStorage weatherStorage, ILog log)
        {
            _weatherStorage = weatherStorage;
            _log = log;
        }
        
        public  async Task<string> GetLocations()
        {
            var locations = await _weatherStorage.GetLocations();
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
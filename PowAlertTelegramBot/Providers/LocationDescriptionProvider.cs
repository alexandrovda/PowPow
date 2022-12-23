using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Core.Domain;
using Core.Storage;
using Newtonsoft.Json;
using PowAlertTelegramBot.Handlers;
using PowAlertTelegramBot.Services;
using Telegram.Bot.Types.ReplyMarkups;

namespace PowAlertTelegramBot.Providers
{
    public class LocationDescriptionProvider
    {
        private readonly MongoStorage<Location> _locationStorage;

        public LocationDescriptionProvider(MongoStorage<Location> locationStorage)
        {
            _locationStorage = locationStorage;
        }
        
        public async Task<Response> GetLocations()
        {
            var locations = await _locationStorage.GetAllItems();
            var buttons = locations
                .OrderBy(location => location.Name)
                .Select(location => new[]
                {
                    GetLocationButton(location)
                });
            
            return new Response{Message = "🏔Список гор🏔", Keyboard = new InlineKeyboardMarkup(buttons)};
        }

        private static InlineKeyboardButton GetLocationButton(Location location, string text = null)
        {
            return new InlineKeyboardButton($"{text ?? location.Name}")
            {
                CallbackData = JsonConvert.SerializeObject(
                    new CallbackData
                    {
                        R = CallbackRoute.GetLocationStuff,
                        Id = location.Id
                    })
            };
        }
        
        public async Task<InlineKeyboardButton> GetLocationButton(string locationId, string text = null)
        {
            var location = await _locationStorage.GetItem(locationId);
            return GetLocationButton(location, text);
        }

        public async Task<(string name, string url)> GetLocationLinkWithName(string locationId)
        {
            var location = await _locationStorage.GetItem(locationId);
            return (location.Name, GetLocationLink(location));
        }

        private static string GetLocationLink(Location location)
        {
            return $"https://opentopomap.ru/#map=14/{location.Latitude.ToString(CultureInfo.InvariantCulture)}/{location.Longitude.ToString(CultureInfo.InvariantCulture)}";
        }
    }

    public static class LocationHelper
    {
        public static string GetWindyLink(this Location location)
        {
            return $"https://www.windy.com/-Snow-depth-snowcover?snowcover,{location.Latitude.ToString(CultureInfo.InvariantCulture)},{location.Longitude.ToString(CultureInfo.InvariantCulture)},11";
        }
    }
}
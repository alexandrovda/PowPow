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
        private readonly UserManager _userManager;

        public LocationDescriptionProvider(MongoStorage<Location> locationStorage, UserManager userManager)
        {
            _locationStorage = locationStorage;
            _userManager = userManager;
        }
        
        public async Task<TextResponse> GetLocations(long userId)
        {
            var favoriteLocations = await _userManager.GetUserFavoriteLocations(userId); 
            
            var locations = await _locationStorage.GetAllItems();
            var buttons = locations
                .OrderBy(location => location.Name)
                .Select(location =>
                {
                    var star = favoriteLocations == null
                        ? new InlineKeyboardButton("☆")
                        : new InlineKeyboardButton(favoriteLocations.Contains(location.Id) ? "⭐" : "☆");
                    star.CallbackData = JsonConvert.SerializeObject(new CallbackData
                    {
                        Id = location.Id,
                        R = CallbackRoute.FlipLocationFavorite
                    });
                    
                    return new[]
                    {
                        GetLocationButton(location),
                        star
                    };
                });
            
            return new TextResponse{Message = "🏔Список гор🏔", Keyboard = new InlineKeyboardMarkup(buttons)};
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
            return $"https://opentopomap.org/#map=14/{location.Latitude.ToString(CultureInfo.InvariantCulture)}/{location.Longitude.ToString(CultureInfo.InvariantCulture)}";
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
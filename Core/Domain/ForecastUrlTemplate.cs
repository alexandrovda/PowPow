using Core.Storage;
using Domain.Storage;

namespace Domain.Domain
{
    [CollectionName("forecastUrlTemplates")]
    public class ForecastUrlTemplate : IMongoStored
    {
        public string Id { get; set; }
        public string UrlTemplate { get; set; }
        public string Name { get; set; }
    }
}
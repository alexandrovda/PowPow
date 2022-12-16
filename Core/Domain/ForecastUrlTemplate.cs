using Core.Storage;

namespace Core.Domain
{
    [CollectionName("forecastUrlTemplates")]
    public class ForecastUrlTemplate : IMongoStored
    {
        public string Id { get; set; }
        public string UrlTemplate { get; set; }
        public string Name { get; set; }
    }
}
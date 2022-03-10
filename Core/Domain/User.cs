using System;
using Core.Storage;

namespace Core.Domain
{
    [CollectionName("users")]
    public class User : IMongoStored
    {
        public long TelegramId { get; set; }
        public string UserName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public bool Subscribed { get; set; }
        public DateTime? NextPowderDayNotificationUTC { get; set; }

        public int TimeZone { get; set; }
        public string Id { get; set; }
    }

    public class CollectionNameAttribute : Attribute
    {
        public CollectionNameAttribute(string collectionName)
        {
            CollectionName = collectionName;
        }

        public string CollectionName { get;}
    }
}
namespace Infrastructure;

public class Settings
{
    public Settings(string mongoDataBase, string mongoConnectionString, string rapidApiHost, string rapidApiApiKey)
    {
        MongoDataBase = mongoDataBase;
        MongoConnectionString = mongoConnectionString;
        RapidApiHost = rapidApiHost;
        RapidApiApiKey = rapidApiApiKey;
    }

    public string MongoDataBase { get; private set; }
    public string MongoConnectionString { get; private set; }
    public string RapidApiHost { get; private set; }
    public string RapidApiApiKey { get; private set; }
}
using Microsoft.Extensions.Configuration;

namespace Infrastructure;

public static class SettingsProvider
{
    public static Settings Get()
    {
        IConfiguration config = new ConfigurationBuilder()
            .AddJsonFile("secrets.json")
            .AddJsonFile("settings.json")
            .Build();
            
        var mongoConnectionString = config.GetRequiredSection("Mongo")["ConnectionString"];
        var mongoDataBase = config.GetRequiredSection("Settings")["MongoDataBase"];
        var rapidApiApiKey = config.GetRequiredSection("RapidApi")["ApiKey"];
        var RapidApiHost = config.GetRequiredSection("RapidApi")["RapidApiHost"];

        return new Settings(mongoDataBase, mongoConnectionString, RapidApiHost, rapidApiApiKey);
    }
}
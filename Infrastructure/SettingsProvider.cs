using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;

namespace Infrastructure;

public static class SettingsProvider
{
    public static Settings GetSettings()
    {
        return DeserializeObject<Settings>("settings.json");
    }
    
    public static Secrets GetSecrets()
    {
        return DeserializeObject<Secrets>("secrets.json");
    }

    private static T DeserializeObject<T>(string fileName)
    {
        var file = File.ReadAllText(fileName);
        var jsonSerializerSettings = new JsonSerializerSettings
        {
            Converters = { new StringEnumConverter(typeof(CamelCaseNamingStrategy)) }
        };
        return JsonConvert.DeserializeObject<T>(file, jsonSerializerSettings);
    }
}
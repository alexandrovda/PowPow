using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;

namespace Infrastructure;

public class SettingsProvider
{
    private readonly string _settingsFileName;
    private readonly string _secretsFileName;

    public SettingsProvider(string settingsFileName, string secretsFileName)
    {
        _settingsFileName = settingsFileName;
        _secretsFileName = secretsFileName;
    }

    public Settings GetSettings()
    {
        return DeserializeObject<Settings>(_settingsFileName);
    }
    
    public Secrets GetSecrets()
    {
        return DeserializeObject<Secrets>(_secretsFileName);
    }

    private static T DeserializeObject<T>(string fileName)
    {
        var file = File.ReadAllText(fileName);
        var jsonSerializerSettings = new JsonSerializerSettings
        {
            Converters = { new StringEnumConverter(typeof(CamelCaseNamingStrategy)) }
        };
        return JsonConvert.DeserializeObject<T>(file, jsonSerializerSettings)!;
    }
}
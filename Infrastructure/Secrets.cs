namespace Infrastructure;

public class Secrets
{
    public MongoSecrets? Mongo { get; set; }
    public RapidApiSecrets? RapidApi { get; set;}
    public TelegramSecrets? Telegram { get; set;}
}

public class MongoSecrets
{
    public string? ConnectionString { get; set;}
}

public class RapidApiSecrets
{
    public string? Host { get; set;}
    public string? ApiKey { get; set;}
}

public class TelegramSecrets
{
    public string? Token { get; set;}
}
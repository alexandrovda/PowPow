namespace Infrastructure;

public class Settings
{
    public MongoSettings? Mongo { get; set;}
    public SnowSettings? Snow { get; set; }
}

public class MongoSettings
{
    public string? DataBaseName { get; set;}
}

public class SnowSettings
{
    public int DesiredSnowCm { get; set;}
}

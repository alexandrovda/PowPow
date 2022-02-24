namespace Infrastructure;

public class Settings
{
    public MongoSettings Mongo { get; set;}
}

public class MongoSettings
{
    public string DataBaseName { get; set;}
}

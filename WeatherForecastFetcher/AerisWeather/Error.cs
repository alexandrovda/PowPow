namespace WeatherForecastFetcher.AerisWeather
{
    public class Error
    {
        public ErrorCode Code { get; set; }
        public string Description { get; set; }

        public override string ToString()
        {
            return $"Code: '{Code}', Description: '{Description}'";
        }
    }
}
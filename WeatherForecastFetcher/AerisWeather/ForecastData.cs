using System;
using Newtonsoft.Json;

namespace WeatherForecastFetcher.AerisWeather
{
    public class ForecastData
    {
        [JsonProperty("timestamp")]
        public int Timestamp { get; set; }

        [JsonProperty("validTime")]
        public DateTime ValidTime { get; set; }

        [JsonProperty("dateTimeISO")]
        public DateTime DateTimeIso { get; set; }

        [JsonProperty("maxTempC")]
        public int? MaxTempC { get; set; }

        [JsonProperty("maxTempF")]
        public int? MaxTempF { get; set; }

        [JsonProperty("minTempC")]
        public int? MinTempC { get; set; }

        [JsonProperty("minTempF")]
        public int? MinTempF { get; set; }

        [JsonProperty("avgTempC")]
        public int? AvgTempC { get; set; }

        [JsonProperty("avgTempF")]
        public int? AvgTempF { get; set; }

        [JsonProperty("tempC")]
        public int? TempC { get; set; }

        [JsonProperty("tempF")]
        public int? TempF { get; set; }

        [JsonProperty("maxFeelslikeC")]
        public int? MaxFeelslikeC { get; set; }

        [JsonProperty("maxFeelslikeF")]
        public int? MaxFeelslikeF { get; set; }

        [JsonProperty("minFeelslikeC")]
        public int? MinFeelslikeC { get; set; }

        [JsonProperty("minFeelslikeF")]
        public int? MinFeelslikeF { get; set; }

        [JsonProperty("avgFeelslikeC")]
        public int? AvgFeelslikeC { get; set; }

        [JsonProperty("avgFeelslikeF")]
        public int? AvgFeelslikeF { get; set; }

        [JsonProperty("feelslikeC")]
        public int? FeelslikeC { get; set; }

        [JsonProperty("feelslikeF")]
        public int FeelslikeF { get; set; }

        [JsonProperty("maxDewpointC")]
        public int? MaxDewpointC { get; set; }

        [JsonProperty("maxDewpointF")]
        public int? MaxDewpointF { get; set; }

        [JsonProperty("minDewpointC")]
        public int? MinDewpointC { get; set; }

        [JsonProperty("minDewpointF")]
        public int? MinDewpointF { get; set; }

        [JsonProperty("avgDewpointC")]
        public int? AvgDewpointC { get; set; }

        [JsonProperty("avgDewpointF")]
        public int? AvgDewpointF { get; set; }

        [JsonProperty("dewpointC")]
        public int? DewpointC { get; set; }

        [JsonProperty("dewpointF")]
        public int? DewpointF { get; set; }

        [JsonProperty("maxHumidity")]
        public int? MaxHumidity { get; set; }

        [JsonProperty("minHumidity")]
        public int? MinHumidity { get; set; }

        [JsonProperty("humidity")]
        public int? Humidity { get; set; }

        [JsonProperty("pop")]
        public int? Pop { get; set; }

        [JsonProperty("precipMM")]
        public decimal? PrecipMm { get; set; }

        [JsonProperty("precipIN")]
        public decimal? PrecipIn { get; set; }

        [JsonProperty("iceaccum")]
        public int? Iceaccum { get; set; }

        [JsonProperty("iceaccumMM")]
        public int? IceaccumMm { get; set; }

        [JsonProperty("iceaccumIN")]
        public int? IceaccumIn { get; set; }

        [JsonProperty("snowCM")]
        public decimal? SnowCm { get; set; }

        [JsonProperty("snowIN")]
        public decimal? SnowIn { get; set; }

        [JsonProperty("pressureMB")]
        public int? PressureMb { get; set; }

        [JsonProperty("pressureIN")]
        public decimal? PressureIn { get; set; }

        [JsonProperty("windDir")]
        public string WindDir { get; set; }

        [JsonProperty("windDirDEG")]
        public int? WindDirDeg { get; set; }

        [JsonProperty("windSpeedKTS")]
        public int? WindSpeedKts { get; set; }

        [JsonProperty("windSpeedKPH")]
        public int? WindSpeedKph { get; set; }

        [JsonProperty("windSpeedMPH")]
        public int? WindSpeedMph { get; set; }

        [JsonProperty("windGustKTS")]
        public int? WindGustKts { get; set; }

        [JsonProperty("windGustKPH")]
        public int? WindGustKph { get; set; }

        [JsonProperty("windGustMPH")]
        public int? WindGustMph { get; set; }

        [JsonProperty("windDirMax")]
        public string WindDirMax { get; set; }

        [JsonProperty("windDirMaxDEG")]
        public int? WindDirMaxDeg { get; set; }

        [JsonProperty("windSpeedMaxKTS")]
        public int? WindSpeedMaxKts { get; set; }

        [JsonProperty("windSpeedMaxKPH")]
        public int? WindSpeedMaxKph { get; set; }

        [JsonProperty("windSpeedMaxMPH")]
        public int? WindSpeedMaxMph { get; set; }

        [JsonProperty("windDirMin")]
        public string WindDirMin { get; set; }

        [JsonProperty("windDirMinDEG")]
        public int? WindDirMinDeg { get; set; }

        [JsonProperty("windSpeedMinKTS")]
        public int? WindSpeedMinKts { get; set; }

        [JsonProperty("windSpeedMinKPH")]
        public int? WindSpeedMinKph { get; set; }

        [JsonProperty("windSpeedMinMPH")]
        public int? WindSpeedMinMph { get; set; }

        [JsonProperty("windDir80m")]
        public string WindDir80M { get; set; }

        [JsonProperty("windDir80mDEG")]
        public int? WindDir80MDeg { get; set; }

        [JsonProperty("windSpeed80mKTS")]
        public int? WindSpeed80MKts { get; set; }

        [JsonProperty("windSpeed80mKPH")]
        public int? WindSpeed80MKph { get; set; }

        [JsonProperty("windSpeed80mMPH")]
        public int? WindSpeed80MMph { get; set; }

        [JsonProperty("windGust80mKTS")]
        public int? WindGust80MKts { get; set; }

        [JsonProperty("windGust80mKPH")]
        public int? WindGust80MKph { get; set; }

        [JsonProperty("windGust80mMPH")]
        public int? WindGust80MMph { get; set; }

        [JsonProperty("windDirMax80m")]
        public string WindDirMax80M { get; set; }

        [JsonProperty("windDirMax80mDEG")]
        public int? WindDirMax80MDeg { get; set; }

        [JsonProperty("windSpeedMax80mKTS")]
        public int? WindSpeedMax80MKts { get; set; }

        [JsonProperty("windSpeedMax80mKPH")]
        public int? WindSpeedMax80MKph { get; set; }

        [JsonProperty("windSpeedMax80mMPH")]
        public int? WindSpeedMax80MMph { get; set; }

        [JsonProperty("windDirMin80m")]
        public string WindDirMin80M { get; set; }

        [JsonProperty("windDirMin80mDEG")]
        public int? WindDirMin80MDeg { get; set; }

        [JsonProperty("windSpeedMin80mKTS")]
        public int? WindSpeedMin80MKts { get; set; }

        [JsonProperty("windSpeedMin80mKPH")]
        public int? WindSpeedMin80MKph { get; set; }

        [JsonProperty("windSpeedMin80mMPH")]
        public int? WindSpeedMin80MMph { get; set; }

        [JsonProperty("sky")]
        public int? Sky { get; set; }

        [JsonProperty("cloudsCoded")]
        public string CloudsCoded { get; set; }

        [JsonProperty("weather")]
        public string Weather { get; set; }

        [JsonProperty("weatherPrimary")]
        public string WeatherPrimary { get; set; }

        [JsonProperty("weatherPrimaryCoded")]
        public string WeatherPrimaryCoded { get; set; }

        [JsonProperty("icon")]
        public string Icon { get; set; }

        [JsonProperty("visibilityKM")]
        public decimal? VisibilityKm { get; set; }

        [JsonProperty("visibilityMI")]
        public decimal? VisibilityMi { get; set; }

        [JsonProperty("uvi")]
        public int? Uvi { get; set; }

        [JsonProperty("solradWM2")]
        public decimal? SolradWm2 { get; set; }

        [JsonProperty("solradMinWM2")]
        public decimal? SolradMinWm2 { get; set; }

        [JsonProperty("solradMaxWM2")]
        public decimal? SolradMaxWm2 { get; set; }

        [JsonProperty("isDay")]
        public bool? IsDay { get; set; }

        [JsonProperty("maxCoverage")]
        public string MaxCoverage { get; set; }

        [JsonProperty("sunrise")]
        public int? Sunrise { get; set; }

        [JsonProperty("sunset")]
        public int? Sunset { get; set; }

        [JsonProperty("sunriseISO")]
        public DateTime? SunriseIso { get; set; }

        [JsonProperty("sunsetISO")]
        public DateTime? SunsetIso { get; set; }
    }
}
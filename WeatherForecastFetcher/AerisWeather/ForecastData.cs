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
        public double? PrecipMM { get; set; }

        [JsonProperty("precipIN")]
        public double? PrecipIN { get; set; }

        [JsonProperty("iceaccum")]
        public int? Iceaccum { get; set; }

        [JsonProperty("iceaccumMM")]
        public int? IceaccumMM { get; set; }

        [JsonProperty("iceaccumIN")]
        public int? IceaccumIN { get; set; }

        [JsonProperty("snowCM")]
        public double? SnowCM { get; set; }

        [JsonProperty("snowIN")]
        public double? SnowIN { get; set; }

        [JsonProperty("pressureMB")]
        public int? PressureMB { get; set; }

        [JsonProperty("pressureIN")]
        public double? PressureIN { get; set; }

        [JsonProperty("windDir")]
        public string WindDir { get; set; }

        [JsonProperty("windDirDEG")]
        public int? WindDirDEG { get; set; }

        [JsonProperty("windSpeedKTS")]
        public int? WindSpeedKTS { get; set; }

        [JsonProperty("windSpeedKPH")]
        public int? WindSpeedKPH { get; set; }

        [JsonProperty("windSpeedMPH")]
        public int? WindSpeedMPH { get; set; }

        [JsonProperty("windGustKTS")]
        public int? WindGustKTS { get; set; }

        [JsonProperty("windGustKPH")]
        public int? WindGustKPH { get; set; }

        [JsonProperty("windGustMPH")]
        public int? WindGustMPH { get; set; }

        [JsonProperty("windDirMax")]
        public string WindDirMax { get; set; }

        [JsonProperty("windDirMaxDEG")]
        public int? WindDirMaxDEG { get; set; }

        [JsonProperty("windSpeedMaxKTS")]
        public int? WindSpeedMaxKTS { get; set; }

        [JsonProperty("windSpeedMaxKPH")]
        public int? WindSpeedMaxKPH { get; set; }

        [JsonProperty("windSpeedMaxMPH")]
        public int? WindSpeedMaxMPH { get; set; }

        [JsonProperty("windDirMin")]
        public string WindDirMin { get; set; }

        [JsonProperty("windDirMinDEG")]
        public int? WindDirMinDEG { get; set; }

        [JsonProperty("windSpeedMinKTS")]
        public int? WindSpeedMinKTS { get; set; }

        [JsonProperty("windSpeedMinKPH")]
        public int? WindSpeedMinKPH { get; set; }

        [JsonProperty("windSpeedMinMPH")]
        public int? WindSpeedMinMPH { get; set; }

        [JsonProperty("windDir80m")]
        public string WindDir80m { get; set; }

        [JsonProperty("windDir80mDEG")]
        public int? WindDir80mDEG { get; set; }

        [JsonProperty("windSpeed80mKTS")]
        public int? WindSpeed80mKTS { get; set; }

        [JsonProperty("windSpeed80mKPH")]
        public int? WindSpeed80mKPH { get; set; }

        [JsonProperty("windSpeed80mMPH")]
        public int? WindSpeed80mMPH { get; set; }

        [JsonProperty("windGust80mKTS")]
        public int? WindGust80mKTS { get; set; }

        [JsonProperty("windGust80mKPH")]
        public int? WindGust80mKPH { get; set; }

        [JsonProperty("windGust80mMPH")]
        public int? WindGust80mMPH { get; set; }

        [JsonProperty("windDirMax80m")]
        public string WindDirMax80m { get; set; }

        [JsonProperty("windDirMax80mDEG")]
        public int? WindDirMax80mDEG { get; set; }

        [JsonProperty("windSpeedMax80mKTS")]
        public int? WindSpeedMax80mKTS { get; set; }

        [JsonProperty("windSpeedMax80mKPH")]
        public int? WindSpeedMax80mKPH { get; set; }

        [JsonProperty("windSpeedMax80mMPH")]
        public int? WindSpeedMax80mMPH { get; set; }

        [JsonProperty("windDirMin80m")]
        public string WindDirMin80m { get; set; }

        [JsonProperty("windDirMin80mDEG")]
        public int? WindDirMin80mDEG { get; set; }

        [JsonProperty("windSpeedMin80mKTS")]
        public int? WindSpeedMin80mKTS { get; set; }

        [JsonProperty("windSpeedMin80mKPH")]
        public int? WindSpeedMin80mKPH { get; set; }

        [JsonProperty("windSpeedMin80mMPH")]
        public int? WindSpeedMin80mMPH { get; set; }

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
        public double? VisibilityKM { get; set; }

        [JsonProperty("visibilityMI")]
        public double? VisibilityMI { get; set; }

        [JsonProperty("uvi")]
        public int? Uvi { get; set; }

        [JsonProperty("solradWM2")]
        public double? SolradWM2 { get; set; }

        [JsonProperty("solradMinWM2")]
        public double? SolradMinWM2 { get; set; }

        [JsonProperty("solradMaxWM2")]
        public double? SolradMaxWM2 { get; set; }

        [JsonProperty("isDay")]
        public bool? IsDay { get; set; }

        [JsonProperty("maxCoverage")]
        public string MaxCoverage { get; set; }

        [JsonProperty("sunrise")]
        public int? Sunrise { get; set; }

        [JsonProperty("sunset")]
        public int? Sunset { get; set; }

        [JsonProperty("sunriseISO")]
        public DateTime? SunriseISO { get; set; }

        [JsonProperty("sunsetISO")]
        public DateTime? SunsetISO { get; set; }
    }
}
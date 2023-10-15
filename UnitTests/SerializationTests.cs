using FluentAssertions;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;
using NUnit.Framework;
using WeatherForecastFetcher.AerisWeather;

namespace UnitTests
{
    public class SerializationTests
    {
        private const string WeatherData = @"{'timestamp':1642212000,
                'validTime':'2022-01-15T07:00:00+05:00',
                'dateTimeISO':'2022-01-15T07:00:00+05:00',
                'maxTempC':-9,
                'maxTempF':16,
                'minTempC':-13,
                'minTempF':9,
                'avgTempC':-11,
                'avgTempF':13,
                'tempC':0,
                'tempF':0,
                'maxFeelslikeC':-16,
                'maxFeelslikeF':3,
                'minFeelslikeC':-22,
                'minFeelslikeF':-7,
                'avgFeelslikeC':-19,
                'avgFeelslikeF':-2,
                'feelslikeC':-21,
                'feelslikeF':-6,
                'maxDewpointC':-13,
                'maxDewpointF':8,
                'minDewpointC':-22,
                'minDewpointF':-8,
                'avgDewpointC':-17,
                'avgDewpointF':2,
                'dewpointC':-20,
                'dewpointF':-5,
                'maxHumidity':100,
                'minHumidity':93,
                'humidity':100,
                'pop':17,
                'precipMM':3.6,
                'precipIN':0.14,
                'iceaccum':0,
                'iceaccumMM':0,
                'iceaccumIN':0,
                'snowCM':6.06,
                'snowIN':2.39,
                'pressureMB':987,
                'pressureIN':29.13,
                'windDir':'SSE',
                'windDirDEG':152,
                'windSpeedKTS':2,
                'windSpeedKPH':4,
                'windSpeedMPH':2,
                'windGustKTS':22,
                'windGustKPH':41,
                'windGustMPH':25,
                'windDirMax':'ESE',
                'windDirMaxDEG':104,
                'windSpeedMaxKTS':10,
                'windSpeedMaxKPH':18,
                'windSpeedMaxMPH':11,
                'windDirMin':'SE',
                'windDirMinDEG':141,
                'windSpeedMinKTS':1,
                'windSpeedMinKPH':2,
                'windSpeedMinMPH':1,
                'windDir80m':'SSE',
                'windDir80mDEG':147,
                'windSpeed80mKTS':6,
                'windSpeed80mKPH':11,
                'windSpeed80mMPH':7,
                'windGust80mKTS':13,
                'windGust80mKPH':24,
                'windGust80mMPH':15,
                'windDirMax80m':'ESE',
                'windDirMax80mDEG':110,
                'windSpeedMax80mKTS':13,
                'windSpeedMax80mKPH':24,
                'windSpeedMax80mMPH':15,
                'windDirMin80m':'SE',
                'windDirMin80mDEG':145,
                'windSpeedMin80mKTS':3,
                'windSpeedMin80mKPH':6,
                'windSpeedMin80mMPH':4,
                'sky':74,
                'cloudsCoded':'BK',
                'weather':'Mostly Cloudy with Light Snow Showers',
                'weatherPrimary':'Snow Showers',
                'weatherPrimaryCoded':':VL:SW',
                'icon':'flurries.png',
                'visibilityKM':4.5048,
                'visibilityMI':2.8,
                'uvi':0,
                'solradWM2':194,
                'solradMinWM2':0,
                'solradMaxWM2':51,
                'isDay':true,
                'maxCoverage':'',
                'sunrise':1642220990,
                'sunset':1642247347,
                'sunriseISO':'2022-01-15T09:29:50+05:00',
                'sunsetISO':'2022-01-15T16:49:07+05:00'
            }";

        private const string ErrorResponse =@"
        {
            'success':false, 'error':{'code':'invalid_location', 'description':'The requested location was not found.'},
            'response':[]
        }";

        [Test]
        public void ShouldDeserializeWeatherData()
        {
            var result = JsonConvert.DeserializeObject<ForecastData>(WeatherData);
            result!.CloudsCoded.Should().Be("BK");
        }
        
        [Test]
        public void ShouldDeserializeAerisWeatherErrorResponse()
        {
            var settings = new JsonSerializerSettings
            {
                Converters = { new StringEnumConverter(typeof(SnakeCaseNamingStrategy)) },
            };
            var result = JsonConvert.DeserializeObject<AerisResponse<ForecastData>>(ErrorResponse, settings);
            result.Error.Code.Should().Be(ErrorCode.InvalidLocation);
        }
    }
}
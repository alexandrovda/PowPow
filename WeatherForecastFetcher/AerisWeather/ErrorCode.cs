using Newtonsoft.Json;

namespace WeatherForecastFetcher.AerisWeather
{
    public enum ErrorCode
    {
        WarnDeprecated,	        //The request is using deprecated functionality or the response has changed. The API was able to handle the request without errors, so only a warning was issued.
        WarnInvalidParam,	    //A provided parameter was used improperly or your subscription level does not allow access to the parameter and it was removed. If a parameter was removed from the request, the response will return the same data as if that parameter was not used initially with the request.
        WarnLocation,	        //A complete location was not provided, so the API made some assumptions. Often seen if a state/province is not provided for US or Canadian location. For example: Atlanta,US or Toronto, CA.
        WarnNoData,	            //The request did not return any data.
        
        Deprecated,	            //The request is using deprecated functionality, or the response has changed.
        InsufficientScope,      //Valid OAuth credentials were provided, but the user is not allowed access to the data due to privacy restrictions or account level.
        InternalError,	        //An internal error occurred during the request, but don't worry, our development team has been notified of the error.
        InvalidClient,	        //Either no OAuth credentials were provided, or the provided client_id and/or client_secret are invalid.
        InvalidCoordinate,	    //The coordinate or series of coordinates provided with the request are invalid.
        
        InvalidId,	            //The id provided with the request is invalid.

        InvalidLocation,	    //The location used in the request is invalid or not found in the database.
        InvalidQuery,	        //The query provided with the request is invalid.
        InvalidRequest,	        //The requested endpoint or action is invalid and not supported.
        MaxhitsDaily,	        //You have reached your maximum daily access limit for your account. Further API accesses will receive this error, until the daily count resets at 00 UTC (midnight UTC)
        UnauthorizedNamespace,	//Valid OAuth credentials were provided, the request originated from a domain or application outside of the allowed scope the client was registered with.
    }
}
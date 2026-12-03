using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Http;

namespace amazon.mvc.ui.Middleware;

public sealed class GeoLocationMiddleware
{
    private const string ItemKey = "UserGeolocation";
    private readonly RequestDelegate _next;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<GeoLocationMiddleware> _logger;

    public GeoLocationMiddleware(
        RequestDelegate next,
        IHttpClientFactory httpClientFactory,
        ILogger<GeoLocationMiddleware> logger)
    {
        _next = next;
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var ipAddress = GetClientIpAddress(context);

        if (ipAddress is not null && !IPAddress.IsLoopback(ipAddress))
        {
            try
            {
                var client = _httpClientFactory.CreateClient("GeoLocation");
                var location = await client.GetFromJsonAsync<GeoLocationResponse>(
                    $"{ipAddress}/json/",
                    context.RequestAborted);

                if (location is not null && !string.Equals(location.Error, "true", StringComparison.OrdinalIgnoreCase))
                {
                    var userLocation = new UserGeolocation(
                        ipAddress.ToString(),
                        location.CountryCode,
                        location.CountryName,
                        location.Region,
                        location.City,
                        location.Latitude,
                        location.Longitude);

                    context.Items[ItemKey] = userLocation;

                    _logger.LogInformation(
                        "Request geolocated to {Country}, {Region}, {City}; Latitude={Latitude}, Longitude={Longitude}; Path={Path}",
                        userLocation.CountryCode,
                        userLocation.Region,
                        userLocation.City,
                        userLocation.Latitude,
                        userLocation.Longitude,
                        context.Request.Path);
                }
            }
            catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                // Geolocation is optional and must not prevent the request from completing.
                _logger.LogWarning(exception, "Unable to geolocate the request IP address.");
            }
        }

        await _next(context);
    }

    private static IPAddress? GetClientIpAddress(HttpContext context)
    {
        // Forwarded headers must only be enabled when a trusted proxy is configured.
        return context.Connection.RemoteIpAddress;
    }

    private sealed class GeoLocationResponse
    {
        [JsonPropertyName("country_code")]
        public string? CountryCode { get; set; }

        [JsonPropertyName("country_name")]
        public string? CountryName { get; set; }

        [JsonPropertyName("region")]
        public string? Region { get; set; }

        [JsonPropertyName("city")]
        public string? City { get; set; }

        [JsonPropertyName("latitude")]
        public decimal? Latitude { get; set; }

        [JsonPropertyName("longitude")]
        public decimal? Longitude { get; set; }

        [JsonPropertyName("error")]
        public string? Error { get; set; }
    }
}

public sealed record UserGeolocation(
    string IpAddress,
    string? CountryCode,
    string? CountryName,
    string? Region,
    string? City,
    decimal? Latitude,
    decimal? Longitude);

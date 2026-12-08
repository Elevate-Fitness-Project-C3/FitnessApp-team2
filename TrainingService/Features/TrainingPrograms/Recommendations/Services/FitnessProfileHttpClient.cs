using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using TrainingService.Features.TrainingPrograms.Recommendations.DTOs;
using TrainingService.Features.TrainingPrograms.Recommendations.Exceptions;

namespace TrainingService.Features.TrainingPrograms.Recommendations.Services;

public sealed class FitnessProfileHttpClient : IFitnessProfileClient
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly HttpClient _httpClient;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly string _profileEndpoint;
    private readonly ILogger<FitnessProfileHttpClient> _logger;

    public FitnessProfileHttpClient(
        HttpClient httpClient,
        IHttpContextAccessor httpContextAccessor,
        IConfiguration configuration,
        ILogger<FitnessProfileHttpClient> logger)
    {
        _httpClient = httpClient;
        _httpContextAccessor = httpContextAccessor;
        _profileEndpoint = configuration["Services:FitnessProfile:ProfileEndpoint"] ?? "/api/fitness-profile/me";
        _logger = logger;
    }

    public async Task<UserFitnessPreferencesDto?> GetAuthorizedUserPreferencesAsync(CancellationToken cancellationToken = default)
    {
        var authHeader = _httpContextAccessor.HttpContext?.Request.Headers.Authorization.ToString();
        if (string.IsNullOrWhiteSpace(authHeader) ||
            !authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            throw new UnauthorizedAccessException("A valid Bearer token is required to retrieve your fitness profile.");
        }

        using var request = new HttpRequestMessage(HttpMethod.Get, _profileEndpoint);
        request.Headers.TryAddWithoutValidation("Authorization", authHeader);

        HttpResponseMessage response;
        try
        {
            response = await _httpClient.SendAsync(request, cancellationToken);
        }
        catch (OperationCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogWarning(ex, "Timed out calling FitnessProfileService at {Endpoint}.", _profileEndpoint);
            throw new FitnessProfileUnavailableException("Fitness Profile Service timed out while retrieving your profile.", ex);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "Failed to reach FitnessProfileService at {Endpoint}.", _profileEndpoint);
            throw new FitnessProfileUnavailableException("Fitness Profile Service is currently unavailable.", ex);
        }

        using (response)
        {
            if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
            {
                throw new UnauthorizedAccessException("You are not authorized to access this fitness profile.");
            }

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning(
                    "FitnessProfileService returned status {StatusCode} from {Endpoint}.",
                    (int)response.StatusCode,
                    _profileEndpoint);

                throw new FitnessProfileUnavailableException(
                    $"Fitness Profile Service returned an unexpected status code ({(int)response.StatusCode}).");
            }

            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            if (string.IsNullOrWhiteSpace(content))
            {
                return null;
            }

            return DeserializePreferences(content);
        }
    }

    internal static UserFitnessPreferencesDto? DeserializePreferences(string json)
    {
        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;

        if (root.ValueKind != JsonValueKind.Object)
        {
            return null;
        }

        // Support FitnessProfileService EndpointResponse<T> envelope ({ success, statusCode, data: { ... } })
        // as well as direct unwrapped profile payloads.
        foreach (var property in root.EnumerateObject())
        {
            if (string.Equals(property.Name, "data", StringComparison.OrdinalIgnoreCase))
            {
                if (property.Value.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined)
                {
                    return null;
                }

                return property.Value.Deserialize<UserFitnessPreferencesDto>(JsonOptions);
            }
        }

        return root.Deserialize<UserFitnessPreferencesDto>(JsonOptions);
    }
}

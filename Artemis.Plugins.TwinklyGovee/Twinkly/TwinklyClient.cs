using System;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using Serilog;

namespace Artemis.Plugins.TwinklyGovee.Twinkly;

public sealed class TwinklyClient : IDisposable
{
    private readonly HttpClient _httpClient;
    private readonly ILogger _logger;
    private readonly JsonSerializerOptions _serializerOptions;

    public TwinklyClient(string ipAddress, ILogger logger)
    {
        _logger = logger;
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri($"http://{ipAddress}"),
            Timeout = TimeSpan.FromSeconds(5)
        };
        _serializerOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true
        };
    }

    public async Task<TwinklySession> LoginAsync(CancellationToken cancellationToken)
    {
        var challengeBytes = RandomNumberGenerator.GetBytes(32);
        var challenge = Convert.ToBase64String(challengeBytes);
        var payload = JsonSerializer.Serialize(new LoginRequest { Challenge = challenge }, _serializerOptions);
        using var content = new StringContent(payload, Encoding.UTF8, "application/json");
        using var response = await _httpClient.PostAsync("/xled/v1/login", content, cancellationToken).ConfigureAwait(false);
        var body = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();

        var login = JsonSerializer.Deserialize<LoginResponse>(body, _serializerOptions);
        if (login == null || login.Code != 1000 || string.IsNullOrWhiteSpace(login.AuthenticationToken))
            throw new InvalidOperationException("Twinkly login failed.");

        var tokenBytes = Convert.FromBase64String(login.AuthenticationToken);
        var expiresAt = DateTimeOffset.UtcNow.AddSeconds(login.AuthenticationTokenExpiresIn);
        return new TwinklySession(login.AuthenticationToken, tokenBytes, login.ChallengeResponse, expiresAt);
    }

    public async Task VerifyAsync(string token, string? challengeResponse, CancellationToken cancellationToken)
    {
        var payload = JsonSerializer.Serialize(new VerifyRequest { ChallengeResponse = challengeResponse }, _serializerOptions);
        using var request = new HttpRequestMessage(HttpMethod.Post, "/xled/v1/verify");
        request.Headers.Add("X-Auth-Token", token);
        request.Content = new StringContent(payload, Encoding.UTF8, "application/json");
        using var response = await _httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);
        var body = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();

        var verify = JsonSerializer.Deserialize<VerifyResponse>(body, _serializerOptions);
        if (verify == null || verify.Code != 1000)
            throw new InvalidOperationException("Twinkly token verification failed.");
    }

    public async Task<TwinklyGestalt> GetGestaltAsync(CancellationToken cancellationToken)
    {
        using var response = await _httpClient.GetAsync("/xled/v1/gestalt", cancellationToken).ConfigureAwait(false);
        var body = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();

        var gestalt = JsonSerializer.Deserialize<TwinklyGestalt>(body, _serializerOptions);
        if (gestalt == null || gestalt.Code != 1000)
            throw new InvalidOperationException("Twinkly gestalt request failed.");

        return gestalt;
    }

    public async Task SetModeAsync(string token, string mode, CancellationToken cancellationToken)
    {
        var payload = JsonSerializer.Serialize(new LedModeRequest { Mode = mode }, _serializerOptions);
        using var request = new HttpRequestMessage(HttpMethod.Post, "/xled/v1/led/mode");
        request.Headers.Add("X-Auth-Token", token);
        request.Content = new StringContent(payload, Encoding.UTF8, "application/json");
        using var response = await _httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);
        var body = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();

        var result = JsonSerializer.Deserialize<CodeResponse>(body, _serializerOptions);
        if (result == null || result.Code != 1000)
            _logger.Warning("Twinkly LED mode request returned code {Code}.", result?.Code);
    }

    public void Dispose()
    {
        _httpClient.Dispose();
    }

    private sealed class LoginRequest
    {
        [JsonPropertyName("challenge")]
        public string Challenge { get; set; } = string.Empty;
    }

    private sealed class VerifyRequest
    {
        [JsonPropertyName("challenge-response")]
        public string? ChallengeResponse { get; set; }
    }

    private sealed class LedModeRequest
    {
        [JsonPropertyName("mode")]
        public string Mode { get; set; } = "rt";
    }

    private sealed class LoginResponse
    {
        [JsonPropertyName("authentication_token")]
        public string? AuthenticationToken { get; set; }

        [JsonPropertyName("authentication_token_expires_in")]
        public int AuthenticationTokenExpiresIn { get; set; }

        [JsonPropertyName("challenge-response")]
        public string? ChallengeResponse { get; set; }

        [JsonPropertyName("code")]
        public int Code { get; set; }
    }

    private sealed class VerifyResponse
    {
        [JsonPropertyName("code")]
        public int Code { get; set; }
    }

    private sealed class CodeResponse
    {
        [JsonPropertyName("code")]
        public int Code { get; set; }
    }
}

public sealed class TwinklySession
{
    public TwinklySession(string token, byte[] tokenBytes, string? challengeResponse, DateTimeOffset expiresAt)
    {
        Token = token;
        TokenBytes = tokenBytes;
        ChallengeResponse = challengeResponse;
        ExpiresAt = expiresAt;
    }

    public string Token { get; }
    public byte[] TokenBytes { get; }
    public string? ChallengeResponse { get; }
    public DateTimeOffset ExpiresAt { get; }
}

public sealed class TwinklyGestalt
{
    [JsonPropertyName("number_of_led")]
    public int NumberOfLed { get; set; }

    [JsonPropertyName("led_profile")]
    public string? LedProfile { get; set; }

    [JsonPropertyName("code")]
    public int Code { get; set; }
}

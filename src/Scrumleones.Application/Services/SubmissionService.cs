using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Scrumleones.Application.Models;
using Scrumleones.Application.Utilities;

namespace Scrumleones.Application.Services;

public class SubmissionService : ISubmissionService
{
    private readonly HttpClient _httpClient;
    private readonly AppSettings _settings;
    private readonly ILogger<SubmissionService> _logger;

    public SubmissionService(
        HttpClient httpClient,
        IOptions<AppSettings> settings,
        ILogger<SubmissionService> logger)
    {
        _httpClient = httpClient;
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task<SubmissionResponse> SubmitAsync(SubmissionRequest request)
    {
        string endpoint = _settings.SubmissionEndpoint;

        try
        {
            string json = JsonSerializer.Serialize(request, JsonSettings.SerializerOptions);
            StringContent content = new(json, System.Text.Encoding.UTF8, "application/json");

            HttpResponseMessage response = await _httpClient.PostAsync(endpoint, content);
            string responseBody = await response.Content.ReadAsStringAsync();

            SubmissionResponse? result = JsonSerializer.Deserialize<SubmissionResponse>(responseBody, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return result ?? new SubmissionResponse { Success = false, Message = "Invalid response from server" };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to submit to {Endpoint}", endpoint);
            return new SubmissionResponse
            {
                Success = false,
                Message = $"Submission failed: {ex.Message}"
            };
        }
    }
}

using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Scrumleones.Application.Models;

namespace Scrumleones.Application.Services;

public class TemplateService : ITemplateService
{
    private readonly AppSettings _settings;
    private readonly HttpClient _httpClient;
    private readonly ILogger<TemplateService> _logger;

    public TemplateService(
        IOptions<AppSettings> settings,
        HttpClient httpClient,
        ILogger<TemplateService> logger)
    {
        _settings = settings.Value;
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<ReportTemplate> LoadTemplateAsync()
    {
        string templatePath = _settings.TemplatePath;

        try
        {
            if (templatePath.StartsWith("http", StringComparison.OrdinalIgnoreCase))
            {
                string json = await _httpClient.GetStringAsync(templatePath);
                ReportTemplate? template = JsonSerializer.Deserialize<ReportTemplate>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                return template ?? new ReportTemplate();
            }

            if (File.Exists(templatePath))
            {
                string json = await File.ReadAllTextAsync(templatePath);
                ReportTemplate? template = JsonSerializer.Deserialize<ReportTemplate>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                return template ?? new ReportTemplate();
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to load template from {Path}, using defaults", templatePath);
        }

        return new ReportTemplate();
    }
}

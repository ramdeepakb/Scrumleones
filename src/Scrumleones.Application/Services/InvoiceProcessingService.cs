using System.Text.Json;
using Microsoft.Extensions.Options;
using Scrumleones.Application.Models;
using Scrumleones.Application.Utilities;
using Scrumleones.Data.Interceptors;

namespace Scrumleones.Application.Services;

public class InvoiceProcessingService : IInvoiceProcessingService
{
    private readonly IReportService _reportService;
    private readonly IQueryCounter _queryCounter;
    private readonly AppSettings _settings;

    public InvoiceProcessingService(
        IReportService reportService,
        IQueryCounter queryCounter,
        IOptions<AppSettings> settings)
    {
        _reportService = reportService;
        _queryCounter = queryCounter;
        _settings = settings.Value;
    }

    public async Task<SubmissionRequest> ProcessAndPrepareSubmissionAsync()
    {
        _queryCounter.Reset();

        InvoiceReport report = await _reportService.GenerateReportAsync();

        int queryCount = _queryCounter.Count;

        string resultJson = JsonSerializer.Serialize(report, JsonSettings.SerializerOptions);
        string crc = Crc32Calculator.Compute(resultJson);

        return new SubmissionRequest
        {
            Guid = _settings.CandidateGuid,
            Result = report,
            Crc = crc,
            QueryCount = queryCount
        };
    }
}

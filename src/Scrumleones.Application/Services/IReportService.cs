using Scrumleones.Application.Models;

namespace Scrumleones.Application.Services;

public interface IReportService
{
    Task<InvoiceReport> GenerateReportAsync();
}

using Scrumleones.Application.Models;

namespace Scrumleones.Application.Services;

public interface IInvoiceProcessingService
{
    Task<SubmissionRequest> ProcessAndPrepareSubmissionAsync();
}

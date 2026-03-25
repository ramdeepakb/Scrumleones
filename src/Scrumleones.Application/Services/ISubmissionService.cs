using Scrumleones.Application.Models;

namespace Scrumleones.Application.Services;

public interface ISubmissionService
{
    Task<SubmissionResponse> SubmitAsync(SubmissionRequest request);
}

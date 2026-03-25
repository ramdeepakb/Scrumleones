using Scrumleones.Application.Models;

namespace Scrumleones.Application.Services;

public interface ITemplateService
{
    Task<ReportTemplate> LoadTemplateAsync();
}

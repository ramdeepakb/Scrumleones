namespace Scrumleones.Application.Models;

public class AppSettings
{
    public string CandidateGuid { get; set; } = string.Empty;
    public string SubmissionEndpoint { get; set; } = string.Empty;
    public int MaxItemsPerPage { get; set; }
    public string TemplatePath { get; set; } = string.Empty;
}

namespace Scrumleones.Application.Models;

public class SubmissionRequest
{
    public string Guid { get; set; } = string.Empty;
    public InvoiceReport Result { get; set; } = new();
    public string Crc { get; set; } = string.Empty;
    public int QueryCount { get; set; }
}

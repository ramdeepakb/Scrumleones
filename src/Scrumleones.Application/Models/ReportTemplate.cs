namespace Scrumleones.Application.Models;

public class ReportTemplate
{
    public string ReportTitle { get; set; } = "Report";
    public string Currency { get; set; } = "USD";
    public string DateFormat { get; set; } = "MM/dd/yyyy";
    public bool IncludeVendorDetails { get; set; } = false;
    public bool IncludePurchaseOrderLines { get; set; } = false;
    public List<string> SummaryFields { get; set; } = ["totalInvoices", "totalAmount", "totalVendors", "totalPurchaseOrders"];
}

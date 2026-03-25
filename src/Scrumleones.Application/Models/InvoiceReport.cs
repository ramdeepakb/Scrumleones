namespace Scrumleones.Application.Models;

public class InvoiceReport
{
    public string Currency { get; set; } = string.Empty;
    public List<VendorSummary> Vendors { get; set; } = [];
    public List<PurchaseOrderDetail> PurchaseOrders { get; set; } = [];
    public List<InvoiceDetail> Invoices { get; set; } = [];
    public ReportSummary Summary { get; set; } = new();
}

public class VendorSummary
{
    public int VendorId { get; set; }
    public string VendorName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public int InvoiceCount { get; set; }
    public decimal TotalAmount { get; set; }
}

public class PurchaseOrderDetail
{
    public int PurchaseOrderId { get; set; }
    public int VendorId { get; set; }
    public DateTime OrderDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public List<PurchaseOrderLineDetail> Lines { get; set; } = [];
}

public class PurchaseOrderLineDetail
{
    public int LineId { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
}

public class InvoiceDetail
{
    public int InvoiceId { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public int VendorId { get; set; }
    public int PurchaseOrderId { get; set; }
    public DateTime InvoiceDate { get; set; }
    public DateTime DueDate { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = string.Empty;
}

public class ReportSummary
{
    public int? TotalVendors { get; set; }
    public int? TotalPurchaseOrders { get; set; }
    public int? TotalInvoices { get; set; }
    public decimal? TotalAmount { get; set; }
}

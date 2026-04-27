namespace Scrumleones.Data.Entities;

public class Invoice
{
    public int InvoiceId { get; set; }
    public int PurchaseOrderId { get; set; }
    public int VendorId { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public DateTime InvoiceDate { get; set; }
    public DateTime DueDate { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = string.Empty;

    public virtual PurchaseOrder PurchaseOrder { get; set; } = null!;
    public virtual Vendor Vendor { get; set; } = null!;
}

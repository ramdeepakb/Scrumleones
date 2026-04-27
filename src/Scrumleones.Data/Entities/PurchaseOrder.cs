namespace Scrumleones.Data.Entities;

public class PurchaseOrder
{
    public int PurchaseOrderId { get; set; }
    public int VendorId { get; set; }
    public DateTime OrderDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }

    public virtual Vendor Vendor { get; set; } = null!;
    public virtual ICollection<PurchaseOrderLine> Lines { get; set; } = [];
    public virtual ICollection<Invoice> Invoices { get; set; } = [];
}

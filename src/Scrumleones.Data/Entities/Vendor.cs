namespace Scrumleones.Data.Entities;

public class Vendor
{
    public int VendorId { get; set; }
    public string Vendor_name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Address { get; set; }

    public virtual ICollection<PurchaseOrder> PurchaseOrders { get; set; } = [];
    public virtual ICollection<Invoice> Invoices { get; set; } = [];
}

using Microsoft.EntityFrameworkCore;
using Scrumleones.Data.Entities;

namespace Scrumleones.Data.Repositories;

public class InvoiceRepository : IInvoiceRepository
{
    private readonly ScrumContext _context;

    public InvoiceRepository(ScrumContext context)
    {
        _context = context;
    }

    public async Task<List<Invoice>> GetAllAsync()
    {
        return await _context.Invoices
            .Include(i => i.Vendor)
            .Include(i => i.PurchaseOrder)
            .ToListAsync();
    }

    public async Task<List<Vendor>> GetAllVendorsAsync()
    {
        return await _context.Vendors.AsNoTracking().OrderBy(v => v.VendorId).ToListAsync();
    }

    public async Task<List<Product>> GetAllProductsAsync()
    {
        return await _context.Products.AsNoTracking().OrderBy(p=> p.ProductId).ToListAsync();
    }
}

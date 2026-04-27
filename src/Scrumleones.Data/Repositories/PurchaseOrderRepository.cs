using Microsoft.EntityFrameworkCore;
using Scrumleones.Data.Entities;

namespace Scrumleones.Data.Repositories;

public class PurchaseOrderRepository : IPurchaseOrderRepository
{
    private readonly ScrumContext _context;

    public PurchaseOrderRepository(ScrumContext context)
    {
        _context = context;
    }

    public async Task<List<PurchaseOrder>> GetAllWithDetailsAsync()
    {
        return await _context.PurchaseOrders.AsNoTracking().OrderBy(po => po.PurchaseOrderId)
            .Include(po => po.Vendor)
            .ToListAsync();
    }
}

using Scrumleones.Data.Entities;

namespace Scrumleones.Data.Repositories;

public interface IPurchaseOrderRepository
{
    Task<List<PurchaseOrder>> GetAllWithDetailsAsync();
}

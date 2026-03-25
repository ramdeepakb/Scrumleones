using Scrumleones.Data.Entities;

namespace Scrumleones.Data.Repositories;

public interface IInvoiceRepository
{
    Task<List<Invoice>> GetAllAsync();
    Task<List<Vendor>> GetAllVendorsAsync();
    Task<List<Product>> GetAllProductsAsync();
}

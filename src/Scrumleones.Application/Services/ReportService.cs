using Microsoft.Extensions.Options;
using Scrumleones.Application.Models;
using Scrumleones.Data.Entities;
using Scrumleones.Data.Repositories;

namespace Scrumleones.Application.Services;

public class ReportService : IReportService
{
    private readonly IInvoiceRepository _invoiceRepository;
    private readonly IPurchaseOrderRepository _purchaseOrderRepository;
    private readonly ITemplateService _templateService;
    private readonly AppSettings _settings;

    public ReportService(
        IInvoiceRepository invoiceRepository,
        IPurchaseOrderRepository purchaseOrderRepository,
        ITemplateService templateService,
        IOptions<AppSettings> settings)
    {
        _invoiceRepository = invoiceRepository;
        _purchaseOrderRepository = purchaseOrderRepository;
        _templateService = templateService;
        _settings = settings.Value;
    }

    public async Task<InvoiceReport> GenerateReportAsync()
    {
        ReportTemplate template = await _templateService.LoadTemplateAsync();

        int maxItems = _settings.MaxItemsPerPage;

        List<Vendor> vendors = await _invoiceRepository.GetAllVendorsAsync();
        List<Invoice> invoices = await _invoiceRepository.GetAllAsync();
        List<PurchaseOrder> purchaseOrders = await _purchaseOrderRepository.GetAllWithDetailsAsync();

        purchaseOrders = purchaseOrders.Take(maxItems).ToList();
        invoices = invoices.Take(maxItems).ToList();

        InvoiceReport report = new()
        {
            Currency = template.Currency
        };
        var invoiceGroups = invoices
        .GroupBy(i => i.VendorId)
        .ToDictionary(g => g.Key, g => new
        {
            Count = g.Count(),
            Total = g.Sum(i => (decimal)i.TotalAmount)
        });

    report.Vendors = vendors.Select(v =>
    {
        invoiceGroups.TryGetValue(v.VendorId, out var data);

        return new VendorSummary
        {
            VendorId = v.VendorId,
            VendorName = v.Vendor_name,
            Email = template.IncludeVendorDetails ? v.Email : null,
            InvoiceCount = data?.Count ?? 0,
            TotalAmount = data?.Total ?? 0
        };
    }).ToList();


        report.PurchaseOrders = purchaseOrders.Select(po => new PurchaseOrderDetail
        {
            PurchaseOrderId = po.PurchaseOrderId,
            VendorId = po.VendorId,
            OrderDate = po.OrderDate,
            Status = po.Status,
            TotalAmount = po.TotalAmount,
            Lines = template.IncludePurchaseOrderLines
                ? po.Lines.Select(l => new PurchaseOrderLineDetail
                {
                    LineId = l.LineId,
                    ProductId = l.ProductId,
                    ProductName = l.Product?.Name ?? string.Empty,
                    Quantity = l.Quantity,
                    UnitPrice = l.UnitPrice,
                    LineTotal = l.LineTotal
                }).ToList()
                : []
        }).ToList();

        report.Invoices = invoices.Select(i => new InvoiceDetail
        {
            InvoiceId = i.InvoiceId,
            InvoiceNumber = i.InvoiceNumber,
            VendorId = i.VendorId,
            PurchaseOrderId = i.PurchaseOrderId,
            InvoiceDate = i.InvoiceDate,
            DueDate = i.DueDate,
            TotalAmount = i.TotalAmount,
            Status = i.Status
        }).ToList();

        report.Summary = BuildSummary(template, vendors, purchaseOrders, invoices);

        return report;
    }

    private static ReportSummary BuildSummary(
        ReportTemplate template,
        List<Vendor> vendors,
        List<PurchaseOrder> purchaseOrders,
        List<Invoice> invoices)
    {
        ReportSummary summary = new();
        List<string> fields = template.SummaryFields;

        if (fields.Contains("totalVendors"))
            summary.TotalVendors = vendors.Count;

        if (fields.Contains("totalPurchaseOrders"))
            summary.TotalPurchaseOrders = purchaseOrders.Count;

        if (fields.Contains("totalInvoices"))
            summary.TotalInvoices = invoices.Count;

        if (fields.Contains("totalAmount"))
            summary.TotalAmount = invoices.Sum(i => (decimal)i.TotalAmount);

        return summary;
    }
}

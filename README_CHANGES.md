# Scrumleones - Change Summary

This file explains what was changed, and the resutls provided.

## Main Issues Resolved

- Submit button in UI was not actually calling backend submit endpoint. - resolved
- Backend submit endpoint had dependency-injection wiring issues. - resolved
- Report payload fields had schema mismatches (`VendorName` vs `Vendor_name`). - resolved
- Amount fields used `int` where decimal precision was needed. - resolved
- Template source path was not using the interviewer template URL. - resolved
- Query performance and deterministic ordering improved.

## File-wise Changes

| `clients/scrumleones-ui/src/app/pages/report/report.component.ts` | Added `subscribe(...)` in `submitReport()` and handled success/error states with snackbar messages. | Without `subscribe`, Angular `HttpClient` request was never executed, so submit endpoint was not called. |
| `src/Scrumleones.Web/Endpoints/ReportEndpoints.cs` | Updated submit endpoint parameters to `[FromServices]` for explicit service binding. | Ensures service resolution is explicit and stable for submit flow in Minimal API binding. |
| `src/Scrumleones.Web/Program.cs` | Added `builder.Services.AddScoped<IInvoiceProcessingService, InvoiceProcessingService>();` | Fixed missing DI registration for processing service used by `/api/report/submit`. |
| `src/Scrumleones.Web/appsettings.json` | Filled `DefaultConnection`, `CandidateGuid`, and changed `TemplatePath` to interviewer URL. | Resolved invalid/empty runtime configuration and ensured correct template contract source. |
| `src/Scrumleones.Application/Services/ReportService.cs` | Replaced repeated invoice filtering per vendor with grouped dictionary lookup; changed vendor name mapping to `Vendor_name`. | Fixed schema mismatch and improved performance by avoiding repeated LINQ scans per vendor. |
| `src/Scrumleones.Data/Repositories/InvoiceRepository.cs` | Added `AsNoTracking()` and `OrderBy(...)` for vendors/products queries. | Reduced EF tracking overhead and made results deterministic. |
| `src/Scrumleones.Data/Repositories/PurchaseOrderRepository.cs` | Added `AsNoTracking()` and `OrderBy(...)` before materialization. | Improved read performance and stable ordering for report generation. |
| `src/Scrumleones.Data/Entities/Vendor.cs` | Renamed mapped property to `Vendor_name`. | Matched DB column naming used in current schema to avoid wrong/empty vendor names. |
| `src/Scrumleones.Data/Entities/Invoice.cs` | Changed `TotalAmount` from `int` to `decimal`. | Fixed precision mismatch for invoice totals and report accuracy. |
| `src/Scrumleones.Data/Entities/PurchaseOrder.cs` | Changed `TotalAmount` from `int` to `decimal`. | Fixed precision mismatch for purchase-order totals and report accuracy. |
| `src/Scrumleones.Application/Models/ReportTemplate.cs` | Expanded default `SummaryFields` to include vendor and purchase-order totals. | Ensured full summary data is available when fallback/default template is used. |

## Net Result

- Submit flow now triggers correctly from UI.
- Backend service resolution for submit path is configured.
- Report generation is more accurate and more performant.

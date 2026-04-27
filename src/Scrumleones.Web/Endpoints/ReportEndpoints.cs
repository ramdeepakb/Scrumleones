using Microsoft.AspNetCore.Mvc;
using Scrumleones.Application.Models;
using Scrumleones.Application.Services;

namespace Scrumleones.Web.Endpoints;

public static class ReportEndpoints
{
    public static void MapReportEndpoints(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup("/api/report").WithTags("Report");

        group.MapGet("/preview", async (IReportService reportService) =>
        {
            InvoiceReport report = await reportService.GenerateReportAsync();
            return Results.Ok(report);
        })
        .WithName("PreviewReport")
        .Produces<InvoiceReport>();

        group.MapPost("/submit", async (
            [FromServices] IInvoiceProcessingService processingService,
            [FromServices] ISubmissionService submissionService) =>
        {
            SubmissionRequest request = await processingService.ProcessAndPrepareSubmissionAsync();
            SubmissionResponse response = await submissionService.SubmitAsync(request);
            return Results.Ok(response);
        })
        .WithName("SubmitReport")
        .Produces<SubmissionResponse>();
    }
}

using FintechWallet.Application.DTOs;
using FintechWallet.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FintechWallet.Api.Controllers;

[Authorize(Roles = "Admin,Support")]
[Route("api/reports")]
public class ReportsController(ReportingService reportingService) : ApiControllerBase
{
    [HttpGet("summary")]
    public async Task<IActionResult> Summary([FromQuery] SummaryReportQuery query, CancellationToken cancellationToken) => Ok(await reportingService.GetSummaryAsync(query, cancellationToken));

    [HttpGet("transactions/export")]
    public async Task<FileContentResult> Export([FromQuery] SummaryReportQuery query, CancellationToken cancellationToken)
    {
        var file = await reportingService.ExportTransactionsAsync(query, cancellationToken);
        return File(file.Content, file.ContentType, file.FileName);
    }
}

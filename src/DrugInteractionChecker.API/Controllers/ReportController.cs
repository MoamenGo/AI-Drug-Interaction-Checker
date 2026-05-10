#nullable enable

using DrugInteractionChecker.API.Services;

namespace DrugInteractionChecker.API.Controllers;

/// <summary>
/// PDF report generation endpoints.
/// </summary>
[ApiController]
[Route("api/reports")]
[Authorize]
public sealed class ReportController : ControllerBase
{
    private readonly AuditRepository _auditRepository;
    private readonly PdfReportService _pdfReportService;
    private readonly ILogger<ReportController> _logger;

    public ReportController(
        AuditRepository auditRepository,
        PdfReportService pdfReportService,
        ILogger<ReportController> logger)
    {
        _auditRepository = auditRepository;
        _pdfReportService = pdfReportService;
        _logger = logger;
    }

    /// <summary>
    /// Generates and downloads a PDF report for a specific interaction record.
    /// </summary>
    /// <param name="id">Interaction record ID.</param>
    /// <returns>PDF file download.</returns>
    [HttpGet("interaction/{id:guid}")]
    [ProducesResponseType(typeof(FileContentResult), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<IActionResult> GetInteractionReport(Guid id)
    {
        var record = await _auditRepository.GetInteractionRecordByIdAsync(id);
        if (record is null)
        {
            return NotFound(new ProblemDetails
            {
                Title = "Interaction Record Not Found",
                Detail = $"No interaction record found with ID {id}.",
                Status = 404
            });
        }

        _logger.LogInformation("Generating PDF report for interaction record {RecordId}", id);
        var pdfBytes = _pdfReportService.GenerateInteractionReport(record);

        var fileName = $"interaction-report-{record.Drug1Name}-{record.Drug2Name}-{record.CheckedAt:yyyyMMdd}.pdf";
        return File(pdfBytes, "application/pdf", fileName);
    }
}

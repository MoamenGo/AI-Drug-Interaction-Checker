#nullable enable

using System.Security.Claims;
using System.Text.Json;
using DrugInteractionChecker.API.Models.DTOs;
using DrugInteractionChecker.API.Services;

namespace DrugInteractionChecker.API.Controllers;

/// <summary>
/// Drug search and interaction checking endpoints.
/// </summary>
[ApiController]
[Route("api/drugs")]
[Authorize]
public sealed class DrugController : ControllerBase
{
    private readonly IClaudeAiService _claudeAiService;
    private readonly IDrugLookupService _drugLookupService;
    private readonly IAuditService _auditService;
    private readonly AuditRepository _auditRepository;
    private readonly InteractionScoringService _scoringService;
    private readonly ILogger<DrugController> _logger;

    public DrugController(
        IClaudeAiService claudeAiService,
        IDrugLookupService drugLookupService,
        IAuditService auditService,
        AuditRepository auditRepository,
        InteractionScoringService scoringService,
        ILogger<DrugController> logger)
    {
        _claudeAiService = claudeAiService;
        _drugLookupService = drugLookupService;
        _auditService = auditService;
        _auditRepository = auditRepository;
        _scoringService = scoringService;
        _logger = logger;
    }

    /// <summary>
    /// Searches for drugs by name using the OpenFDA API.
    /// </summary>
    /// <param name="query">Partial drug name to search for.</param>
    /// <returns>List of matching drugs.</returns>
    [HttpGet("search")]
    [ProducesResponseType(typeof(List<DrugSearchResultDto>), 200)]
    public async Task<IActionResult> SearchDrugs([FromQuery] string query)
    {
        if (string.IsNullOrWhiteSpace(query) || query.Length < 2)
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid Query",
                Detail = "Search query must be at least 2 characters.",
                Status = 400
            });

        var results = await _drugLookupService.SearchDrugsAsync(query);
        var dtos = results.Select(r => new DrugSearchResultDto
        {
            Name = r.Name,
            GenericName = r.GenericName,
            NdcCode = r.NdcCode,
            DrugClass = r.DrugClass
        }).ToList();

        return Ok(dtos);
    }

    /// <summary>
    /// Checks the interaction between two drugs using Claude AI.
    /// </summary>
    /// <param name="request">The two drug names and optional patient ID.</param>
    /// <returns>Interaction check result with severity and recommendations.</returns>
    [HttpPost("check")]
    [ProducesResponseType(typeof(InteractionCheckResponseDto), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IActionResult> CheckInteraction([FromBody] InteractionCheckRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var username = User.FindFirst(ClaimTypes.Name)?.Value ?? "unknown";
        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();

        _logger.LogInformation("Interaction check requested by {User}: {Drug1} + {Drug2}", username, request.Drug1, request.Drug2);

        var aiResult = await _claudeAiService.CheckInteractionAsync(request.Drug1, request.Drug2);
        var severity = _scoringService.ParseSeverity(aiResult.Severity);

        // Save interaction record
        var record = new InteractionRecord
        {
            Drug1Name = request.Drug1,
            Drug2Name = request.Drug2,
            Severity = severity,
            Mechanism = aiResult.Mechanism,
            Recommendation = aiResult.Recommendation,
            PatientExplanation = aiResult.PatientExplanation,
            CheckedBy = username,
            PatientId = request.PatientId,
            RawAiResponse = JsonSerializer.Serialize(aiResult)
        };

        var savedRecord = await _auditRepository.SaveInteractionRecordAsync(record);

        // Log audit
        await _auditService.LogCheckAsync(request.Drug1, request.Drug2, aiResult.Severity, username, ipAddress);

        var response = new InteractionCheckResponseDto
        {
            Id = savedRecord.Id,
            Drug1 = request.Drug1,
            Drug2 = request.Drug2,
            Severity = aiResult.Severity,
            Mechanism = aiResult.Mechanism,
            Recommendation = aiResult.Recommendation,
            PatientExplanation = aiResult.PatientExplanation,
            References = aiResult.References,
            CheckedAt = savedRecord.CheckedAt,
            CheckedBy = username
        };

        return Ok(response);
    }

    /// <summary>
    /// Gets paginated interaction check history.
    /// </summary>
    /// <param name="page">Page number (default 1).</param>
    /// <param name="pageSize">Items per page (default 10).</param>
    [HttpGet("history")]
    [ProducesResponseType(200)]
    public async Task<IActionResult> GetHistory([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var (items, totalCount) = await _auditRepository.GetInteractionHistoryAsync(page, pageSize);

        return Ok(new
        {
            items = items.Select(r => new InteractionCheckResponseDto
            {
                Id = r.Id,
                Drug1 = r.Drug1Name,
                Drug2 = r.Drug2Name,
                Severity = r.Severity.ToString(),
                Mechanism = r.Mechanism ?? string.Empty,
                Recommendation = r.Recommendation ?? string.Empty,
                PatientExplanation = r.PatientExplanation ?? string.Empty,
                CheckedAt = r.CheckedAt,
                CheckedBy = r.CheckedBy
            }),
            totalCount,
            page,
            pageSize
        });
    }

    /// <summary>
    /// Gets dashboard statistics.
    /// </summary>
    [HttpGet("dashboard")]
    [ProducesResponseType(200)]
    public async Task<IActionResult> GetDashboard()
    {
        var stats = await _auditRepository.GetDashboardStatsAsync();

        return Ok(new
        {
            stats.TotalChecksToday,
            stats.CriticalAlerts,
            stats.UniqueDrugsChecked,
            recentInteractions = stats.RecentInteractions.Select(r => new InteractionCheckResponseDto
            {
                Id = r.Id,
                Drug1 = r.Drug1Name,
                Drug2 = r.Drug2Name,
                Severity = r.Severity.ToString(),
                Mechanism = r.Mechanism ?? string.Empty,
                Recommendation = r.Recommendation ?? string.Empty,
                PatientExplanation = r.PatientExplanation ?? string.Empty,
                CheckedAt = r.CheckedAt,
                CheckedBy = r.CheckedBy
            })
        });
    }
}

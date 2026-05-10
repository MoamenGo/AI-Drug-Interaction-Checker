#nullable enable

namespace DrugInteractionChecker.API.Controllers;

/// <summary>
/// Patient management endpoints.
/// </summary>
[ApiController]
[Route("api/patients")]
[Authorize(Roles = "Pharmacist,Doctor,Admin")]
public sealed class PatientController : ControllerBase
{
    private readonly PatientRepository _patientRepository;
    private readonly ILogger<PatientController> _logger;

    public PatientController(PatientRepository patientRepository, ILogger<PatientController> logger)
    {
        _patientRepository = patientRepository;
        _logger = logger;
    }

    /// <summary>
    /// Gets a paginated list of patients.
    /// </summary>
    /// <param name="page">Page number (default 1).</param>
    /// <param name="pageSize">Items per page (default 10).</param>
    [HttpGet]
    [ProducesResponseType(200)]
    public async Task<IActionResult> GetPatients([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var (items, totalCount) = await _patientRepository.GetPaginatedAsync(page, pageSize);

        return Ok(new
        {
            items = items.Select(p => new
            {
                p.Id,
                p.FullName,
                p.DateOfBirth,
                p.MedicalRecordNumber,
                p.CreatedAt
            }),
            totalCount,
            page,
            pageSize
        });
    }

    /// <summary>
    /// Gets a patient by ID with their medications and interaction history.
    /// </summary>
    /// <param name="id">Patient ID.</param>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetPatient(Guid id)
    {
        var patient = await _patientRepository.GetByIdWithDetailsAsync(id);
        if (patient is null)
            return NotFound(new ProblemDetails
            {
                Title = "Patient Not Found",
                Detail = $"No patient found with ID {id}.",
                Status = 404
            });

        return Ok(new
        {
            patient.Id,
            patient.FullName,
            patient.DateOfBirth,
            patient.MedicalRecordNumber,
            patient.CreatedAt,
            medications = patient.Medications.Select(m => new
            {
                m.Id,
                m.Name,
                m.GenericName,
                m.DrugClass
            }),
            interactionHistory = patient.InteractionRecords.Select(r => new
            {
                r.Id,
                r.Drug1Name,
                r.Drug2Name,
                Severity = r.Severity.ToString(),
                r.Mechanism,
                r.Recommendation,
                r.CheckedAt,
                r.CheckedBy
            })
        });
    }

    /// <summary>
    /// Creates a new patient.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(201)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IActionResult> CreatePatient([FromBody] CreatePatientRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var patient = new Patient
        {
            FullName = request.FullName,
            DateOfBirth = request.DateOfBirth,
            MedicalRecordNumber = request.MedicalRecordNumber
        };

        var created = await _patientRepository.CreateAsync(patient);
        _logger.LogInformation("Patient created: {PatientName} ({PatientId})", created.FullName, created.Id);

        return CreatedAtAction(nameof(GetPatient), new { id = created.Id }, new
        {
            created.Id,
            created.FullName,
            created.DateOfBirth,
            created.MedicalRecordNumber,
            created.CreatedAt
        });
    }
}

/// <summary>Create patient request DTO.</summary>
public record CreatePatientRequest
{
    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.MaxLength(200)]
    public string FullName { get; init; } = string.Empty;

    [System.ComponentModel.DataAnnotations.Required]
    public DateTime DateOfBirth { get; init; }

    [System.ComponentModel.DataAnnotations.MaxLength(50)]
    public string? MedicalRecordNumber { get; init; }
}

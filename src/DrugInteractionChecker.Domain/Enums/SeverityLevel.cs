namespace DrugInteractionChecker.Domain.Enums;

/// <summary>
/// Drug interaction severity classification aligned with clinical pharmacology standards.
/// </summary>
public enum SeverityLevel
{
    /// <summary>No clinically significant interaction known.</summary>
    None = 0,

    /// <summary>Minor effect, monitoring may be needed.</summary>
    Mild = 1,

    /// <summary>May require dose adjustment or closer monitoring.</summary>
    Moderate = 2,

    /// <summary>Combination should generally be avoided.</summary>
    Severe = 3,

    /// <summary>Contraindicated — potentially life-threatening.</summary>
    Critical = 4
}

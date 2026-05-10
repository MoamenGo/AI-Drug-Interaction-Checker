# Prompt Design — Drug Interaction Checker

## Overview

The AI Drug Interaction Checker uses Claude (claude-sonnet-4-20250514) as the pharmacology reasoning engine.
All drug-drug interaction analysis is performed by Claude via structured JSON prompting.

## System Prompt Strategy

The system prompt establishes Claude as a **clinical pharmacology expert** operating within
a hospital pharmacy safety system. Key design decisions:

### 1. Role Definition
The prompt explicitly restricts Claude to a single function: analyzing drug-drug interactions.
This prevents scope creep and hallucinated capabilities.

### 2. Structured JSON Output
By mandating a specific JSON schema, we eliminate the need for complex output parsing.
The schema includes:

| Field               | Purpose                                           |
|---------------------|---------------------------------------------------|
| `severity`          | Classification into 5 levels (None→Critical)      |
| `mechanism`         | Pharmacokinetic/pharmacodynamic explanation        |
| `recommendation`    | Clinical action for the pharmacist/prescriber      |
| `patientExplanation`| Plain-language text safe for patient communication |
| `references`        | Optional literature sources                       |

### 3. Severity Calibration
Each severity level is explicitly defined in the prompt to ensure consistent classification:

- **None**: No clinically significant interaction
- **Mild**: Minor effect, monitoring may be needed
- **Moderate**: May require dose adjustment or monitoring
- **Severe**: Combination should generally be avoided
- **Critical**: Contraindicated — potentially life-threatening

### 4. Safety Rules
- Never fabricate interactions
- Prefer caution over false reassurance
- Handle unrecognized drug names gracefully
- Always return valid JSON

## Caching Strategy

Interaction results are cached for 24 hours because drug-drug interaction data doesn't change frequently.
Cache keys are normalized (lowercase, alphabetically sorted) so that
"Warfarin + Aspirin" and "Aspirin + Warfarin" share the same cache entry.

## Error Handling

If Claude returns malformed JSON (e.g., wrapped in markdown code blocks), the parser:
1. Strips ` ```json ` and ` ``` ` delimiters
2. Trims whitespace
3. Attempts deserialization with case-insensitive property matching

If parsing still fails, an `ApplicationException` is thrown with a descriptive message.

## Token Budget

- **Max tokens**: 1024 — sufficient for the structured response
- **Timeout**: 60 seconds
- **Retries**: Not implemented (fail fast for clinical systems)

## Example Prompt/Response

**User message:**
```
Check the drug interaction between: Warfarin and Aspirin. Return only the JSON object, no other text.
```

**Expected response:**
```json
{
  "severity": "Severe",
  "mechanism": "Both warfarin and aspirin inhibit coagulation pathways. Aspirin inhibits platelet aggregation via COX-1, while warfarin inhibits vitamin K-dependent clotting factors. Combined use significantly increases bleeding risk.",
  "recommendation": "Avoid concurrent use unless specifically indicated. If combination is necessary, monitor INR closely and watch for signs of bleeding.",
  "patientExplanation": "Taking these two medicines together can significantly increase your risk of bleeding.",
  "references": ["Lexicomp Drug Interactions", "UpToDate: Warfarin drug interactions"]
}
```

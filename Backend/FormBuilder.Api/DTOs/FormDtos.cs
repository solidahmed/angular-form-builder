using FormBuilder.Api.Models;
using System.ComponentModel.DataAnnotations;

namespace FormBuilder.Api.DTOs;

// ──────────────────────────────────────────────
// Form DTOs
// ──────────────────────────────────────────────

public record CreateFormRequest(
    [Required] string Title,
    string? Description,
    FormSettings? Settings
);

public record UpdateFormRequest(
    string? Title,
    string? Description,
    FormSettings? Settings,
    string? Status
);

public record FormResponse(
    string Id,
    string Title,
    string Description,
    string Status,
    int Submissions,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    FormSettings? Settings,
    FormAnalytics Analytics,
    List<FormFieldResponse> Fields
);

public record FormFieldResponse(
    string Id,
    string Type,
    string Label,
    bool Required,
    List<string>? Options,
    string? DefaultValue,
    string? Placeholder,
    string? Description,
    string? ValidationRegex,
    string? ErrorMessage,
    double? Weightage,
    FieldScoring? Scoring,
    int SortOrder
);

public record CreateFieldRequest(
    [Required] string Type,
    [Required] string Label,
    bool Required = false,
    List<string>? Options = null,
    string? DefaultValue = null,
    string? Placeholder = null,
    string? Description = null,
    string? ValidationRegex = null,
    string? ErrorMessage = null,
    double? Weightage = null,
    FieldScoring? Scoring = null
);

public record UpdateFieldRequest(
    string? Type,
    string? Label,
    bool? Required,
    List<string>? Options,
    string? DefaultValue,
    string? Placeholder,
    string? Description,
    string? ValidationRegex,
    string? ErrorMessage,
    double? Weightage,
    FieldScoring? Scoring,
    int? SortOrder
);

// ──────────────────────────────────────────────
// Template DTOs
// ──────────────────────────────────────────────

public record FormTemplateResponse(
    string Id,
    string Name,
    string Description,
    string Category,
    string? Sector,
    List<string> TargetAudience,
    List<TemplateField> Fields,
    string? Preview,
    List<string> RiskCategories,
    string? ScoringModel
);

// ──────────────────────────────────────────────
// Submission DTOs
// ──────────────────────────────────────────────

public record CreateSubmissionRequest(
    [Required] string FormId,
    [Required] string SubmitterEmail,
    [Required] string SubmitterName,
    string? CompanyName,
    string SubmissionType = "external",
    Dictionary<string, object?>? Responses = null
);

public record UpdateSubmissionRequest(
    string? Status,
    string? ApprovalType,
    SubmissionScore? Score,
    ReviewActivity? ActivityEntry
);

public record SubmissionResponse(
    string Id,
    string FormId,
    string SubmittedBy,
    string SubmitterEmail,
    string SubmitterName,
    string? CompanyName,
    string SubmissionType,
    DateTime SubmittedAt,
    string Status,
    string? ApprovalType,
    Dictionary<string, object?> Responses,
    SubmissionScore? Score,
    List<ReviewActivity> ActivityLog,
    List<DocumentAttachment> Attachments,
    double? CompletionPercentage,
    int? TimeSpent
);

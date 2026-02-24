using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;

namespace FormBuilder.Api.Models;

public class FormSubmission
{
    [Key]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [Required]
    public string FormId { get; set; } = string.Empty;
    public Form? Form { get; set; }

    // Stored as JSON blob
    public string ResponsesJson { get; set; } = "{}";

    [NotMapped]
    public Dictionary<string, object?> Responses
    {
        get => JsonSerializer.Deserialize<Dictionary<string, object?>>(ResponsesJson,
                   new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? [];
        set => ResponsesJson = JsonSerializer.Serialize(value);
    }

    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;

    [Required]
    public string SubmittedBy { get; set; } = string.Empty;

    /// <summary>submitted | under_review | approved | rejected</summary>
    public string Status { get; set; } = "submitted";

    /// <summary>fully | partially</summary>
    public string? ApprovalType { get; set; }

    [Required]
    public string SubmitterEmail { get; set; } = string.Empty;

    [Required]
    public string SubmitterName { get; set; } = string.Empty;

    public string? CompanyName { get; set; }
    public string? RecipientId { get; set; }

    /// <summary>vendor | internal | external</summary>
    public string SubmissionType { get; set; } = "external";

    public double? CompletionPercentage { get; set; }
    public int? TimeSpent { get; set; }

    // Score stored as JSON
    public string? ScoreJson { get; set; }

    [NotMapped]
    public SubmissionScore? Score
    {
        get => ScoreJson == null ? null : JsonSerializer.Deserialize<SubmissionScore>(ScoreJson,
                   new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        set => ScoreJson = value == null ? null : JsonSerializer.Serialize(value);
    }

    // Activity log stored as JSON
    public string ActivityLogJson { get; set; } = "[]";

    [NotMapped]
    public List<ReviewActivity> ActivityLog
    {
        get => JsonSerializer.Deserialize<List<ReviewActivity>>(ActivityLogJson,
                   new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? [];
        set => ActivityLogJson = JsonSerializer.Serialize(value);
    }

    // Attachments stored as JSON
    public string AttachmentsJson { get; set; } = "[]";

    [NotMapped]
    public List<DocumentAttachment> Attachments
    {
        get => JsonSerializer.Deserialize<List<DocumentAttachment>>(AttachmentsJson,
                   new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? [];
        set => AttachmentsJson = JsonSerializer.Serialize(value);
    }
}

public class SubmissionScore
{
    public int Total { get; set; }
    public int MaxTotal { get; set; }
    public double Percentage { get; set; }

    /// <summary>low | medium | high | critical</summary>
    public string RiskLevel { get; set; } = "medium";
    public double? RiskScore { get; set; }
    public string ReviewedBy { get; set; } = string.Empty;
    public DateTime ReviewedAt { get; set; } = DateTime.UtcNow;
    public string ReviewComments { get; set; } = string.Empty;
    public Dictionary<string, int>? CategoryScores { get; set; }
    public Dictionary<string, int>? Breakdown { get; set; }
}

public class ReviewActivity
{
    public string Id { get; set; } = Guid.NewGuid().ToString();

    /// <summary>approved | rejected | under_review | resent | reminder_sent | info_requested</summary>
    public string Action { get; set; } = string.Empty;
    public string Comments { get; set; } = string.Empty;
    public string ReviewedBy { get; set; } = string.Empty;
    public DateTime ReviewedAt { get; set; } = DateTime.UtcNow;
    public ReviewMetadata? Metadata { get; set; }
}

public class ReviewMetadata
{
    public string? Reason { get; set; }
    public string? Urgency { get; set; }
    public DateTime? FollowUpDate { get; set; }
    public List<string>? RequiredDocuments { get; set; }
    public List<string>? SpecificFields { get; set; }
    public string? RejectionReason { get; set; }
    public string? InfoRequestType { get; set; }
    public string? CustomInstructions { get; set; }
    public string? ApprovalType { get; set; }
}

public class DocumentAttachment
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public long Size { get; set; }
    public string Url { get; set; } = string.Empty;
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
}

public class EmailRecipient
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Email { get; set; } = string.Empty;
    public string? Name { get; set; }

    /// <summary>pending | sent | opened | completed | expired</summary>
    public string Status { get; set; } = "pending";
    public int RemindersSent { get; set; }
    public DateTime? SentAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime? LastReminderAt { get; set; }
}

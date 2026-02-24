using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;

namespace FormBuilder.Api.Models;

public class Form
{
    [Key]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [Required]
    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Status { get; set; } = "draft"; // draft | published

    public int Submissions { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Settings stored as JSON
    public string? SettingsJson { get; set; }

    [NotMapped]
    public FormSettings? Settings
    {
        get => SettingsJson == null ? null : JsonSerializer.Deserialize<FormSettings>(SettingsJson,
                   new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        set => SettingsJson = value == null ? null : JsonSerializer.Serialize(value);
    }

    // Analytics stored as JSON
    public string? AnalyticsJson { get; set; }

    [NotMapped]
    public FormAnalytics Analytics
    {
        get => AnalyticsJson == null ? new FormAnalytics() :
               JsonSerializer.Deserialize<FormAnalytics>(AnalyticsJson,
                   new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new FormAnalytics();
        set => AnalyticsJson = JsonSerializer.Serialize(value);
    }

    // Navigation
    public ICollection<FormField> Fields { get; set; } = [];
    public ICollection<FormSubmission> FormSubmissions { get; set; } = [];
}

public class FormSettings
{
    public bool AllowMultipleSubmissions { get; set; }
    public bool RequireLogin { get; set; }
    public bool ShowProgressBar { get; set; } = true;
    public string Theme { get; set; } = "light"; // light | dark | custom
    public string? CustomCss { get; set; }
    public FormScoringSettings? Scoring { get; set; }
    public FormExpirationSettings? Expiration { get; set; }
    public EmailDistributionSettings? EmailDistribution { get; set; }
    public ApprovalSettings? Approval { get; set; }
    public DocumentSettings? Documents { get; set; }
}

public class FormScoringSettings
{
    public bool Enabled { get; set; }
    public int MaxTotalPoints { get; set; } = 100;
    public bool ShowScoreToUser { get; set; }
    public int PassingScore { get; set; } = 70;
    public RiskThresholds RiskThresholds { get; set; } = new();
}

public class RiskThresholds
{
    public int Low { get; set; } = 80;
    public int Medium { get; set; } = 60;
    public int High { get; set; } = 40;
}

public class FormExpirationSettings
{
    public bool Enabled { get; set; }
    public DateTime? ExpirationDate { get; set; }
    public string? Message { get; set; }
}

public class EmailDistributionSettings
{
    public bool Enabled { get; set; }
    public List<EmailRecipient> Recipients { get; set; } = [];
    public bool ReminderEnabled { get; set; }
    public int ReminderIntervalDays { get; set; } = 7;
    public int MaxReminders { get; set; } = 3;
}

public class ApprovalSettings
{
    public bool Enabled { get; set; }
    public bool RequireApproval { get; set; }
    public List<string> Approvers { get; set; } = [];
    public int? AutoApproveScore { get; set; }
}

public class DocumentSettings
{
    public bool Enabled { get; set; }
    public List<string> AllowedTypes { get; set; } = [];
    public long MaxSize { get; set; }
    public List<string> RequiredDocuments { get; set; } = [];
    public bool AllowUserUploads { get; set; }
}

public class FormAnalytics
{
    public int Views { get; set; }
    public int SubmissionsCount { get; set; }
    public double CompletionRate { get; set; }
    public int EmailsSent { get; set; }
    public int EmailsCompleted { get; set; }
    public double AverageCompletionTime { get; set; }
    public double DropoffRate { get; set; }
}

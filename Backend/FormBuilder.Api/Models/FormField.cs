using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;

namespace FormBuilder.Api.Models;

public class FormField
{
    [Key]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [Required]
    public string Type { get; set; } = string.Empty;

    [Required]
    public string Label { get; set; } = string.Empty;

    public bool Required { get; set; }

    /// <summary>Stored as JSON array string</summary>
    public string? OptionsJson { get; set; }

    [NotMapped]
    public List<string>? Options
    {
        get => OptionsJson == null ? null : JsonSerializer.Deserialize<List<string>>(OptionsJson);
        set => OptionsJson = value == null ? null : JsonSerializer.Serialize(value);
    }

    public string? DefaultValue { get; set; }
    public string? Placeholder { get; set; }
    public string? Description { get; set; }
    public string? ValidationRegex { get; set; }
    public string? ErrorMessage { get; set; }
    public double? Weightage { get; set; }

    // Scoring (stored as JSON)
    public string? ScoringJson { get; set; }

    [NotMapped]
    public FieldScoring? Scoring
    {
        get => ScoringJson == null ? null : JsonSerializer.Deserialize<FieldScoring>(ScoringJson);
        set => ScoringJson = value == null ? null : JsonSerializer.Serialize(value);
    }

    // Navigation
    public string FormId { get; set; } = string.Empty;
    public Form? Form { get; set; }

    public int SortOrder { get; set; }
}

public class FieldScoring
{
    public bool Enabled { get; set; }
    public int? MaxPoints { get; set; }
    public double? WeightMultiplier { get; set; }
    public List<string>? CorrectAnswers { get; set; }
    public Dictionary<string, int>? ScoringCriteria { get; set; }
    public bool RequiresManualReview { get; set; }
    public string? RiskLevel { get; set; }
}

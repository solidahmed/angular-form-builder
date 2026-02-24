using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;

namespace FormBuilder.Api.Models;

public class FormTemplate
{
    [Key]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [Required]
    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string? Sector { get; set; }

    public string TargetAudienceJson { get; set; } = "[]";

    [NotMapped]
    public List<string> TargetAudience
    {
        get => JsonSerializer.Deserialize<List<string>>(TargetAudienceJson) ?? [];
        set => TargetAudienceJson = JsonSerializer.Serialize(value);
    }

    public string FieldsJson { get; set; } = "[]";

    [NotMapped]
    public List<TemplateField> Fields
    {
        get => JsonSerializer.Deserialize<List<TemplateField>>(FieldsJson,
                   new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? [];
        set => FieldsJson = JsonSerializer.Serialize(value);
    }

    public string? Preview { get; set; }
    public string RiskCategoriesJson { get; set; } = "[]";

    [NotMapped]
    public List<string> RiskCategories
    {
        get => JsonSerializer.Deserialize<List<string>>(RiskCategoriesJson) ?? [];
        set => RiskCategoriesJson = JsonSerializer.Serialize(value);
    }

    public string? ScoringModel { get; set; }
}

public class TemplateField
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Type { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public bool Required { get; set; }
    public List<string>? Options { get; set; }
    public string? Placeholder { get; set; }
    public string? Description { get; set; }
}

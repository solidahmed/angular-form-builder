using FormBuilder.Api.Models;
using System.Text.Json;

namespace FormBuilder.Api.Data;

public static class DataSeeder
{
    public static void Seed(AppDbContext context)
    {
        if (context.Forms.Any()) return;

        var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

        // --- Seed Templates ---
        var templates = new List<FormTemplate>
        {
            new()
            {
                Id = "tpl-1",
                Name = "Vendor Risk Assessment",
                Description = "Comprehensive vendor security and compliance evaluation",
                Category = "vendor-risk",
                Sector = "all",
                TargetAudienceJson = """["vendor"]""",
                FieldsJson = JsonSerializer.Serialize(new[]
                {
                    new TemplateField { Id = "tf-1", Type = "text", Label = "Company Name", Required = true, Placeholder = "Enter company name" },
                    new TemplateField { Id = "tf-2", Type = "email", Label = "Contact Email", Required = true, Placeholder = "Enter contact email" },
                    new TemplateField { Id = "tf-3", Type = "select", Label = "Industry", Required = true, Options = ["Technology", "Finance", "Healthcare", "Retail", "Other"] }
                }, jsonOptions)
            },
            new()
            {
                Id = "tpl-2",
                Name = "Employee Onboarding",
                Description = "New employee information collection",
                Category = "hr",
                Sector = "all",
                TargetAudienceJson = """["internal"]""",
                FieldsJson = JsonSerializer.Serialize(new[]
                {
                    new TemplateField { Id = "tf-4", Type = "text", Label = "Full Name", Required = true },
                    new TemplateField { Id = "tf-5", Type = "email", Label = "Email", Required = true },
                    new TemplateField { Id = "tf-6", Type = "select", Label = "Department", Required = true, Options = ["HR", "IT", "Finance", "Marketing", "Operations"] }
                }, jsonOptions)
            },
            new()
            {
                Id = "tpl-3",
                Name = "Customer Feedback",
                Description = "Collect customer feedback on products and services",
                Category = "feedback",
                Sector = "all",
                TargetAudienceJson = """["external"]""",
                FieldsJson = JsonSerializer.Serialize(new[]
                {
                    new TemplateField { Id = "tf-7", Type = "text", Label = "Name", Required = false },
                    new TemplateField { Id = "tf-8", Type = "select", Label = "Rating", Required = true, Options = ["1", "2", "3", "4", "5"] },
                    new TemplateField { Id = "tf-9", Type = "textarea", Label = "Comments", Required = false }
                }, jsonOptions)
            }
        };
        context.FormTemplates.AddRange(templates);

        // --- Seed Forms ---
        var now = DateTime.UtcNow;
        var settingsJson = JsonSerializer.Serialize(new FormSettings
        {
            AllowMultipleSubmissions = false,
            RequireLogin = true,
            ShowProgressBar = true,
            Theme = "light",
            Scoring = new FormScoringSettings
            {
                Enabled = true,
                MaxTotalPoints = 100,
                ShowScoreToUser = false,
                PassingScore = 70,
                RiskThresholds = new RiskThresholds { Low = 80, Medium = 60, High = 40 }
            }
        }, jsonOptions);

        var form1 = new Form
        {
            Id = "form-1",
            Title = "Vendor Risk Assessment",
            Description = "Evaluate vendor security and compliance posture",
            Status = "published",
            Submissions = 2,
            CreatedAt = now.AddDays(-30),
            UpdatedAt = now.AddDays(-2),
            SettingsJson = settingsJson,
            AnalyticsJson = JsonSerializer.Serialize(new FormAnalytics
            {
                Views = 56, SubmissionsCount = 2, CompletionRate = 75,
                EmailsSent = 40, EmailsCompleted = 30,
                AverageCompletionTime = 15, DropoffRate = 25
            }, jsonOptions)
        };

        var form2 = new Form
        {
            Id = "form-2",
            Title = "Employee Onboarding",
            Description = "New employee information collection",
            Status = "draft",
            Submissions = 0,
            CreatedAt = now.AddDays(-7),
            UpdatedAt = now.AddDays(-1),
            SettingsJson = JsonSerializer.Serialize(new FormSettings
            {
                AllowMultipleSubmissions = false,
                RequireLogin = false,
                ShowProgressBar = true,
                Theme = "light"
            }, jsonOptions),
            AnalyticsJson = JsonSerializer.Serialize(new FormAnalytics(), jsonOptions)
        };

        context.Forms.AddRange(form1, form2);

        // Fields for form-1
        var fields = new List<FormField>
        {
            new() { Id = "fld-1", FormId = "form-1", Type = "text", Label = "Company Name", Required = true, Placeholder = "Enter company name", SortOrder = 0 },
            new() { Id = "fld-2", FormId = "form-1", Type = "email", Label = "Contact Email", Required = true, Placeholder = "Enter contact email", SortOrder = 1 },
            new() { Id = "fld-3", FormId = "form-1", Type = "select", Label = "Industry", Required = true, SortOrder = 2,
                    OptionsJson = """["Technology","Finance","Healthcare","Retail","Other"]""" },
            new() { Id = "fld-4", FormId = "form-1", Type = "radio", Label = "Do you have a security policy?", Required = true, SortOrder = 3,
                    OptionsJson = """["Yes","No","In Progress"]""",
                    ScoringJson = JsonSerializer.Serialize(new FieldScoring { Enabled = true, MaxPoints = 25, CorrectAnswers = ["Yes"] }, jsonOptions) },
            new() { Id = "fld-5", FormId = "form-1", Type = "checkbox", Label = "Compliance Standards", Required = false, SortOrder = 4,
                    OptionsJson = """["ISO 27001","SOC 2","GDPR","PCI DSS","HIPAA"]""",
                    ScoringJson = JsonSerializer.Serialize(new FieldScoring { Enabled = true, MaxPoints = 50 }, jsonOptions) }
        };
        context.FormFields.AddRange(fields);

        // --- Seed Submissions ---
        var scoreApproved = JsonSerializer.Serialize(new SubmissionScore
        {
            Total = 85, MaxTotal = 100, Percentage = 85,
            RiskLevel = "low",
            ReviewedBy = "Jane Smith",
            ReviewedAt = now.AddDays(-1),
            ReviewComments = "Good vendor with strong security practices."
        }, jsonOptions);

        var scoreMedium = JsonSerializer.Serialize(new SubmissionScore
        {
            Total = 65, MaxTotal = 100, Percentage = 65,
            RiskLevel = "medium",
            ReviewedBy = "System",
            ReviewedAt = now,
            ReviewComments = "Pending final review."
        }, jsonOptions);

        var sub1 = new FormSubmission
        {
            Id = "sub-1",
            FormId = "form-1",
            SubmittedBy = "John Doe",
            SubmitterEmail = "john.doe@example.com",
            SubmitterName = "John Doe",
            CompanyName = "Acme Corp",
            SubmissionType = "vendor",
            SubmittedAt = now.AddDays(-5),
            Status = "approved",
            ApprovalType = "fully",
            ScoreJson = scoreApproved,
            ResponsesJson = """{"company_name":"Acme Corp","contact_email":"john.doe@example.com","industry":"Technology","security_policy":"Yes","compliance_standards":["ISO 27001","SOC 2"]}""",
            ActivityLogJson = JsonSerializer.Serialize(new[]
            {
                new ReviewActivity { Id = "act-1", Action = "approved", Comments = "Approved based on strong security posture.", ReviewedBy = "Jane Smith", ReviewedAt = now.AddDays(-1) }
            }, jsonOptions),
            AttachmentsJson = "[]"
        };

        var sub2 = new FormSubmission
        {
            Id = "sub-2",
            FormId = "form-1",
            SubmittedBy = "Alice Johnson",
            SubmitterEmail = "alice@example.com",
            SubmitterName = "Alice Johnson",
            CompanyName = "Tech Solutions",
            SubmissionType = "vendor",
            SubmittedAt = now.AddDays(-2),
            Status = "under_review",
            ScoreJson = scoreMedium,
            ResponsesJson = """{"company_name":"Tech Solutions","contact_email":"alice@example.com","industry":"Technology","security_policy":"In Progress"}""",
            ActivityLogJson = JsonSerializer.Serialize(new[]
            {
                new ReviewActivity { Id = "act-2", Action = "under_review", Comments = "Initial review completed, awaiting final approval.", ReviewedBy = "System", ReviewedAt = now }
            }, jsonOptions),
            AttachmentsJson = "[]"
        };

        context.FormSubmissions.AddRange(sub1, sub2);

        context.SaveChanges();
    }
}

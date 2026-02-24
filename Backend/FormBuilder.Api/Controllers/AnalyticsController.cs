using FormBuilder.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FormBuilder.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AnalyticsController(AppDbContext db) : ControllerBase
{
    // GET /api/analytics
    [HttpGet]
    public async Task<IActionResult> GetOverallAnalytics()
    {
        var submissions = await db.FormSubmissions.ToListAsync();
        var forms = await db.Forms.ToListAsync();

        var total = submissions.Count;
        var approved = submissions.Count(s => s.Status == "approved");
        var rejected = submissions.Count(s => s.Status == "rejected");
        var underReview = submissions.Count(s => s.Status == "under_review");
        var submitted = submissions.Count(s => s.Status == "submitted");

        var fullyApproved = submissions.Count(s => s.Status == "approved" && s.ApprovalType == "fully");
        var partiallyApproved = submissions.Count(s => s.Status == "approved" && s.ApprovalType == "partially");

        var riskLevels = submissions
            .GroupBy(s => s.Score?.RiskLevel ?? "medium")
            .ToDictionary(g => g.Key, g => g.Count());

        var topCompanies = submissions
            .Where(s => s.CompanyName != null && s.Score != null)
            .GroupBy(s => s.CompanyName!)
            .Select(g => new
            {
                company = g.Key,
                avgScore = g.Average(s => s.Score!.Percentage),
                submissions = g.Count(),
                status = g.Average(s => s.Score!.Percentage) >= 80 ? "excellent"
                       : g.Average(s => s.Score!.Percentage) >= 60 ? "good"
                       : "needs_improvement"
            })
            .OrderByDescending(c => c.avgScore)
            .Take(10)
            .ToList();

        // Monthly trends
        var monthlyData = submissions
            .GroupBy(s => new { s.SubmittedAt.Year, s.SubmittedAt.Month })
            .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
            .Select(g => new
            {
                month = new DateTime(g.Key.Year, g.Key.Month, 1)
                            .ToString("MMM yy"),
                submissionsCount = g.Count(),
                approved = g.Count(s => s.Status == "approved"),
                rejected = g.Count(s => s.Status == "rejected")
            })
            .ToList();

        return Ok(new
        {
            summary = new
            {
                totalForms = forms.Count,
                publishedForms = forms.Count(f => f.Status == "published"),
                totalSubmissions = total,
                approvedSubmissions = approved,
                rejectedSubmissions = rejected,
                pendingSubmissions = underReview,
                submittedSubmissions = submitted,
                fullyApprovedSubmissions = fullyApproved,
                partiallyApprovedSubmissions = partiallyApproved,
                approvalRate = total > 0 ? Math.Round((double)approved / total * 100, 2) : 0,
                rejectionRate = total > 0 ? Math.Round((double)rejected / total * 100, 2) : 0,
                fullApprovalRate = approved > 0 ? Math.Round((double)fullyApproved / approved * 100, 2) : 0
            },
            riskLevels,
            topCompanies,
            monthlyTrends = monthlyData
        });
    }

    // GET /api/analytics/forms/{formId}
    [HttpGet("forms/{formId}")]
    public async Task<IActionResult> GetFormAnalytics(string formId)
    {
        var form = await db.Forms
            .Include(f => f.FormSubmissions)
            .FirstOrDefaultAsync(f => f.Id == formId);

        if (form is null) return NotFound();

        var submissions = form.FormSubmissions.ToList();
        var total = submissions.Count;
        var scores = submissions
            .Where(s => s.Score != null)
            .Select(s => s.Score!)
            .ToList();

        return Ok(new
        {
            formId = form.Id,
            title = form.Title,
            status = form.Status,
            analytics = new
            {
                totalSubmissions = total,
                approvedSubmissions = submissions.Count(s => s.Status == "approved"),
                rejectedSubmissions = submissions.Count(s => s.Status == "rejected"),
                pendingSubmissions = submissions.Count(s => s.Status == "under_review"),
                averageScore = scores.Count > 0 ? Math.Round(scores.Average(s => s.Percentage), 2) : 0,
                minScore = scores.Count > 0 ? scores.Min(s => s.Percentage) : 0,
                maxScore = scores.Count > 0 ? scores.Max(s => s.Percentage) : 0,
                riskDistribution = submissions
                    .GroupBy(s => s.Score?.RiskLevel ?? "unknown")
                    .ToDictionary(g => g.Key, g => g.Count())
            },
            recentSubmissions = submissions
                .OrderByDescending(s => s.SubmittedAt)
                .Take(5)
                .Select(s => new
                {
                    id = s.Id,
                    submitterName = s.SubmitterName,
                    companyName = s.CompanyName,
                    status = s.Status,
                    submittedAt = s.SubmittedAt,
                    scorePercentage = s.Score?.Percentage
                })
        });
    }
}

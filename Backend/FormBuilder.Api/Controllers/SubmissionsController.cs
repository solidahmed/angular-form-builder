using FormBuilder.Api.Data;
using FormBuilder.Api.DTOs;
using FormBuilder.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FormBuilder.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class SubmissionsController(AppDbContext db) : ControllerBase
{
    // GET /api/submissions
    [HttpGet]
    [ProducesResponseType<List<SubmissionResponse>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSubmissions(
        [FromQuery] string? formId = null,
        [FromQuery] string? status = null,
        [FromQuery] string? submissionType = null,
        [FromQuery] string? companyName = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50)
    {
        var query = db.FormSubmissions.AsQueryable();

        if (!string.IsNullOrEmpty(formId))
            query = query.Where(s => s.FormId == formId);

        if (!string.IsNullOrEmpty(status))
            query = query.Where(s => s.Status == status);

        if (!string.IsNullOrEmpty(submissionType))
            query = query.Where(s => s.SubmissionType == submissionType);

        if (!string.IsNullOrEmpty(companyName))
            query = query.Where(s => s.CompanyName != null && s.CompanyName.Contains(companyName));

        var submissions = await query
            .OrderByDescending(s => s.SubmittedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Ok(submissions.Select(ToResponse));
    }

    // GET /api/submissions/{id}
    [HttpGet("{id}")]
    [ProducesResponseType<SubmissionResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetSubmission(string id)
    {
        var submission = await db.FormSubmissions.FindAsync(id);
        return submission is null ? NotFound() : Ok(ToResponse(submission));
    }

    // POST /api/submissions
    [HttpPost]
    [ProducesResponseType<SubmissionResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CreateSubmission([FromBody] CreateSubmissionRequest request)
    {
        var form = await db.Forms.FindAsync(request.FormId);
        if (form is null) return NotFound(new { message = $"Form '{request.FormId}' not found." });

        var submission = new FormSubmission
        {
            FormId = request.FormId,
            SubmittedBy = request.SubmitterName,
            SubmitterEmail = request.SubmitterEmail,
            SubmitterName = request.SubmitterName,
            CompanyName = request.CompanyName,
            SubmissionType = request.SubmissionType,
            Status = "submitted",
            Responses = request.Responses ?? [],
            ActivityLog =
            [
                new ReviewActivity
                {
                    Action = "submitted",
                    Comments = "Form submitted.",
                    ReviewedBy = request.SubmitterName,
                    ReviewedAt = DateTime.UtcNow
                }
            ]
        };

        db.FormSubmissions.Add(submission);

        // Increment form submission count
        form.Submissions++;
        var analytics = form.Analytics;
        analytics.SubmissionsCount++;
        form.Analytics = analytics;
        form.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetSubmission), new { id = submission.Id }, ToResponse(submission));
    }

    // PUT /api/submissions/{id}
    [HttpPut("{id}")]
    [ProducesResponseType<SubmissionResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateSubmission(string id, [FromBody] UpdateSubmissionRequest request)
    {
        var submission = await db.FormSubmissions.FindAsync(id);
        if (submission is null) return NotFound();

        if (request.Status is not null) submission.Status = request.Status;
        if (request.ApprovalType is not null) submission.ApprovalType = request.ApprovalType;
        if (request.Score is not null) submission.Score = request.Score;

        if (request.ActivityEntry is not null)
        {
            var log = submission.ActivityLog;
            log.Add(request.ActivityEntry);
            submission.ActivityLog = log;
        }

        await db.SaveChangesAsync();
        return Ok(ToResponse(submission));
    }

    // PATCH /api/submissions/{id}/status
    [HttpPatch("{id}/status")]
    [ProducesResponseType<SubmissionResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateStatus(string id, [FromBody] StatusUpdateRequest request)
    {
        var submission = await db.FormSubmissions.FindAsync(id);
        if (submission is null) return NotFound();

        submission.Status = request.Status;
        if (request.ApprovalType is not null) submission.ApprovalType = request.ApprovalType;

        if (request.ActivityEntry is not null)
        {
            var log = submission.ActivityLog;
            log.Add(request.ActivityEntry);
            submission.ActivityLog = log;
        }

        await db.SaveChangesAsync();
        return Ok(ToResponse(submission));
    }

    // DELETE /api/submissions/{id}
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteSubmission(string id)
    {
        var submission = await db.FormSubmissions.FindAsync(id);
        if (submission is null) return NotFound();

        db.FormSubmissions.Remove(submission);
        await db.SaveChangesAsync();
        return NoContent();
    }

    // ── Mapper ───────────────────────────────────────────────────

    private static SubmissionResponse ToResponse(FormSubmission s) => new(
        s.Id,
        s.FormId,
        s.SubmittedBy,
        s.SubmitterEmail,
        s.SubmitterName,
        s.CompanyName,
        s.SubmissionType,
        s.SubmittedAt,
        s.Status,
        s.ApprovalType,
        s.Responses,
        s.Score,
        s.ActivityLog,
        s.Attachments,
        s.CompletionPercentage,
        s.TimeSpent
    );
}

public record StatusUpdateRequest(
    string Status,
    string? ApprovalType = null,
    ReviewActivity? ActivityEntry = null
);

using FormBuilder.Api.Data;
using FormBuilder.Api.DTOs;
using FormBuilder.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FormBuilder.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class FormsController(AppDbContext db) : ControllerBase
{
    // GET /api/forms
    [HttpGet]
    [ProducesResponseType<List<FormResponse>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetForms()
    {
        var forms = await db.Forms
            .Include(f => f.Fields.OrderBy(ff => ff.SortOrder))
            .OrderByDescending(f => f.UpdatedAt)
            .ToListAsync();

        return Ok(forms.Select(ToResponse));
    }

    // GET /api/forms/{id}
    [HttpGet("{id}")]
    [ProducesResponseType<FormResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetForm(string id)
    {
        var form = await db.Forms
            .Include(f => f.Fields.OrderBy(ff => ff.SortOrder))
            .FirstOrDefaultAsync(f => f.Id == id);

        return form is null ? NotFound() : Ok(ToResponse(form));
    }

    // POST /api/forms
    [HttpPost]
    [ProducesResponseType<FormResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateForm([FromBody] CreateFormRequest request)
    {
        var form = new Form
        {
            Title = request.Title,
            Description = request.Description ?? string.Empty,
            Status = "draft",
            Settings = request.Settings ?? new FormSettings
            {
                AllowMultipleSubmissions = false,
                RequireLogin = false,
                ShowProgressBar = true,
                Theme = "light"
            },
            Analytics = new FormAnalytics()
        };

        db.Forms.Add(form);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetForm), new { id = form.Id }, ToResponse(form));
    }

    // PUT /api/forms/{id}
    [HttpPut("{id}")]
    [ProducesResponseType<FormResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateForm(string id, [FromBody] UpdateFormRequest request)
    {
        var form = await db.Forms
            .Include(f => f.Fields.OrderBy(ff => ff.SortOrder))
            .FirstOrDefaultAsync(f => f.Id == id);

        if (form is null) return NotFound();

        if (request.Title is not null) form.Title = request.Title;
        if (request.Description is not null) form.Description = request.Description;
        if (request.Settings is not null) form.Settings = request.Settings;
        if (request.Status is not null) form.Status = request.Status;

        form.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync();
        return Ok(ToResponse(form));
    }

    // DELETE /api/forms/{id}
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteForm(string id)
    {
        var form = await db.Forms.FindAsync(id);
        if (form is null) return NotFound();

        db.Forms.Remove(form);
        await db.SaveChangesAsync();
        return NoContent();
    }

    // POST /api/forms/{id}/publish
    [HttpPost("{id}/publish")]
    [ProducesResponseType<FormResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> PublishForm(string id)
    {
        var form = await db.Forms
            .Include(f => f.Fields.OrderBy(ff => ff.SortOrder))
            .FirstOrDefaultAsync(f => f.Id == id);

        if (form is null) return NotFound();

        form.Status = "published";
        form.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync();
        return Ok(ToResponse(form));
    }

    // POST /api/forms/{id}/draft
    [HttpPost("{id}/draft")]
    [ProducesResponseType<FormResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> MoveToDraft(string id)
    {
        var form = await db.Forms
            .Include(f => f.Fields.OrderBy(ff => ff.SortOrder))
            .FirstOrDefaultAsync(f => f.Id == id);

        if (form is null) return NotFound();

        form.Status = "draft";
        form.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync();
        return Ok(ToResponse(form));
    }

    // ── Field sub-endpoints ──────────────────────────────────────

    // GET /api/forms/{formId}/fields
    [HttpGet("{formId}/fields")]
    [ProducesResponseType<List<FormFieldResponse>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetFields(string formId)
    {
        var fields = await db.FormFields
            .Where(f => f.FormId == formId)
            .OrderBy(f => f.SortOrder)
            .ToListAsync();

        return Ok(fields.Select(ToFieldResponse));
    }

    // POST /api/forms/{formId}/fields
    [HttpPost("{formId}/fields")]
    [ProducesResponseType<FormFieldResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AddField(string formId, [FromBody] CreateFieldRequest request)
    {
        var form = await db.Forms.FindAsync(formId);
        if (form is null) return NotFound();

        var maxOrder = await db.FormFields
            .Where(f => f.FormId == formId)
            .Select(f => (int?)f.SortOrder)
            .MaxAsync() ?? -1;

        var field = new FormField
        {
            FormId = formId,
            Type = request.Type,
            Label = request.Label,
            Required = request.Required,
            Options = request.Options,
            DefaultValue = request.DefaultValue,
            Placeholder = request.Placeholder,
            Description = request.Description,
            ValidationRegex = request.ValidationRegex,
            ErrorMessage = request.ErrorMessage,
            Weightage = request.Weightage,
            Scoring = request.Scoring,
            SortOrder = maxOrder + 1
        };

        db.FormFields.Add(field);
        form.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetFields), new { formId }, ToFieldResponse(field));
    }

    // PUT /api/forms/{formId}/fields/{fieldId}
    [HttpPut("{formId}/fields/{fieldId}")]
    [ProducesResponseType<FormFieldResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateField(string formId, string fieldId, [FromBody] UpdateFieldRequest request)
    {
        var field = await db.FormFields.FirstOrDefaultAsync(f => f.FormId == formId && f.Id == fieldId);
        if (field is null) return NotFound();

        if (request.Type is not null) field.Type = request.Type;
        if (request.Label is not null) field.Label = request.Label;
        if (request.Required.HasValue) field.Required = request.Required.Value;
        if (request.Options is not null) field.Options = request.Options;
        if (request.DefaultValue is not null) field.DefaultValue = request.DefaultValue;
        if (request.Placeholder is not null) field.Placeholder = request.Placeholder;
        if (request.Description is not null) field.Description = request.Description;
        if (request.ValidationRegex is not null) field.ValidationRegex = request.ValidationRegex;
        if (request.ErrorMessage is not null) field.ErrorMessage = request.ErrorMessage;
        if (request.Weightage.HasValue) field.Weightage = request.Weightage.Value;
        if (request.Scoring is not null) field.Scoring = request.Scoring;
        if (request.SortOrder.HasValue) field.SortOrder = request.SortOrder.Value;

        var form = await db.Forms.FindAsync(formId);
        if (form is not null) form.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync();
        return Ok(ToFieldResponse(field));
    }

    // DELETE /api/forms/{formId}/fields/{fieldId}
    [HttpDelete("{formId}/fields/{fieldId}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteField(string formId, string fieldId)
    {
        var field = await db.FormFields.FirstOrDefaultAsync(f => f.FormId == formId && f.Id == fieldId);
        if (field is null) return NotFound();

        db.FormFields.Remove(field);
        await db.SaveChangesAsync();
        return NoContent();
    }

    // PUT /api/forms/{formId}/fields/reorder
    [HttpPut("{formId}/fields/reorder")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> ReorderFields(string formId, [FromBody] List<string> orderedFieldIds)
    {
        var fields = await db.FormFields.Where(f => f.FormId == formId).ToListAsync();
        for (var i = 0; i < orderedFieldIds.Count; i++)
        {
            var field = fields.FirstOrDefault(f => f.Id == orderedFieldIds[i]);
            if (field is not null) field.SortOrder = i;
        }
        await db.SaveChangesAsync();
        return NoContent();
    }

    // ── Templates ────────────────────────────────────────────────

    // GET /api/forms/templates
    [HttpGet("templates")]
    [ProducesResponseType<List<FormTemplateResponse>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTemplates()
    {
        var templates = await db.FormTemplates.ToListAsync();
        return Ok(templates.Select(ToTemplateResponse));
    }

    // GET /api/forms/templates/{id}
    [HttpGet("templates/{id}")]
    [ProducesResponseType<FormTemplateResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetTemplate(string id)
    {
        var template = await db.FormTemplates.FindAsync(id);
        return template is null ? NotFound() : Ok(ToTemplateResponse(template));
    }

    // ── Mappers ──────────────────────────────────────────────────

    private static FormResponse ToResponse(Form form) => new(
        form.Id,
        form.Title,
        form.Description,
        form.Status,
        form.Submissions,
        form.CreatedAt,
        form.UpdatedAt,
        form.Settings,
        form.Analytics,
        form.Fields.Select(ToFieldResponse).ToList()
    );

    private static FormFieldResponse ToFieldResponse(FormField f) => new(
        f.Id, f.Type, f.Label, f.Required,
        f.Options, f.DefaultValue, f.Placeholder,
        f.Description, f.ValidationRegex, f.ErrorMessage,
        f.Weightage, f.Scoring, f.SortOrder
    );

    private static FormTemplateResponse ToTemplateResponse(FormTemplate t) => new(
        t.Id, t.Name, t.Description, t.Category,
        t.Sector, t.TargetAudience, t.Fields,
        t.Preview, t.RiskCategories, t.ScoringModel
    );
}

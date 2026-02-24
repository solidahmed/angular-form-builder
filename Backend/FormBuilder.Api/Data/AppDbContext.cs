using FormBuilder.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FormBuilder.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Form> Forms => Set<Form>();
    public DbSet<FormField> FormFields => Set<FormField>();
    public DbSet<FormSubmission> FormSubmissions => Set<FormSubmission>();
    public DbSet<FormTemplate> FormTemplates => Set<FormTemplate>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Form -> FormFields (one-to-many, cascade delete)
        modelBuilder.Entity<Form>()
            .HasMany(f => f.Fields)
            .WithOne(ff => ff.Form)
            .HasForeignKey(ff => ff.FormId)
            .OnDelete(DeleteBehavior.Cascade);

        // Form -> FormSubmissions (one-to-many, cascade delete)
        modelBuilder.Entity<Form>()
            .HasMany(f => f.FormSubmissions)
            .WithOne(fs => fs.Form)
            .HasForeignKey(fs => fs.FormId)
            .OnDelete(DeleteBehavior.Cascade);

        // Ignore computed/NotMapped properties to avoid EF warnings
        modelBuilder.Entity<FormField>()
            .Ignore(f => f.Options)
            .Ignore(f => f.Scoring);

        modelBuilder.Entity<Form>()
            .Ignore(f => f.Settings)
            .Ignore(f => f.Analytics);

        modelBuilder.Entity<FormSubmission>()
            .Ignore(fs => fs.Responses)
            .Ignore(fs => fs.Score)
            .Ignore(fs => fs.ActivityLog)
            .Ignore(fs => fs.Attachments);

        modelBuilder.Entity<FormTemplate>()
            .Ignore(t => t.TargetAudience)
            .Ignore(t => t.Fields)
            .Ignore(t => t.RiskCategories);
    }
}

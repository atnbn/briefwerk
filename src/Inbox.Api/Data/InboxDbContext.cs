using Inbox.Api.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Inbox.Api.Data;

public class InboxDbContext : DbContext
{
    public InboxDbContext(DbContextOptions<InboxDbContext> options)
        : base(options) { }

    public DbSet<MessageEntity> Messages => Set<MessageEntity>();
    public DbSet<CaseEntity> Cases => Set<CaseEntity>();
    public DbSet<AssignmentEntity> Assignments => Set<AssignmentEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.AddExamples();
        modelBuilder.Entity<CaseEntity>().HasKey(caseFile => caseFile.Number);
        modelBuilder
            .Entity<MessageEntity>()
            .HasData(
                new MessageEntity { Id = 1, Text = "Mein Aktenzeichen ist DEMO-1042." },
                new MessageEntity { Id = 2, Text = "Bitte rufen Sie mich zurück." }
            );
        modelBuilder
            .Entity<CaseEntity>()
            .HasData(
                new CaseEntity { Number = "DEMO-1042", Title = "Zahlungsanfrage" },
                new CaseEntity { Number = "DEMO-2057", Title = "Bitte um Rückruf" }
            );
        modelBuilder.Entity<AssignmentEntity>().HasKey(assignment => assignment.MessageId);

        modelBuilder
            .Entity<AssignmentEntity>()
            .Property(assignment => assignment.MessageId)
            .ValueGeneratedNever();
        modelBuilder
            .Entity<AssignmentEntity>()
            .HasOne<MessageEntity>()
            .WithOne()
            .HasForeignKey<AssignmentEntity>(assignment => assignment.MessageId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder
            .Entity<AssignmentEntity>()
            .HasOne<CaseEntity>()
            .WithMany()
            .HasForeignKey(assignment => assignment.CaseNumber)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

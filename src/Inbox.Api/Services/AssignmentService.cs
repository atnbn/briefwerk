using Inbox.Api.Data;
using Inbox.Api.Data.Entities;
using Inbox.Core;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Inbox.Api.Services;

public class AssignmentService
{
    private readonly InboxDbContext _dbContext;

    public AssignmentService(InboxDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<MessageAssignment?> GetAssignmentAsync(
        int messageId,
        CancellationToken cancellationToken = default
    )
    {
        return await _dbContext
            .Assignments.Where(item => item.MessageId == messageId)
            .Select(item => new MessageAssignment(item.MessageId, item.CaseNumber))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<bool> TryAddAssignmentAsync(
        MessageAssignment assignment,
        CancellationToken cancellationToken = default
    )
    {
        var entity = new AssignmentEntity
        {
            MessageId = assignment.MessageId,
            CaseNumber = assignment.CaseNumber,
        };
        try
        {
            _dbContext.Assignments.Add(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is PostgresException pg
                && pg.SqlState == PostgresErrorCodes.UniqueViolation
                && pg.ConstraintName == "PK_Assignments"
            )
        {
            return false;
        }

        return true;
    }

    public async Task DeleteAssignmentAsync(int messageId, CancellationToken cancellationToken)
    {
        await _dbContext
            .Assignments.Where(assignment => assignment.MessageId == messageId)
            .ExecuteDeleteAsync(cancellationToken);
    }

    public async Task<bool> UpdateAssignmentAsync(
        int messageId,
        string caseNumber,
        CancellationToken cancellationToken
    )
    {
        var affectedRows = await _dbContext
            .Assignments.Where(item => item.MessageId == messageId)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(item => item.CaseNumber, caseNumber),
                cancellationToken
            );

        return affectedRows > 0;
    }
}

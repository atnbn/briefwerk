using Inbox.Api.Data;
using Inbox.Core;
using Microsoft.EntityFrameworkCore;

namespace Inbox.Api.Services;

public class CaseService
{
    private readonly InboxDbContext _dbContext;

    public CaseService(InboxDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<CaseFile>> GetCasesAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext
            .Cases.OrderBy(item => item.Number)
            .Select(item => new CaseFile(item.Number, item.Title))
            .ToListAsync(cancellationToken);
    }

    public async Task<CaseFile?> GetCaseAsync(
        string caseNumber,
        CancellationToken cancellationToken
    )
    {
        return await _dbContext
            .Cases.Where(caseFile => caseFile.Number == caseNumber)
            .Select(caseFile => new CaseFile(caseFile.Number, caseFile.Title))
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <summary>
    /// Sucht das erste Aktenzeichen im Text und liefert den passenden Vorgang,
    /// oder null, wenn der Text kein bekanntes Aktenzeichen enthält.
    /// </summary>
    public async Task<CaseFile?> MatchCaseAsync(
        string messageText,
        CancellationToken cancellationToken
    )
    {
        var caseNumber = CaseMatcher.ExtractCaseNumber(messageText);

        return caseNumber is null ? null : await GetCaseAsync(caseNumber, cancellationToken);
    }
}

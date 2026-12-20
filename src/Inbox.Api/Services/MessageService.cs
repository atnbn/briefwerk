using Inbox.Api.Data;
using Inbox.Core;
using Microsoft.EntityFrameworkCore;

namespace Inbox.Api.Services;

public class MessageService
{
    private readonly InboxDbContext _dbContext;

    public MessageService(InboxDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<InboxMessage>> GetMessagesAsync(
        CancellationToken cancellationToken = default
    )
    {
        return await _dbContext
            .Messages.OrderBy(message => message.Id)
            .Select(message => new InboxMessage(message.Id, message.Text))
            .ToListAsync(cancellationToken);
    }

    public async Task<InboxMessage?> GetMessageAsync(
        int id,
        CancellationToken cancellationToken = default
    )
    {
        return await _dbContext
            .Messages.Where(message => message.Id == id)
            .Select(message => new InboxMessage(message.Id, message.Text))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<int> GetMessageCountAsync(CancellationToken cancellationToken)
    {
        return await _dbContext.Messages.CountAsync(cancellationToken);
    }
}

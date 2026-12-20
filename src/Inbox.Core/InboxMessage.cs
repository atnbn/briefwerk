namespace Inbox.Core;

public record InboxMessage(int Id, string Text, string? CaseNumber = null);

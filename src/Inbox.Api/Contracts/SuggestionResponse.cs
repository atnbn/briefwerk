using Inbox.Core;

namespace Inbox.Api.Contracts;

public record SuggestionResponse(int MessageId, CaseFile? SuggestedCase);

using Inbox.Core;

namespace Inbox.Api.Contracts;

// Definiere hier einen öffentlichen record namens SuggestionResponse.

public record SuggestionResponse(int MessageId, CaseFile? SuggestCase);

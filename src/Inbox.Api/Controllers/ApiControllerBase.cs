using Microsoft.AspNetCore.Mvc;

namespace Inbox.Api.Controllers;

/// <summary>
/// Gemeinsame Fehlerantworten im Format ProblemDetails (RFC 9457),
/// damit jede Fehlermeldung der API gleich aufgebaut ist.
/// </summary>
[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    protected ObjectResult MessageNotFound(int messageId) =>
        Problem(
            statusCode: StatusCodes.Status404NotFound,
            title: "Nachricht nicht gefunden",
            detail: $"Es gibt keine Nachricht mit der Id {messageId}."
        );

    protected ObjectResult CaseNotFound(string caseNumber) =>
        Problem(
            statusCode: StatusCodes.Status404NotFound,
            title: "Vorgang nicht gefunden",
            detail: $"Es gibt keinen Vorgang mit dem Aktenzeichen {caseNumber}."
        );

    protected ObjectResult AssignmentNotFound(int messageId) =>
        Problem(
            statusCode: StatusCodes.Status404NotFound,
            title: "Zuordnung nicht gefunden",
            detail: $"Nachricht {messageId} ist keinem Vorgang zugeordnet."
        );

    protected ObjectResult MissingCaseNumber() =>
        Problem(
            statusCode: StatusCodes.Status400BadRequest,
            title: "Aktenzeichen fehlt",
            detail: "Bitte ein Aktenzeichen angeben."
        );
}

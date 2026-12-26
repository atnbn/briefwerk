using Inbox.Api.Services;
using Inbox.Core;
using Microsoft.AspNetCore.Mvc;

namespace Inbox.Api.Controllers;

[Route("[controller]")]
public class CasesController : ApiControllerBase
{
    private readonly CaseService _caseService;

    public CasesController(CaseService caseService)
    {
        _caseService = caseService;
    }

    [HttpGet]
    public async Task<List<CaseFile>> GetCases(CancellationToken cancellationToken)
    {
        return await _caseService.GetCasesAsync(cancellationToken);
    }

    [HttpGet("{number}")]
    public async Task<ActionResult<CaseFile>> GetCase(
        string number,
        CancellationToken cancellationToken
    )
    {
        var caseFile = await _caseService.GetCaseAsync(number, cancellationToken);

        return caseFile is null ? CaseNotFound(number) : Ok(caseFile);
    }

    [HttpGet("match")]
    public async Task<ActionResult<CaseFile>> MatchCase(
        [FromQuery] string messageText,
        CancellationToken cancellationToken
    )
    {
        if (string.IsNullOrWhiteSpace(messageText))
        {
            return Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Nachrichtentext fehlt",
                detail: "Bitte einen Nachrichtentext angeben."
            );
        }

        var caseFile = await _caseService.MatchCaseAsync(messageText, cancellationToken);

        if (caseFile is null)
        {
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Kein Vorgang erkannt",
                detail: "Der Text enthält kein Aktenzeichen eines bekannten Vorgangs."
            );
        }

        return Ok(caseFile);
    }
}

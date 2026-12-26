using Inbox.Api.Services;
using Inbox.Core;
using Microsoft.AspNetCore.Mvc;

namespace Inbox.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class CasesController : ControllerBase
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

        if (caseFile is null)
        {
            return NotFound();
        }

        return Ok(caseFile);
    }

    [HttpGet("match")]
    public async Task<ActionResult<CaseFile>> MatchCase(
        [FromQuery] string messageText,
        CancellationToken cancellationToken
    )
    { // Beendet die Anfrage frühzeitig, wenn der Nachrichtentext leer ist.
        if (string.IsNullOrWhiteSpace(messageText))
        {
            return BadRequest("Bitte einen Nachrichtentext angeben.");
        }
        var result = CaseMatcher.ExtractCaseNumber(messageText);

        if (result is null)
        {
            return NotFound();
        }

        var caseFiles = await _caseService.GetCaseAsync(result, cancellationToken);
        if (caseFiles is null)
        {
            return NotFound();
        }
        return Ok(caseFiles);
    }
}

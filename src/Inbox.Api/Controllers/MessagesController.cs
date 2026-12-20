using Inbox.Api.Contracts;
using Inbox.Api.Services;
using Inbox.Core;
using Microsoft.AspNetCore.Mvc;

namespace Inbox.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class MessagesController : ControllerBase
{
    private readonly MessageService _messageService;
    private readonly CaseService _caseService;
    private readonly AssignmentService _assignmentService;

    public MessagesController(
        MessageService messageService,
        CaseService caseService,
        AssignmentService assignmentService
    )
    {
        _messageService = messageService;
        _caseService = caseService;
        _assignmentService = assignmentService;
    }

    [HttpGet]
    public async Task<List<InboxMessage>> GetMessages(CancellationToken cancellationToken)
    {
        return await _messageService.GetMessagesAsync(cancellationToken);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<InboxMessage>> GetMessage(
        int id,
        CancellationToken cancellationToken
    )
    {
        var message = await _messageService.GetMessageAsync(id, cancellationToken);

        // Suche hier die Nachricht mit der passenden Id.

        if (message is null)
        {
            return NotFound();
        }

        return Ok(message);
    }

    [HttpGet("count")]
    public async Task<ActionResult<int>> GetMessageCount(CancellationToken cancellationToken)
    {
        var messageCount = await _messageService.GetMessageCountAsync(cancellationToken);
        return Ok(messageCount);
    }

    [HttpGet("{id:int}/suggestion")]
    public async Task<ActionResult<SuggestionResponse>> GetSuggestion(
        int id,
        CancellationToken cancellationToken
    )
    {
        var msg = await _messageService.GetMessageAsync(id, cancellationToken);

        if (msg is null)
        {
            return NotFound();
        }
        var caseNumber = CaseMatcher.ExtractCaseNumber(msg.Text);

        if (caseNumber is null)
        {
            return Ok(new SuggestionResponse(msg.Id, null));
        }

        var caseFile = await _caseService.GetCaseAsync(caseNumber, cancellationToken);

        return Ok(new SuggestionResponse(msg.Id, caseFile));
    }

    [HttpPost("{id:int}/assignment")]
    public async Task<ActionResult> AssignCase(
        int id,
        [FromBody] AssignCaseRequest request,
        CancellationToken cancellationToken
    )
    {
        if (string.IsNullOrWhiteSpace(request.CaseNumber))
        {
            return BadRequest("Bitte ein Aktenzeichen angeben.");
        }

        var msg = await _messageService.GetMessageAsync(id, cancellationToken);

        if (msg is null)
        {
            return NotFound();
        }

        var currentCase = await _caseService.GetCaseAsync(request.CaseNumber, cancellationToken);

        if (currentCase is null)
        {
            return NotFound();
        }
        var assignment = new MessageAssignment(msg.Id, currentCase.Number);
        var wasAdded = await _assignmentService.TryAddAssignmentAsync(
            assignment,
            cancellationToken
        );

        if (!wasAdded)
        {
            return Conflict("Die Nachricht ist bereits einem Vorgang zugeordnet.");
        }
        return Ok(assignment);
    }

    [HttpGet("{id:int}/assignment")]
    public async Task<ActionResult<MessageAssignment>> GetAssignment(
        int id,
        CancellationToken cancellationToken
    )
    {
        var assignment = await _assignmentService.GetAssignmentAsync(id, cancellationToken);

        if (assignment is null)
        {
            return NotFound();
        }
        return Ok(assignment);
    }

    [HttpDelete("{id:int}/assignment")]
    public async Task<ActionResult> DeleteAssignment(int id, CancellationToken cancellationToken)
    {
        var message = await _messageService.GetMessageAsync(id, cancellationToken);

        if (message is null)
        {
            return NotFound();
        }

        await _assignmentService.DeleteAssignmentAsync(id, cancellationToken);
        return NoContent();
    }

    [HttpPatch("{messageId:int}/assignment")]
    public async Task<ActionResult> UpdateAssignment(
        int messageId,
        [FromBody] AssignCaseRequest request,
        CancellationToken cancellationToken
    )
    {
        if (string.IsNullOrWhiteSpace(request.CaseNumber))
        {
            return BadRequest();
        }
        var msg = await _messageService.GetMessageAsync(messageId, cancellationToken);

        if (msg is null)
        {
            return NotFound();
        }

        var caseFile = await _caseService.GetCaseAsync(request.CaseNumber, cancellationToken);

        if (caseFile is null)
        {
            return NotFound();
        }

        var wasUpdated = await _assignmentService.UpdateAssignmentAsync(
            messageId,
            request.CaseNumber,
            cancellationToken
        );
        return wasUpdated ? NoContent() : NotFound();
    }
}

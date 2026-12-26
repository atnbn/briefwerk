using Inbox.Api.Contracts;
using Inbox.Api.Services;
using Inbox.Core;
using Microsoft.AspNetCore.Mvc;

namespace Inbox.Api.Controllers;

[Route("[controller]")]
public class MessagesController : ApiControllerBase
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

        return message is null ? MessageNotFound(id) : Ok(message);
    }

    [HttpGet("count")]
    public async Task<ActionResult<int>> GetMessageCount(CancellationToken cancellationToken)
    {
        return Ok(await _messageService.GetMessageCountAsync(cancellationToken));
    }

    [HttpGet("{id:int}/suggestion")]
    public async Task<ActionResult<SuggestionResponse>> GetSuggestion(
        int id,
        CancellationToken cancellationToken
    )
    {
        var message = await _messageService.GetMessageAsync(id, cancellationToken);

        if (message is null)
        {
            return MessageNotFound(id);
        }

        var caseFile = await _caseService.MatchCaseAsync(message.Text, cancellationToken);

        return Ok(new SuggestionResponse(message.Id, caseFile));
    }

    [HttpGet("{id:int}/assignment")]
    public async Task<ActionResult<MessageAssignment>> GetAssignment(
        int id,
        CancellationToken cancellationToken
    )
    {
        var assignment = await _assignmentService.GetAssignmentAsync(id, cancellationToken);

        return assignment is null ? AssignmentNotFound(id) : Ok(assignment);
    }

    [HttpPost("{id:int}/assignment")]
    public async Task<ActionResult<MessageAssignment>> AssignCase(
        int id,
        [FromBody] AssignCaseRequest request,
        CancellationToken cancellationToken
    )
    {
        if (string.IsNullOrWhiteSpace(request.CaseNumber))
        {
            return MissingCaseNumber();
        }

        if (await _messageService.GetMessageAsync(id, cancellationToken) is null)
        {
            return MessageNotFound(id);
        }

        var caseFile = await _caseService.GetCaseAsync(request.CaseNumber, cancellationToken);

        if (caseFile is null)
        {
            return CaseNotFound(request.CaseNumber);
        }

        var assignment = new MessageAssignment(id, caseFile.Number);

        if (!await _assignmentService.TryAddAssignmentAsync(assignment, cancellationToken))
        {
            return Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Bereits zugeordnet",
                detail: $"Nachricht {id} ist bereits einem Vorgang zugeordnet."
            );
        }

        // 201 Created mit Location-Header auf GET /messages/{id}/assignment
        return CreatedAtAction(nameof(GetAssignment), new { id }, assignment);
    }

    [HttpPatch("{id:int}/assignment")]
    public async Task<ActionResult> UpdateAssignment(
        int id,
        [FromBody] AssignCaseRequest request,
        CancellationToken cancellationToken
    )
    {
        if (string.IsNullOrWhiteSpace(request.CaseNumber))
        {
            return MissingCaseNumber();
        }

        if (await _messageService.GetMessageAsync(id, cancellationToken) is null)
        {
            return MessageNotFound(id);
        }

        if (await _caseService.GetCaseAsync(request.CaseNumber, cancellationToken) is null)
        {
            return CaseNotFound(request.CaseNumber);
        }

        var wasUpdated = await _assignmentService.UpdateAssignmentAsync(
            id,
            request.CaseNumber,
            cancellationToken
        );

        return wasUpdated ? NoContent() : AssignmentNotFound(id);
    }

    [HttpDelete("{id:int}/assignment")]
    public async Task<ActionResult> DeleteAssignment(int id, CancellationToken cancellationToken)
    {
        if (await _messageService.GetMessageAsync(id, cancellationToken) is null)
        {
            return MessageNotFound(id);
        }

        await _assignmentService.DeleteAssignmentAsync(id, cancellationToken);

        return NoContent();
    }
}

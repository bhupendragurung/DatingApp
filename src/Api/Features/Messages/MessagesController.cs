using Api.Common;
using Api.Common.Auth;
using Api.Common.Paging;
using Api.Features.Messages.DeleteMessage;
using Api.Features.Messages.GetMessages;
using Api.Features.Messages.SendMessage;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Features.Messages;

[ApiController]
[Route("api/messages")]
[Authorize]
public sealed class MessagesController(ISender sender) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<MessageDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MessageDto>> Send(
        SendMessageCommand command,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            command with { SenderId = User.GetUserId() },
            cancellationToken);

        return result.IsSuccess
            ? StatusCode(StatusCodes.Status201Created, result.Value)
            : this.ToProblem(result.Error);
    }

    [HttpGet]
    [ProducesResponseType<PagedResult<MessageDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<PagedResult<MessageDto>>> GetMessages(
        [FromQuery] GetMessagesQuery query,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            query with { CurrentUserId = User.GetUserId() },
            cancellationToken);

        return result.IsSuccess
            ? Ok(result.Value)
            : this.ToProblem(result.Error);
    }
    [HttpDelete("{messageId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> Delete(
        Guid messageId,
        CancellationToken cancellationToken)
    {
        var command = new DeleteMessageCommand(messageId)
        {
            UserId = User.GetUserId()
        };

        var result = await sender.Send(command, cancellationToken);

        return result.IsSuccess
            ? NoContent()
            : this.ToProblem(result.Error);
    }

}
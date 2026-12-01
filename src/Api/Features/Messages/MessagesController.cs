using Api.Common;
using Api.Common.Auth;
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
}
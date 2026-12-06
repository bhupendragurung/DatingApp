using Domain.Common;
using Mediator;

namespace Api.Features.Messages.DeleteMessage;

public record DeleteMessageCommand(Guid MessageId) : ICommand<Result>
{
    public Guid UserId { get; init; }
}
using Domain.Common;
using Mediator;

namespace Api.Features.Messages.SendMessage;

public sealed record SendMessageCommand(Guid RecipientId, string Content)
    : ICommand<Result<MessageDto>>
{
    public Guid SenderId { get; init; }
}
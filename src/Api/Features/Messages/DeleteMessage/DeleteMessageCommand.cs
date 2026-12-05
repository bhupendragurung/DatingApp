using Domain.Common;
using Mediator;

public record DeleteMessageCommand(Guid MessageId) : ICommand<Result>
{
    public Guid Userid { get; init; }
}
using Domain.Common;
using Mediator;

public sealed record DeleteMessageCommand(Guid MessageId) : ICommand<Result>
{
    public Guid Userid { get; init; }
}
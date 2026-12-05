using Domain.Common;
using Infrastructure;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace Api.Features.Messages.DeleteMessage;

public sealed class DeleteMessageHandler(AppDbContext db)
    : ICommandHandler<DeleteMessageCommand, Result>
{
    private static readonly Error MessageNotFound =
        Error.NotFound("Messages.NotFound", "The message was not found.");

    public async ValueTask<Result> Handle(
        DeleteMessageCommand command,
        CancellationToken cancellationToken)
    {
        var message = await db.Messages.FirstOrDefaultAsync(
            m => m.Id == command.MessageId &&
                 ((m.SenderId == command.Userid && !m.SenderDeleted) ||
                  (m.RecipientId == command.Userid && !m.RecipientDeleted)),
            cancellationToken);

        if (message is null)
        {
            return Result.Failure(MessageNotFound);
        }

        if (message.SenderId == command.Userid)
        {
            message.SenderDeleted = true;
        }

        if (message.RecipientId == command.Userid)
        {
            message.RecipientDeleted = true;
        }

        if (message.SenderDeleted && message.RecipientDeleted)
        {
            db.Messages.Remove(message);
        }

        await db.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
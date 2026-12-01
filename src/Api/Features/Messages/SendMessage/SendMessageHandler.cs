using Domain.Common;
using Infrastructure;
using Infrastructure.Entities;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace Api.Features.Messages.SendMessage;

public sealed class SendMessageHandler(AppDbContext db)
    : ICommandHandler<SendMessageCommand, Result<MessageDto>>
{
    private static readonly Error RecipientNotFound =
        Error.NotFound("Messages.RecipientNotFound", "The recipient was not found.");

    public async ValueTask<Result<MessageDto>> Handle(
        SendMessageCommand command,
        CancellationToken cancellationToken)
    {
        var recipientKnownAs = await db.Users
            .Where(u => u.Id == command.RecipientId)
            .Select(u => u.KnownAs)
            .FirstOrDefaultAsync(cancellationToken);
        if (recipientKnownAs is null)
        {
            return Result<MessageDto>.Failure(RecipientNotFound);
        }

        var senderKnownAs = await db.Users
            .Where(u => u.Id == command.SenderId)
            .Select(u => u.KnownAs)
            .FirstAsync(cancellationToken);

        var message = new Message
        {
            SenderId = command.SenderId,
            RecipientId = command.RecipientId,
            Content = command.Content
        };
        db.Messages.Add(message);
        await db.SaveChangesAsync(cancellationToken);

        return Result<MessageDto>.Success(new MessageDto(
            message.Id,
            message.SenderId,
            senderKnownAs,
            message.RecipientId,
            recipientKnownAs,
            message.Content,
            message.DateRead,
            message.SentAt));
    }
}
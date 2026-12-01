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
         var recipient = await db.Users
            .Where(u => u.Id == command.RecipientId)
            .Select(u => new
            {
                u.KnownAs,
                PhotoUrl = u.Photos.Where(p => p.IsMain).Select(p => p.Url).FirstOrDefault()
            })
            .FirstOrDefaultAsync(cancellationToken);
        if (recipient is null)
        {
            return Result<MessageDto>.Failure(RecipientNotFound);
        }

        var sender = await db.Users
            .Where(u => u.Id == command.SenderId)
            .Select(u => new
            {
                u.KnownAs,
                PhotoUrl = u.Photos.Where(p => p.IsMain).Select(p => p.Url).FirstOrDefault()
            })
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
            sender.KnownAs,
            sender.PhotoUrl,
            message.RecipientId,
            recipient.KnownAs,
            recipient.PhotoUrl,
            message.Content,
            message.DateRead,
            message.SentAt));
    }
}
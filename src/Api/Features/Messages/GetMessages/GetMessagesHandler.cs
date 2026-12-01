using Api.Common.Paging;
using Domain.Common;
using Infrastructure;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace Api.Features.Messages.GetMessages;

public sealed class GetMessagesHandler(AppDbContext db)
    : IQueryHandler<GetMessagesQuery, Result<PagedResult<MessageDto>>>
{
    public async ValueTask<Result<PagedResult<MessageDto>>> Handle(
        GetMessagesQuery query,
        CancellationToken cancellationToken)
    {
        var userId = query.CurrentUserId;

        var messages = query.Container switch
        {
            "outbox" => db.Messages.Where(m =>
                m.SenderId == userId && !m.SenderDeleted),
            "unread" => db.Messages.Where(m =>
                m.RecipientId == userId && !m.RecipientDeleted && m.DateRead == null),
            _ => db.Messages.Where(m =>
                m.RecipientId == userId && !m.RecipientDeleted)
        };

        var page = await messages
            .AsNoTracking()
            .OrderByDescending(m => m.SentAt)
            .ThenBy(m => m.Id)
            .Select(m => new MessageDto(
                m.Id,
                m.SenderId,
                m.Sender.KnownAs,
                m.Sender.Photos.Where(p => p.IsMain).Select(p => p.Url).FirstOrDefault(),
                m.RecipientId,
                m.Recipient.KnownAs,
                m.Recipient.Photos.Where(p => p.IsMain).Select(p => p.Url).FirstOrDefault(),
                m.Content,
                m.DateRead,
                m.SentAt))
            .ToPagedResultAsync(query.Page, query.PageSize, cancellationToken);

        return Result<PagedResult<MessageDto>>.Success(page);
    }
}

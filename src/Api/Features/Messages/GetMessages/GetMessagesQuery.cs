using Api.Common.Paging;
using Domain.Common;
using Mediator;

namespace Api.Features.Messages.GetMessages;

public sealed record GetMessagesQuery : IQuery<Result<PagedResult<MessageDto>>>
{
    public Guid CurrentUserId { get; init; }
    public string Container { get; init; } = "inbox";
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}
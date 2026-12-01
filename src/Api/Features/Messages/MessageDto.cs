namespace Api.Features.Messages;

public sealed record MessageDto(
    Guid Id,
    Guid SenderId,
    string SenderKnownAs,
    Guid RecipientId,
    string RecipientKnownAs,
    string Content,
    DateTime? DateRead,
    DateTime SentAt);

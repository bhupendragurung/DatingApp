namespace Api.Features.Messages;

public sealed record MessageDto(
    Guid Id,
    Guid SenderId,
    string SenderKnownAs,
    string? SenderPhotoUrl,
    Guid RecipientId,
    string RecipientKnownAs,
    string? RecipientPhotoUrl,
    string Content,
    DateTime? DateRead,
    DateTime SentAt);

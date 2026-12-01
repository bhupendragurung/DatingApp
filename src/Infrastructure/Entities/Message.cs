using Infrastructure.Identity;

namespace Infrastructure.Entities;

public class Message
{
    public Guid Id { get; set; }

    public Guid SenderId { get; set; }
    public AppUser Sender { get; set; } = null!;

    public Guid RecipientId { get; set; }
    public AppUser Recipient { get; set; } = null!;

    public required string Content { get; set; }
    public DateTime? DateRead { get; set; }
    public DateTime SentAt { get; set; } = DateTime.UtcNow;

    public bool SenderDeleted { get; set; }
    public bool RecipientDeleted { get; set; }
}

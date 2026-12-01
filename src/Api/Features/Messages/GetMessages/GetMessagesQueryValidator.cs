using FluentValidation;

namespace Api.Features.Messages.GetMessages;

public sealed class GetMessagesQueryValidator : AbstractValidator<GetMessagesQuery>
{
    public GetMessagesQueryValidator()
    {
        RuleFor(x => x.Container)
            .Must(c => c is "inbox" or "outbox" or "unread")
            .WithMessage("Container must be 'inbox', 'outbox' or 'unread'.");

        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);

        RuleFor(x => x.PageSize).InclusiveBetween(1, 50);
    }
}

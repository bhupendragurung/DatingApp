using Api.Features.Likes.LikeUser;
using FluentValidation.TestHelper;

namespace Api.Tests.Features.Likes;

public sealed class LikeUserCommandValidatorTests
{
    private readonly LikeUserCommandValidator _validator = new();

    [Fact]
    public void Liking_another_user_passes()
    {
        var command = new LikeUserCommand(Guid.NewGuid()) { UserId = Guid.NewGuid() };

        _validator.TestValidate(command).ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Liking_yourself_fails()
    {
        var me = Guid.NewGuid();
        var command = new LikeUserCommand(me) { UserId = me };

        _validator.TestValidate(command)
            .ShouldHaveValidationErrorFor(x => x.TargetUserId)
            .WithErrorMessage("You cannot like yourself.");
    }

    [Fact]
    public void Empty_target_fails()
    {
        var command = new LikeUserCommand(Guid.Empty) { UserId = Guid.NewGuid() };

        _validator.TestValidate(command).ShouldHaveValidationErrorFor(x => x.TargetUserId);
    }
}

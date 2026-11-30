using Api.Features.Likes.LikeUser;
using Domain.Common;
using Infrastructure;
using Infrastructure.Entities;
using Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;

namespace Api.Tests.Features.Likes;

public sealed class LikeUserHandlerTests
{
    private static AppDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    private static AppUser CreateUser(string name) => new()
    {
        Id = Guid.NewGuid(),
        UserName = name.ToLower(),
        KnownAs = name,
        Gender = "female",
        City = "London",
        Country = "UK"
    };

    [Fact]
    public async Task Handle_SavesLike_WhenTargetExists()
    {
        await using var db = CreateDb();
        var me = CreateUser("Tom");
        var lisa = CreateUser("Lisa");
        db.Users.AddRange(me, lisa);
        await db.SaveChangesAsync();

        var command = new LikeUserCommand(lisa.Id) { UserId = me.Id };
        var result = await new LikeUserHandler(db).Handle(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        var like = await db.Likes.SingleAsync();
        Assert.Equal(me.Id, like.SourceUserId);
        Assert.Equal(lisa.Id, like.TargetUserId);
    }

    [Fact]
    public async Task Handle_ReturnsConflict_WhenAlreadyLiked()
    {
        await using var db = CreateDb();
        var me = CreateUser("Tom");
        var lisa = CreateUser("Lisa");
        db.Users.AddRange(me, lisa);
        db.Likes.Add(new UserLike { SourceUserId = me.Id, TargetUserId = lisa.Id });
        await db.SaveChangesAsync();

        var command = new LikeUserCommand(lisa.Id) { UserId = me.Id };
        var result = await new LikeUserHandler(db).Handle(command, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Conflict, result.Error.Type);
        Assert.Equal(1, await db.Likes.CountAsync());
    }

    [Fact]
    public async Task Handle_ReturnsNotFound_WhenTargetDoesNotExist()
    {
        await using var db = CreateDb();
        var me = CreateUser("Tom");
        db.Users.Add(me);
        await db.SaveChangesAsync();

        var command = new LikeUserCommand(Guid.NewGuid()) { UserId = me.Id };
        var result = await new LikeUserHandler(db).Handle(command, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.NotFound, result.Error.Type);
        Assert.False(await db.Likes.AnyAsync());
    }
}

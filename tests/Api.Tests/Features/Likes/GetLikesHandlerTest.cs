using Api.Features.Likes.GetLikes;
using Infrastructure;
using Infrastructure.Entities;
using Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Time.Testing;

namespace Api.Tests.Features.Likes;

public sealed class GetLikesHandlerTests
{
    private static readonly DateTimeOffset Now = new(2026, 1, 15, 12, 0, 0, TimeSpan.Zero);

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
        DateOfBirth = new DateOnly(1995, 6, 1),
        City = "London",
        Country = "UK"
    };

    private static GetLikesHandler CreateHandler(AppDbContext db) =>
        new(db, new FakeTimeProvider(Now));

    [Fact]
    public async Task Handle_Liked_ReturnsOnlyUsersIHaveLiked()
    {
        await using var db = CreateDb();
        var tom = CreateUser("Tom");
        var lisa = CreateUser("Lisa");
        var amy = CreateUser("Amy");
        db.Users.AddRange(tom, lisa, amy);
        db.Likes.AddRange(
            new UserLike { SourceUserId = tom.Id, TargetUserId = lisa.Id },
            new UserLike { SourceUserId = amy.Id, TargetUserId = tom.Id });
        await db.SaveChangesAsync();

        var query = new GetLikesQuery { CurrentUserId = tom.Id, Predicate = "liked" };
        var result = await CreateHandler(db).Handle(query, CancellationToken.None);

        Assert.True(result.IsSuccess);
        var member = Assert.Single(result.Value.Items);
        Assert.Equal("Lisa", member.KnownAs);
    }

    [Fact]
    public async Task Handle_LikedBy_ReturnsOnlyUsersWhoLikedMe()
    {
        await using var db = CreateDb();
        var tom = CreateUser("Tom");
        var lisa = CreateUser("Lisa");
        var amy = CreateUser("Amy");
        db.Users.AddRange(tom, lisa, amy);
        db.Likes.AddRange(
            new UserLike { SourceUserId = tom.Id, TargetUserId = lisa.Id },
            new UserLike { SourceUserId = amy.Id, TargetUserId = tom.Id });
        await db.SaveChangesAsync();

        var query = new GetLikesQuery { CurrentUserId = tom.Id, Predicate = "likedBy" };
        var result = await CreateHandler(db).Handle(query, CancellationToken.None);

        Assert.True(result.IsSuccess);
        var member = Assert.Single(result.Value.Items);
        Assert.Equal("Amy", member.KnownAs);
    }

    [Fact]
    public async Task Handle_Liked_ReturnsNewestLikeFirst()
    {
        await using var db = CreateDb();
        var tom = CreateUser("Tom");
        var lisa = CreateUser("Lisa");
        var karen = CreateUser("Karen");
        db.Users.AddRange(tom, lisa, karen);
        db.Likes.AddRange(
            new UserLike { SourceUserId = tom.Id, TargetUserId = lisa.Id, CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new UserLike { SourceUserId = tom.Id, TargetUserId = karen.Id, CreatedAt = new DateTime(2026, 1, 10, 0, 0, 0, DateTimeKind.Utc) });
        await db.SaveChangesAsync();

        var query = new GetLikesQuery { CurrentUserId = tom.Id, Predicate = "liked" };
        var result = await CreateHandler(db).Handle(query, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(["Karen", "Lisa"], result.Value.Items.Select(m => m.KnownAs));
    }
}
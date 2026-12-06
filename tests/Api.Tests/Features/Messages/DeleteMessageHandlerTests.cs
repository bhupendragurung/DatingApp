using Api.Features.Messages.DeleteMessage;
using Domain.Common;
using Infrastructure;
using Infrastructure.Entities;
using Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;

namespace Api.Tests.Features.Messages;

public sealed class DeleteMessageHandlerTests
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

    private static Message CreateMessage(AppUser sender, AppUser recipient) => new()
    {
        Id = Guid.NewGuid(),
        SenderId = sender.Id,
        RecipientId = recipient.Id,
        Content = "Hello"
    };

    [Fact]
    public async Task Handle_MarksSenderDeleted_WhenSenderDeletes()
    {
        // Arrange
        await using var db = CreateDb();
        var tom = CreateUser("Tom");
        var lisa = CreateUser("Lisa");
        var message = CreateMessage(sender: tom, recipient: lisa);
        db.Users.AddRange(tom, lisa);
        db.Messages.Add(message);
        await db.SaveChangesAsync();

        // Act
        var command = new DeleteMessageCommand(message.Id) { UserId = tom.Id };
        var result = await new DeleteMessageHandler(db).Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        var saved = await db.Messages.SingleAsync();
        Assert.True(saved.SenderDeleted);
        Assert.False(saved.RecipientDeleted);
    }
    [Fact]
    public async Task Handle_RemovesMessage_WhenBothSidesDeleted()
    {
        // Arrange
        await using var db = CreateDb();
        var tom = CreateUser("Tom");
        var lisa = CreateUser("Lisa");
        var message = CreateMessage(sender: tom, recipient: lisa);
        message.SenderDeleted = true;
        db.Users.AddRange(tom, lisa);
        db.Messages.Add(message);
        await db.SaveChangesAsync();

        // Act
        var command = new DeleteMessageCommand(message.Id) { UserId = lisa.Id };
        var result = await new DeleteMessageHandler(db).Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.False(await db.Messages.AnyAsync());
    }
    [Fact]
    public async Task Handle_ReturnsNotFound_WhenUserIsNotPartOfMessage()
    {
        // Arrange
        await using var db = CreateDb();
        var tom = CreateUser("Tom");
        var lisa = CreateUser("Lisa");
        var stranger = CreateUser("Sam");
        var message = CreateMessage(sender: tom, recipient: lisa);
        db.Users.AddRange(tom, lisa, stranger);
        db.Messages.Add(message);
        await db.SaveChangesAsync();

        // Act
        var command = new DeleteMessageCommand(message.Id) { UserId = stranger.Id };
        var result = await new DeleteMessageHandler(db).Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.NotFound, result.Error.Type);
        var saved = await db.Messages.SingleAsync();
        Assert.False(saved.SenderDeleted);
        Assert.False(saved.RecipientDeleted);
    }

    [Fact]
    public async Task Handle_ReturnsNotFound_WhenSenderAlreadyDeleted()
    {
        // Arrange
        await using var db = CreateDb();
        var tom = CreateUser("Tom");
        var lisa = CreateUser("Lisa");
        var message = CreateMessage(sender: tom, recipient: lisa);
        message.SenderDeleted = true;
        db.Users.AddRange(tom, lisa);
        db.Messages.Add(message);
        await db.SaveChangesAsync();

        // Act
        var command = new DeleteMessageCommand(message.Id) { UserId = tom.Id };
        var result = await new DeleteMessageHandler(db).Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.NotFound, result.Error.Type);
        Assert.Equal(1, await db.Messages.CountAsync());
    }
}
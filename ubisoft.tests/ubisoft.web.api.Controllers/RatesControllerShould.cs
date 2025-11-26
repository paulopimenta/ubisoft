using Moq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using Ubisoft.Web.Api.Controllers;
using Ubisoft.Web.Api.Contexts;
using Ubisoft.Web.Api.Messages;
using Ubisoft.Web.Api.Models;

namespace ubisoft.web.api.tests;

public class RatesControllerShould
{
    private readonly DbContextOptions<UbisoftContext> dbContextOptions;
    private readonly UbisoftContext ctx;

    public RatesControllerShould()
    {
        dbContextOptions = new DbContextOptionsBuilder<UbisoftContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        ctx = new UbisoftContext(dbContextOptions);
    }

    [Theory]
    [InlineData("10", 2)]
    [InlineData("1", 31)]
    public async Task PostFeedbackAsync_ShouldReturn404NotFoundIfUserIdOrIfSessionIdAreNotFound(string userId, int sessionId)
    {
        // arrange
        Request data = new Request { Star = "3", Comment = "After climbing a great hill, one only finds that there are many more hills to climb." };
        Seed(ctx);
        var ctrl = new RatesController(ctx);

        // act
        var stub = await ctrl.PostFeedbackAsync(userId, sessionId, data) as NotFoundObjectResult;

        // assert
        var objectResult = stub?.Value as ObjectResult;
        Assert.Equal(404, stub?.StatusCode);
        Assert.Equal($"The user with the id - {userId}, or the session with the id - {sessionId} does not exist in the database", objectResult?.Value);
    }

    [Theory]
    [InlineData("2", 3)]
    public async Task PostFeedbackAsync_ShouldReturn400BadRequestIfRateIsFound(string userId, int sessionId)
    {
        // arrange
        Request data = new Request { Star = "3", Comment = "After climbing a great hill, one only finds that there are many more hills to climb." };
        Seed(ctx);
        var ctrl = new RatesController(ctx);

        // act
        var stub = await ctrl.PostFeedbackAsync(userId, sessionId, data) as BadRequestObjectResult;

        // assert
        var objectResult = stub?.Value as ObjectResult;
        Assert.Equal(400, stub?.StatusCode);
        Assert.Equal("You have already rated and commented on this session", objectResult?.Value);
    }

    [Theory]
    [InlineData("1", 3)]
    public async Task PostFeedbackAsync_ShouldReturn200OkAfterInsertion(string userId, int sessionId)
    {
        // arrange
        Request data = new Request { Star = "3", Comment = "After climbing a great hill, one only finds that there are many more hills to climb." };
        Seed(ctx);
        var ctrl = new RatesController(ctx);

        // act
        var stub = await ctrl.PostFeedbackAsync(userId, sessionId, data) as OkObjectResult;

        // assert
        var objectResult = stub?.Value as ObjectResult;
        Assert.Equal(200, objectResult?.StatusCode);
        Assert.Equal("Feedback posted successfully", objectResult?.Value);
    }

    [Theory]
    [InlineData(3, "7")]
    public async Task GetLastFifteenFeedbackAsync_ShouldReturn400IfRateIsNotFound(int sessionId, string star)
    {
        // arrange
        Seed(ctx);
        var ctrl = new RatesController(ctx);

        // act
        var stub = await ctrl.GetLastFifteenFeedbackAsync(sessionId, star) as BadRequestObjectResult;

        // assert
        var objectResult = stub?.Value as ObjectResult;
        Assert.Equal(400, objectResult?.StatusCode);
        Assert.Equal($"There are no records with the rating - {star}", objectResult?.Value);
    }

    [Theory]
    [InlineData(3, "4")]
    public async Task GetLastFifteenFeedbackAsync_ShouldReturn200IfRateIsFound(int sessionId, string star)
    {
        // arrange
        Seed(ctx);
        var ctrl = new RatesController(ctx);

        // act
        var stub = await ctrl.GetLastFifteenFeedbackAsync(sessionId, star) as OkObjectResult;

        // assert
        var objectResult = stub?.Value as ObjectResult;
        Assert.Equal(200, objectResult?.StatusCode);
    }
  
    private void Seed(UbisoftContext ctx)
    {
        var users = new[]
        {
            new User { Id = 1, Name = "Wayne Gretzky" },
            new User { Id = 2, Name = "C.S. Lewis" }
        };

        var sessions = new[]
        {
            new Session { Id = 1, Name = "Chrono Trigger" },
            new Session { Id = 2, Name ="Tetris" },
            new Session { Id = 3, Name = "Castlevania: Symphony of the Night" }
        };

        var rates = new List<Rate>
        {
            new Rate(1, 2, "3", "You miss % of the shots you do not take."),
            new Rate(2, 3, "4", "It is never too late to be what you might have been."),
            new Rate(3, 2, "4", "It always seems impossible until it's done"),
            new Rate(3, 7, "5", "Believe you can and you're halfway there."),
            new Rate(4, 2, "3", "The greatest glory is not in never falling, but in rising after every fall."),
            new Rate(5, 6, "5", "The journey of a thousand miles begins with one step.")
        };

        ctx.Users.AddRange(users);
        ctx.Sessions.AddRange(sessions);
        ctx.Rates.AddRange(rates);        
        ctx.SaveChanges();
    }
}
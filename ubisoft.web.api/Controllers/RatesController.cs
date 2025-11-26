using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using Ubisoft.Web.Api.Models;
using Ubisoft.Web.Api.Contexts;
using Ubisoft.Web.Api.Messages;

namespace Ubisoft.Web.Api.Controllers
{
	[ApiController]
	public class RatesController : ControllerBase
	{
		private readonly UbisoftContext ctx;

		public RatesController(UbisoftContext ctx)
		{
			this.ctx = ctx;
		}

		[HttpPost("api/v1/rate/post-feedback/{sessionId:int}")]
		public async Task<IActionResult> PostFeedbackAsync([FromHeader(Name = "Ubi-UserId")] string userId, int sessionId, [FromBody] Request data)
		{
			int.TryParse(userId, out int _userId);
			User? user = await ctx.Users
				.SingleOrDefaultAsync(user => user.Id == _userId);

			Session? session = await ctx.Sessions
				.SingleOrDefaultAsync(session => session.Id == sessionId);

			if (user == null || session == null)
				return NotFound(StatusCode(StatusCodes.Status404NotFound,
					$"The user with the id - {_userId}, or the session with the id - {sessionId} does not exist in the database"));

			Rate? rate = await ctx.Rates
				.SingleOrDefaultAsync(rate => rate.UserId == _userId && rate.SessionId == sessionId);
			if (rate != null)
				return BadRequest(StatusCode(StatusCodes.Status400BadRequest, $"You have already rated and commented on this session"));
			
			await ctx.Rates.AddAsync(new Rate(user.Id, session.Id, data.Star, data.Comment));
			await ctx.SaveChangesAsync();
			return Ok(StatusCode(StatusCodes.Status200OK, "Feedback posted successfully"));
		}

		[HttpGet("api/v1/rate/get-last-fifteen-feedback/{sessionId:int}/{star}")]
		public async Task<IActionResult> GetLastFifteenFeedbackAsync(int sessionId, string star)
		{
			IList<Rate> rates = await ctx.Rates
				.Where(rate => rate.SessionId == sessionId && rate.Star == star)
				.ToListAsync();

			if (rates == null || rates.Count == 0)
				return BadRequest(StatusCode(StatusCodes.Status400BadRequest, $"There are no records with the rating - {star}"));
			return Ok(StatusCode(StatusCodes.Status200OK, rates.TakeLast(15)));
		}
	}
}
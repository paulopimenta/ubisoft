using Microsoft.EntityFrameworkCore;

using Ubisoft.Web.Api.Models;

namespace Ubisoft.Web.Api.Contexts
{
	public class UbisoftContext : DbContext
	{
		public UbisoftContext(DbContextOptions<UbisoftContext> options) : base(options) { }

		public DbSet<User> Users { get; set; }
		public DbSet<Session> Sessions { get; set; }
		public DbSet<Rate> Rates { get; set; }

		protected override void OnModelCreating(ModelBuilder modelBuilder) { }
	}
}

/*
 dotnet ef migrations add InitialCreate --project ..\ubisoft.web.api --startup-project ..\ubisoft.web.api\ubisoft.web.api.csproj --context UbisoftContext --output-dir Migrations
 dotnet ef database upadte

 dotnet ef migrations add AddSeedData
 dotnet ef database update
*/
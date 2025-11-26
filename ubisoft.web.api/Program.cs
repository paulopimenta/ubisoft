using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

using Ubisoft.Web.Api.Contexts;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connection = builder.Configuration.GetConnectionString("UbisoftConnection") ?? throw new InvalidOperationException("Connection string 'UbisoftConnection' not found.");
builder.Services.AddDbContext<UbisoftContext>(options => options.UseSqlServer(connection));
Console.WriteLine($"environment:{connection}");

builder.Services.AddControllers();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "Ubisoft API", Version = "v1" });
});

var app = builder.Build();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Ubisoft API v1");
    });
}

app.UseRouting();

//app.MapGet("/", () => "Hello World!");
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

using (var scope = app.Services.CreateScope())
{
    var ctx = scope.ServiceProvider.GetRequiredService<UbisoftContext>();
    await ctx.Database.MigrateAsync();
    if (!ctx.Users.Any() || !ctx.Sessions.Any() || !ctx.Rates.Any())
    {
        var sqlFile = Path.Combine(AppContext.BaseDirectory, "Sql", "Script.SeedData.sql");
        var sql = File.ReadAllText(sqlFile);
        await ctx.Database.ExecuteSqlRawAsync(sql);
    }
}

app.Run();
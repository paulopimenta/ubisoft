using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ubisoft.web.api.Migrations
{
    /// <inheritdoc />
    public partial class AddSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // var sqlFile = Path.Combine(AppContext.BaseDirectory, "Sql", "Script.SeedData.sql");
            // var sql = File.ReadAllText(sqlFile);
            // migrationBuilder.Sql(sql);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}

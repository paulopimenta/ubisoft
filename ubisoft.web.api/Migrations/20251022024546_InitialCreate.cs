using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ubisoft.web.api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "ubi");

            migrationBuilder.CreateTable(
                name: "Sessions",
                schema: "ubi",
                columns: table => new
                {
                    SessionID = table.Column<int>(type: "INT", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "VARCHAR(MAX)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sessions", x => x.SessionID);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                schema: "ubi",
                columns: table => new
                {
                    UserID = table.Column<int>(type: "INT", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "VARCHAR(MAX)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserID);
                });

            migrationBuilder.CreateTable(
                name: "Rates",
                schema: "ubi",
                columns: table => new
                {
                    UserID = table.Column<int>(type: "INT", nullable: false),
                    SessionID = table.Column<int>(type: "INT", nullable: false),
                    Star = table.Column<string>(type: "VARCHAR(MAX)", nullable: false),
                    Comment = table.Column<string>(type: "VARCHAR(MAX)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rates", x => new { x.UserID, x.SessionID });
                    table.ForeignKey(
                        name: "FK_Rates_Sessions_SessionID",
                        column: x => x.SessionID,
                        principalSchema: "ubi",
                        principalTable: "Sessions",
                        principalColumn: "SessionID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Rates_Users_UserID",
                        column: x => x.UserID,
                        principalSchema: "ubi",
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Rates_SessionID",
                schema: "ubi",
                table: "Rates",
                column: "SessionID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Rates",
                schema: "ubi");

            migrationBuilder.DropTable(
                name: "Sessions",
                schema: "ubi");

            migrationBuilder.DropTable(
                name: "Users",
                schema: "ubi");
        }
    }
}

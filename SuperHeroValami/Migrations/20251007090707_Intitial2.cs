using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SuperHeroApi_Dotnet8.Migrations
{
    /// <inheritdoc />
    public partial class Intitial2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_SuperHeros",
                table: "SuperHeros");

            migrationBuilder.RenameTable(
                name: "SuperHeros",
                newName: "SuperHeroes");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SuperHeroes",
                table: "SuperHeroes",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_SuperHeroes",
                table: "SuperHeroes");

            migrationBuilder.RenameTable(
                name: "SuperHeroes",
                newName: "SuperHeros");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SuperHeros",
                table: "SuperHeros",
                column: "Id");
        }
    }
}

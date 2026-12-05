using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FinalProjectApi.Migrations
{
    /// <inheritdoc />
    public partial class AddFavoriteMoviesAndPendingFavoriteGames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FavoriteGame",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Rank = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Genre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    HoursPlayed = table.Column<int>(type: "int", nullable: false),
                    FavoriteCharacter = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    WhyILikeIt = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FavoriteGame", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FavoriteMovie",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Rank = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Genre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Director = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ReleaseYear = table.Column<int>(type: "int", nullable: false),
                    Rating = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FavoriteMovie", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "FavoriteGame",
                columns: new[] { "Id", "FavoriteCharacter", "Genre", "HoursPlayed", "Rank", "Title", "WhyILikeIt" },
                values: new object[,]
                {
                    { 1, "Scout", "FPS", 500, 1, "Team Fortress 2", "Very goofy and casual fun" },
                    { 2, "John Marston", "Action Adventure", 300, 2, "Red Dead Redemption", "Great story and open world" },
                    { 3, "Steve", "Sandbox", 200, 3, "Minecraft", "Love modding it" },
                    { 4, "Tracer", "Hero Shooter", 150, 4, "Overwatch", "Fun precision characters" },
                    { 5, "Bill Overbeck", "Horror", 100, 5, "Dead by Daylight", "Love hate relationship" },
                    { 6, "Bill Overbeck", "Co-op Shooter", 80, 6, "Left 4 Dead", "Fun Horde Shooter" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FavoriteGame");

            migrationBuilder.DropTable(
                name: "FavoriteMovie");
        }
    }
}

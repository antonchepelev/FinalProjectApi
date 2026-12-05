using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FinalProjectApi.Migrations
{
    /// <inheritdoc />
    public partial class AddFavMusic : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FavMusic",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Artist = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Length = table.Column<double>(type: "float", nullable: false),
                    Genre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FavMusic", x => x.Id);
                });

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

            migrationBuilder.InsertData(
                table: "FavMusic",
                columns: new[] { "Id", "Artist", "Genre", "Length", "Title" },
                values: new object[,]
                {
                    { 1, "Tame Impala", "Psychedelic Pop", 3.3599999999999999, "The Less I Know The Better" },
                    { 2, "The Strokes", "Indie Rock", 4.0800000000000001, "The Adults Are Talking" },
                    { 3, "Måneskin", "Rock", 2.5499999999999998, "I Wanna Be Your Slave" },
                    { 4, "Harry Styles", "Pop", 2.4700000000000002, "As It Was" },
                    { 5, "Glass Animals", "Indie Pop", 3.5800000000000001, "Heat Waves" }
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
                name: "FavMusic");

            migrationBuilder.DropTable(
                name: "FavoriteGame");
        }
    }
}

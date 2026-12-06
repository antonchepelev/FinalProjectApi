using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FinalProjectApi.Migrations
{
    /// <inheritdoc />
    public partial class AddFavoriteMovieSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "FavoriteMovie",
                columns: new[] { "Id", "Director", "Genre", "Rank", "Rating", "ReleaseYear", "Title" },
                values: new object[,]
                {
                    { 1, "Matt Reeves", "Action", 1, 0.0, 2022, "The Batman" },
                    { 2, "Larry Charles", "Comedy", 2, 0.0, 2012, "The Dictator" },
                    { 3, "Ryan Coogler", "Action", 3, 0.0, 2018, "Black Panther" },
                    { 4, "Michael Bay", "Science Fiction", 4, 0.0, 2011, "Transformers: Dark of the Moon" },
                    { 5, "Bong Joon Ho", "Thriller", 5, 0.0, 2019, "Parasite" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "FavoriteMovie",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "FavoriteMovie",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "FavoriteMovie",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "FavoriteMovie",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "FavoriteMovie",
                keyColumn: "Id",
                keyValue: 5);
        }
    }
}

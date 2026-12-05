# FinalProjectApi

Group programming project built with ASP.NET Core Web API on .NET 10, Entity Framework Core, SQL Server LocalDB, and Swagger UI.

## Team

| Member | Table | Controller |
| --- | --- | --- |
| Opey Obute | FavoriteMovie | FavoriteMoviesController |

Other team members can add their own contribution rows to this table.

## Opey's contribution: Favorite Movies

The FavoriteMovie table stores Id, Rank, Title, Genre, Director, ReleaseYear, and Rating. Ratings use a scale of 0 to 10.

Five movies are included as seed data: The Batman, The Dictator, Black Panther, Transformers: Dark of the Moon, and Parasite.

| Method | Endpoint | Behavior |
| --- | --- | --- |
| GET | /api/FavoriteMovies | Returns the first five movies ordered by Id. |
| GET | /api/FavoriteMovies/0 | Returns the first five movies ordered by Id. |
| GET | /api/FavoriteMovies/{id} | Returns the matching movie in a one-item list, or 404 if it does not exist. |
| POST | /api/FavoriteMovies | Creates a movie. Omit Id or use 0 so the database assigns it. |
| PUT | /api/FavoriteMovies/{id} | Updates a movie. Send the full object with a body Id matching the URL. |
| DELETE | /api/FavoriteMovies/{id} | Deletes the movie with the supplied Id. |

## Run locally

1. Open FinalProjectApi.slnx in Visual Studio 2026.
2. Build the solution.
3. Open Tools > NuGet Package Manager > Package Manager Console and run `Update-Database`.
4. Select the https launch profile and press F5.
5. Open /swagger on the application's local HTTPS address to try the API.

FavoriteMovies.http also includes sample movie requests. Set its host address to the address shown by your running application.

## Team workflow

Work on a feature branch based on develop. Fetch and merge the latest origin/develop before generating migrations. Commit and push your feature branch, then open a pull request targeting develop. The team reviews and merges pull requests one at a time.

## Migration note

AddFavoriteMoviesAndPendingFavoriteGames creates both FavoriteMovie and FavoriteGame because the FavoriteGame model and seed data had no migration in the develop version used for this contribution. Coordinate this migration with the team before merging to avoid duplicate table creation. Later migrations add the five movie seed records and update their ratings.

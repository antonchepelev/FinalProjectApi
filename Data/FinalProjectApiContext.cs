using FinalProjectApi.Models;
using Microsoft.EntityFrameworkCore;

public class FinalProjectApiContext(DbContextOptions<FinalProjectApiContext> options) : DbContext(options)
{
    public DbSet<FinalProjectApi.Models.TeamMember> TeamMember { get; set; } = default!;
    public DbSet<FinalProjectApi.Models.FavoriteGame> FavoriteGame { get; set; } = default!;
    public DbSet<FinalProjectApi.Models.FavMusic> FavMusic { get; set; } = default!;

    public DbSet<FinalProjectApi.Models.FavoriteMovie> FavoriteMovie { get; set; } = default!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<TeamMember>().HasData(
            new TeamMember { Id = 1, FullName = "Anton Chepelev", BirthDate = new DateTime(2005, 11 , 14), CollegeProgram = "Information Technology", YearInProgram = "Junior" },
            new TeamMember { Id = 2, FullName = "Ashton Cashier", BirthDate = new DateTime(2004, 5, 25), CollegeProgram = "Information Technology", YearInProgram = "Senior" },
            new TeamMember { Id = 3, FullName = "Opey Obute", BirthDate = new DateTime(2005, 9, 20), CollegeProgram = "Information Technology", YearInProgram = "Junior" },
            new TeamMember { Id = 4, FullName = "Gavin Mcqueen", BirthDate = new DateTime(2005, 10, 16), CollegeProgram = "Information Technology", YearInProgram = "Junior" }
        );

        modelBuilder.Entity<FavoriteGame>().HasData(
            new FavoriteGame { Id = 1, Rank = 1, Title = "Team Fortress 2", Genre = "FPS", HoursPlayed = 500, FavoriteCharacter = "Scout", WhyILikeIt = "Very goofy and casual fun" },
            new FavoriteGame { Id = 2, Rank = 2, Title = "Red Dead Redemption", Genre = "Action Adventure", HoursPlayed = 300, FavoriteCharacter = "John Marston", WhyILikeIt = "Great story and open world" },
            new FavoriteGame { Id = 3, Rank = 3, Title = "Minecraft", Genre = "Sandbox", HoursPlayed = 200, FavoriteCharacter = "Steve", WhyILikeIt = "Love modding it" },
            new FavoriteGame { Id = 4, Rank = 4, Title = "Overwatch", Genre = "Hero Shooter", HoursPlayed = 150, FavoriteCharacter = "Tracer", WhyILikeIt = "Fun precision characters" },
            new FavoriteGame { Id = 5, Rank = 5, Title = "Dead by Daylight", Genre = "Horror", HoursPlayed = 100, FavoriteCharacter = "Bill Overbeck", WhyILikeIt = "Love hate relationship" },
            new FavoriteGame { Id = 6, Rank = 6, Title = "Left 4 Dead", Genre = "Co-op Shooter", HoursPlayed = 80, FavoriteCharacter = "Bill Overbeck", WhyILikeIt = "Fun Horde Shooter" }
        );

        modelBuilder.Entity<FavMusic>().HasData(
            new FavMusic { Id = 1, Title = "The Less I Know The Better", Artist = "Tame Impala", Length = 3.36, Genre = "Psychedelic Pop" },
            new FavMusic { Id = 2, Title = "The Adults Are Talking", Artist = "The Strokes", Length = 4.08, Genre = "Indie Rock" },
            new FavMusic { Id = 3, Title = "I Wanna Be Your Slave", Artist = "Måneskin", Length = 2.55, Genre = "Rock" },
            new FavMusic { Id = 4, Title = "As It Was", Artist = "Harry Styles", Length = 2.47, Genre = "Pop" },
            new FavMusic { Id = 5, Title = "Heat Waves", Artist = "Glass Animals", Length = 3.58, Genre = "Indie Pop" }
        );

        modelBuilder.Entity<FavoriteMovie>().HasData(
            new FavoriteMovie { Id = 1, Rank = 1, Title = "The Batman", Genre = "Action", Director = "Matt Reeves", ReleaseYear = 2022, Rating = 9.0 },
            new FavoriteMovie { Id = 2, Rank = 2, Title = "The Dictator", Genre = "Comedy", Director = "Larry Charles", ReleaseYear = 2012, Rating = 8.5 },
            new FavoriteMovie { Id = 3, Rank = 3, Title = "Black Panther", Genre = "Action", Director = "Ryan Coogler", ReleaseYear = 2018, Rating = 8.5 },
            new FavoriteMovie { Id = 4, Rank = 4, Title = "Transformers: Dark of the Moon", Genre = "Science Fiction", Director = "Michael Bay", ReleaseYear = 2011, Rating = 8.0 },
            new FavoriteMovie { Id = 5, Rank = 5, Title = "Parasite", Genre = "Thriller", Director = "Bong Joon Ho", ReleaseYear = 2019, Rating = 9.5 }
        );
    }
}

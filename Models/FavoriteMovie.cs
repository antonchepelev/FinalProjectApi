using System.ComponentModel.DataAnnotations;

namespace FinalProjectApi.Models
{
    public class FavoriteMovie
    {
        public int Id { get; set; }

        [Required]
        public int Rank { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Genre { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Director { get; set; } = string.Empty;

        [Range(1888, 9999)]
        public int ReleaseYear { get; set; }

        [Range(0, 10)]
        public double Rating { get; set; }
    }
}

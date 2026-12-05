using System.ComponentModel.DataAnnotations;

namespace FinalProjectApi.Models
{
    public class FavMusic
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Artist { get; set; } = string.Empty;

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Length must be a positive number.")]
        public double Length { get; set; }

        [Required]
        [StringLength(50)]
        public string Genre { get; set; } = string.Empty;
    }
}

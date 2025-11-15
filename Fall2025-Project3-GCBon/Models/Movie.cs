using System.ComponentModel.DataAnnotations;

namespace Fall2025_Project3_GCBon.Models
{
    public class Movie
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = default!;

        [Url]
        [Display(Name = "IMDB Link")]
        public string ImdbUrl { get; set; } = default!;

        [Required]
        [StringLength(50)]
        public string Genre { get; set; } = default!;

        [Display(Name = "Year of Release")]
        [Range(1888, 2100)] // 1888 = first film ever made :)
        public int Year { get; set; }

        [Display(Name = "Poster")]
        public byte[]? Poster { get; set; }
        public ICollection<MovieActor> MovieActors { get; set; } = new List<MovieActor>();

    }
}

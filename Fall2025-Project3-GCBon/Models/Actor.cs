using System.ComponentModel.DataAnnotations;

namespace Fall2025_Project3_GCBon.Models
{
    public class Actor
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = default!;

        [StringLength(100)]
        public string Gender { get; set; } = default!;

        [Required]
        public int Age { get; set; } = default!;

        [Display(Name = "IMDB Link")]
        [Url]
        public string IMDB { get; set; } = default!;

        [Display(Name = "Photo")]
        public byte[]? Poster { get; set; }
        public ICollection<MovieActor> MovieActors { get; set; } = new List<MovieActor>();

    }
}

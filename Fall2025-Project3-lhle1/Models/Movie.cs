using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace Fall2025_Project3_lhle1.Models
{
    public class Movie
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        [Display(Name = "IMDB URL")]
        public string ImdbUrl { get; set; } = string.Empty;

        [Required]
        public string Genre { get; set; } = string.Empty;

        public int Year { get; set; }

        public byte[]? Poster { get; set; }

        // navigation to relationships
        public ICollection<ActorMovie> ActorMovies { get; set; } = new List<ActorMovie>();
    }
}

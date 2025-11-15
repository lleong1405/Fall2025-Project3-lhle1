using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace Fall2025_Project3_lhle1.Models
{
    public class Actor
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Gender { get; set; } = string.Empty;

        public int Age { get; set; }

        [Required]
        [Display(Name = "IMDB URL")]
        public string ImdbUrl { get; set; } = string.Empty;

        public byte[]? Photo { get; set; }

        // navigation to relationships
        public ICollection<ActorMovie> ActorMovies { get; set; } = new List<ActorMovie>();
    }
}

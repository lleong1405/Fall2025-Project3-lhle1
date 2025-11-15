using System.ComponentModel.DataAnnotations;

namespace Fall2025_Project3_lhle1.Models
{
    public class ActorMovie
    {
        public int Id { get; set; }

        [Required]
        public int ActorId { get; set; }
        public Actor? Actor { get; set; }

        [Required]
        public int MovieId { get; set; }
        public Movie? Movie { get; set; }
    }
}

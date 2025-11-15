using System.Collections.Generic;

namespace Fall2025_Project3_lhle1.Models
{
    public class ActorDetailsViewModel
    {
        public Actor Actor { get; set; } = null!;
        public List<Movie> Movies { get; set; } = new();
        public List<ReviewSentiment> Reviews { get; set; } = new();

        // New fields for the heading
        public string OverallSentimentLabel { get; set; } = string.Empty;
        public double OverallScore { get; set; }
    }
}

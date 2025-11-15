using System.Collections.Generic;

namespace Fall2025_Project3_lhle1.Models
{
    public class MovieDetailsViewModel
    {
        public Movie Movie { get; set; } = null!;
        public List<Actor> Actors { get; set; } = new();
        public List<ReviewSentiment> Reviews { get; set; } = new();

        // NEW: overall sentiment summary for the heading
        public string OverallSentimentLabel { get; set; } = string.Empty;
        public double OverallScore { get; set; }
    }
}

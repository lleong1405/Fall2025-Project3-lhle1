using System.Collections.Generic;
using System.Threading.Tasks;
using Fall2025_Project3_lhle1.Models;

namespace Fall2025_Project3_lhle1.Services
{
    public interface IAiSentimentService
    {
        Task<List<ReviewSentiment>> GetMovieReviewsAsync(
            Movie movie,
            IEnumerable<Actor> actors);

        Task<List<ReviewSentiment>> GetActorTweetsAsync(
            Actor actor,
            IEnumerable<Movie> movies);
    }
}

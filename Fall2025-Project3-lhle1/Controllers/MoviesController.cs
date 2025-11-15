using System.Linq;
using Fall2025_Project3_lhle1.Data;
using Fall2025_Project3_lhle1.Models;
using Fall2025_Project3_lhle1.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;


namespace Fall2025_Project3_lhle1.Controllers
{
    public class MoviesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IAiSentimentService _aiSentimentService;

        public MoviesController(ApplicationDbContext context,
                                IAiSentimentService aiSentimentService)
        {
            _context = context;
            _aiSentimentService = aiSentimentService;
        }

        // GET: Movies
        public async Task<IActionResult> Index()
        {
            var movies = await _context.Movies.ToListAsync();
            return View(movies);
        }

        // GET: Movies/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Movies == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies
                .Include(m => m.ActorMovies)
                    .ThenInclude(am => am.Actor)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie == null)
            {
                return NotFound();
            }

            var actors = (movie.ActorMovies ?? new List<ActorMovie>())
                .Where(am => am.Actor != null)
                .Select(am => am.Actor!)
                .ToList();

            var viewModel = new MovieDetailsViewModel
            {
                Movie = movie,
                Actors = actors,
                Reviews = new List<ReviewSentiment>(),
                OverallSentimentLabel = string.Empty,
                OverallScore = 0.0
            };

            try
            {
                var reviews = await _aiSentimentService.GetMovieReviewsAsync(movie, actors);
                viewModel.Reviews = reviews;

                if (reviews.Any())
                {
                    var avg = reviews.Average(r => r.Score);
                    viewModel.OverallScore = avg;
                    viewModel.OverallSentimentLabel =
                        avg > 0.05 ? "Overall Positive"
                      : avg < -0.05 ? "Overall Negative"
                      : "Overall Neutral";
                }
            }
            catch
            {
                // If AI call fails, just leave Reviews empty and sentiment blank.
            }

            return View(viewModel);
        }





        // GET: Movies/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Movies/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Id,Title,ImdbUrl,Genre,Year")] Movie movie,
            IFormFile? posterFile)
        {
            if (posterFile != null && posterFile.Length > 0)
            {
                using var ms = new MemoryStream();
                await posterFile.CopyToAsync(ms);
                movie.Poster = ms.ToArray();
            }

            if (ModelState.IsValid)
            {
                _context.Add(movie);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(movie);
        }

        // GET: Movies/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies.FindAsync(id);
            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }

        // POST: Movies/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,Title,ImdbUrl,Genre,Year")] Movie movie,
            IFormFile? posterFile)
        {
            if (id != movie.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(movie);
            }

            var existingMovie = await _context.Movies.FindAsync(id);
            if (existingMovie == null)
            {
                return NotFound();
            }

            // Update scalar properties
            existingMovie.Title = movie.Title;
            existingMovie.ImdbUrl = movie.ImdbUrl;
            existingMovie.Genre = movie.Genre;
            existingMovie.Year = movie.Year;

            // Replace poster only if a new file is uploaded
            if (posterFile != null && posterFile.Length > 0)
            {
                using var ms = new MemoryStream();
                await posterFile.CopyToAsync(ms);
                existingMovie.Poster = ms.ToArray();
            }

            try
            {
                _context.Update(existingMovie);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MovieExists(existingMovie.Id))
                {
                    return NotFound();
                }

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Movies/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies
                .FirstOrDefaultAsync(m => m.Id == id);
            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }

        // POST: Movies/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie != null)
            {
                _context.Movies.Remove(movie);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool MovieExists(int id)
        {
            return _context.Movies.Any(e => e.Id == id);
        }
    }
}

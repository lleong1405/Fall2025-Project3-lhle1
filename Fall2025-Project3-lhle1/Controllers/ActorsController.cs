using Fall2025_Project3_lhle1.Data;
using Fall2025_Project3_lhle1.Models;
using Fall2025_Project3_lhle1.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace Fall2025_Project3_lhle1.Controllers
{
    public class ActorsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IAiSentimentService _aiSentimentService;

        public ActorsController(ApplicationDbContext context,
                                IAiSentimentService aiSentimentService)
        {
            _context = context;
            _aiSentimentService = aiSentimentService;
        }

        // GET: Actors
        public async Task<IActionResult> Index()
        {
            var actors = await _context.Actors.ToListAsync();
            return View(actors);
        }

        // GET: Actors/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Actors == null)
            {
                return NotFound();
            }

            var actor = await _context.Actors
                .Include(a => a.ActorMovies)
                    .ThenInclude(am => am.Movie)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (actor == null)
            {
                return NotFound();
            }

            var movies = (actor.ActorMovies ?? new List<ActorMovie>())
                .Where(am => am.Movie != null)
                .Select(am => am.Movie!)
                .ToList();

            var viewModel = new ActorDetailsViewModel
            {
                Actor = actor,
                Movies = movies,
                Reviews = new List<ReviewSentiment>(),
                OverallSentimentLabel = string.Empty,
                OverallScore = 0.0
            };

            try
            {
                var reviews = await _aiSentimentService.GetActorTweetsAsync(actor, movies);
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
                // If AI call fails, leave Reviews empty and sentiment blank
            }

            return View(viewModel);
        }




        // GET: Actors/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Actors/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Id,Name,Gender,Age,ImdbUrl")] Actor actor,
            IFormFile? photoFile)
        {
            if (photoFile != null && photoFile.Length > 0)
            {
                using var ms = new MemoryStream();
                await photoFile.CopyToAsync(ms);
                actor.Photo = ms.ToArray();
            }

            if (ModelState.IsValid)
            {
                _context.Add(actor);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(actor);
        }

        // GET: Actors/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var actor = await _context.Actors.FindAsync(id);
            if (actor == null)
            {
                return NotFound();
            }

            return View(actor);
        }

        // POST: Actors/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,Name,Gender,Age,ImdbUrl")] Actor actor,
            IFormFile? photoFile)
        {
            if (id != actor.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(actor);
            }

            var existingActor = await _context.Actors.FindAsync(id);
            if (existingActor == null)
            {
                return NotFound();
            }

            existingActor.Name = actor.Name;
            existingActor.Gender = actor.Gender;
            existingActor.Age = actor.Age;
            existingActor.ImdbUrl = actor.ImdbUrl;

            if (photoFile != null && photoFile.Length > 0)
            {
                using var ms = new MemoryStream();
                await photoFile.CopyToAsync(ms);
                existingActor.Photo = ms.ToArray();
            }

            try
            {
                _context.Update(existingActor);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ActorExists(existingActor.Id))
                {
                    return NotFound();
                }

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Actors/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var actor = await _context.Actors
                .FirstOrDefaultAsync(a => a.Id == id);
            if (actor == null)
            {
                return NotFound();
            }

            return View(actor);
        }

        // POST: Actors/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var actor = await _context.Actors.FindAsync(id);
            if (actor != null)
            {
                _context.Actors.Remove(actor);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool ActorExists(int id)
        {
            return _context.Actors.Any(e => e.Id == id);
        }
    }
}

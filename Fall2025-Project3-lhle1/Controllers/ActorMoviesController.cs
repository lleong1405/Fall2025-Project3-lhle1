using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Fall2025_Project3_lhle1.Data;
// Remove the duplicate using directive below
// using Fall2025_Project3_lhle1.Models;  // ✅ keep this one
using Fall2025_Project3_lhle1.Models;  // ✅ keep this one



namespace Fall2025_Project3_lhle1.Controllers
{
    public class ActorMoviesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ActorMoviesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: ActorMovies
        public async Task<IActionResult> Index()
        {
            var relationships = _context.ActorMovies
                .Include(am => am.Actor)
                .Include(am => am.Movie)
                .OrderBy(am => am.Actor.Name)
                .ThenBy(am => am.Movie.Title);

            return View(await relationships.ToListAsync());
        }

        // GET: ActorMovies/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var actorMovie = await _context.ActorMovies
                .Include(am => am.Actor)
                .Include(am => am.Movie)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (actorMovie == null)
            {
                return NotFound();
            }

            return View(actorMovie);
        }

        // GET: ActorMovies/Create
        public IActionResult Create()
        {
            ViewData["ActorId"] = new SelectList(
                _context.Actors.OrderBy(a => a.Name),
                "Id",
                "Name");

            ViewData["MovieId"] = new SelectList(
                _context.Movies.OrderBy(m => m.Title),
                "Id",
                "Title");

            return View();
        }

        // POST: ActorMovies/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ActorId,MovieId")] ActorMovie actorMovie)
        {
            // Prevent duplicate links between the same actor and movie
            bool exists = await _context.ActorMovies
                .AnyAsync(am => am.ActorId == actorMovie.ActorId &&
                                am.MovieId == actorMovie.MovieId);

            if (exists)
            {
                ModelState.AddModelError(string.Empty, "This actor is already linked to this movie.");
            }

            if (ModelState.IsValid)
            {
                _context.Add(actorMovie);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // Rebuild dropdowns if validation fails
            ViewData["ActorId"] = new SelectList(
                _context.Actors.OrderBy(a => a.Name),
                "Id",
                "Name",
                actorMovie.ActorId);

            ViewData["MovieId"] = new SelectList(
                _context.Movies.OrderBy(m => m.Title),
                "Id",
                "Title",
                actorMovie.MovieId);

            return View(actorMovie);
        }

        // GET: ActorMovies/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var actorMovie = await _context.ActorMovies.FindAsync(id);
            if (actorMovie == null)
            {
                return NotFound();
            }

            ViewData["ActorId"] = new SelectList(
                _context.Actors.OrderBy(a => a.Name),
                "Id",
                "Name",
                actorMovie.ActorId);

            ViewData["MovieId"] = new SelectList(
                _context.Movies.OrderBy(m => m.Title),
                "Id",
                "Title",
                actorMovie.MovieId);

            return View(actorMovie);
        }

        // POST: ActorMovies/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,ActorId,MovieId")] ActorMovie actorMovie)
        {
            if (id != actorMovie.Id)
            {
                return NotFound();
            }

            // Prevent duplicates when editing (ignore this row's own Id)
            bool exists = await _context.ActorMovies
                .AnyAsync(am => am.Id != actorMovie.Id &&
                                am.ActorId == actorMovie.ActorId &&
                                am.MovieId == actorMovie.MovieId);

            if (exists)
            {
                ModelState.AddModelError(string.Empty, "This actor is already linked to this movie.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(actorMovie);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ActorMovieExists(actorMovie.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            // Rebuild dropdowns if validation fails
            ViewData["ActorId"] = new SelectList(
                _context.Actors.OrderBy(a => a.Name),
                "Id",
                "Name",
                actorMovie.ActorId);

            ViewData["MovieId"] = new SelectList(
                _context.Movies.OrderBy(m => m.Title),
                "Id",
                "Title",
                actorMovie.MovieId);

            return View(actorMovie);
        }

        // GET: ActorMovies/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var actorMovie = await _context.ActorMovies
                .Include(am => am.Actor)
                .Include(am => am.Movie)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (actorMovie == null)
            {
                return NotFound();
            }

            return View(actorMovie);
        }

        // POST: ActorMovies/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var actorMovie = await _context.ActorMovies.FindAsync(id);
            if (actorMovie != null)
            {
                _context.ActorMovies.Remove(actorMovie);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool ActorMovieExists(int id)
        {
            return _context.ActorMovies.Any(e => e.Id == id);
        }
    }
}

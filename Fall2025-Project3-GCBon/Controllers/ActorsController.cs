using Fall2025_Project3_GCBon.Data;
using Fall2025_Project3_GCBon.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OpenAI.Chat;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using VaderSharp2;

namespace Fall2025_Project3_GCBon.Controllers
{
    public class ActorsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ChatClient _chatClient;
        public ActorsController(ApplicationDbContext context, ChatClient chatClient)
        {
            _context = context;
            _chatClient = chatClient;
        }

        // GET: Actors
        public async Task<IActionResult> Index()
        {
            return View(await _context.Actors.ToListAsync());
        }

        // GET: Actors/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var actor = await _context.Actors
                .Include(m => m.MovieActors)
            .ThenInclude(ma => ma.Movie)
            .FirstOrDefaultAsync(m => m.Id == id);

            if (actor == null)
            {
                return NotFound();
            }

            // Extract Movies
            var movies = actor.MovieActors
                .Where(ma => ma.Movie != null)
                .Select(ma => ma.Movie!)
                .ToList();


            // === AI REVIEW GENERATION ===
            string[] personas =
            {
                "is harsh",
                "loves romance",
                "loves comedy",
                "loves thrillers",
                "loves fantasy",
                "is cynical",
                "is overly optimistic",
                "is a historian",
                "is a sci-fi fan",
                "is a mystery lover"
            };

            var messages = new ChatMessage[]
            {
                new SystemChatMessage(
                    $"You represent a group of 20 Twitter users with different personalities. " +
                    $"Respond with 20 Tweets, each separated by a '|'. " +
                    $"Do NOT label or number them."
                ),
                new UserChatMessage(
                    $"Write a short tweet for the actor {actor.Name}, with the gender {actor.Gender}. "
                )
            };

            var result = await _chatClient.CompleteChatAsync(messages);

            string[] reviews = result.Value.Content[0].Text
                .Split('|')
                .Select(s => s.Trim())
                .ToArray();

            // === SENTIMENT ANALYSIS ===
            var analyzer = new SentimentIntensityAnalyzer();

            var reviewList = new List<ReviewWithSentiment>();

            foreach (var review in reviews)
            {
                var sentiment = analyzer.PolarityScores(review);
                reviewList.Add(new ReviewWithSentiment
                {
                    Review = review,
                    Sentiment = sentiment.Compound
                });
            }

            var vm = new ActorDetailsViewModel
            {
                Actor = actor,
                Movies = movies,
                Reviews = reviewList
            };

            return View(vm);
        }

        // GET: Actors/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Actors/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Gender,Age,IMDB")] Actor actor, IFormFile Photo)
        {
            if (ModelState.IsValid)
            {
                if (Photo != null && Photo.Length > 0)
                {
                    using var ms = new MemoryStream();
                    await Photo.CopyToAsync(ms);
                    actor.Poster = ms.ToArray();
                }
                _context.Add(actor);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(actor);
        }

        public async Task<IActionResult> Poster(int? id)
        {
            if (id == null) return NotFound();

            var actor = await _context.Actors.FindAsync(id);
            if (actor == null || actor.Poster == null) return NotFound();

            return File(actor.Poster, "image/jpeg");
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
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Gender,Age,IMDB")] Actor actor)
        {
            if (id != actor.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(actor);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ActorExists(actor.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(actor);
        }

        // GET: Actors/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var actor = await _context.Actors
                .FirstOrDefaultAsync(m => m.Id == id);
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
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ActorExists(int id)
        {
            return _context.Actors.Any(e => e.Id == id);
        }
    }
}

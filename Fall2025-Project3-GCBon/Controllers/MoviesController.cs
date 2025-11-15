using Azure.AI.OpenAI;
using Fall2025_Project3_GCBon.Data;
using Fall2025_Project3_GCBon.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OpenAI.Chat;
using System;
using System.ClientModel;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;
using VaderSharp2;

namespace Fall2025_Project3_GCBon.Controllers
{
    public class MoviesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ChatClient _chatClient;

        public MoviesController(ApplicationDbContext context, ChatClient chatClient)
        {
            _context = context;
            _chatClient = chatClient;
        }

        // GET: Movies
        public async Task<IActionResult> Index()
        {
            return View(await _context.Movies.ToListAsync());
        }

        // GET: Movies/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies
        .Include(m => m.MovieActors)
            .ThenInclude(ma => ma.Actor)
        .FirstOrDefaultAsync(m => m.Id == id);
            if (movie == null)
            {
                return NotFound();
            }

            // Extract actors
            var actors = movie.MovieActors
                .Where(ma => ma.Actor != null)
                .Select(ma => ma.Actor!)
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
                    $"You represent a group of {personas.Length} film critics with personalities: {string.Join(",", personas)}. " +
                    $"Respond with {personas.Length} reviews, each separated by a '|'. " +
                    $"Do NOT label or number them."
                ),
                new UserChatMessage(
                    $"Write a short review (max 150 words) for the movie {movie.Title}, released {movie.Year}. " +
                    $"Include a rating out of 10."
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

            var vm = new MovieDetailsViewModel
            {
                Movie = movie,
                Actors = actors,
                Reviews = reviewList
            };

            return View(vm);
        }

        // GET: Movies/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Movies/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Title,ImdbUrl,Genre,Year")] Movie movie, IFormFile Photo)
        {
            if (ModelState.IsValid)
            {
                if (Photo != null && Photo.Length > 0)
                {
                    using var ms = new MemoryStream();
                    await Photo.CopyToAsync(ms);
                    movie.Poster = ms.ToArray();
                }
                _context.Add(movie);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(movie);
        }
        public async Task<IActionResult> Poster(int? id)
        {
            if (id == null) return NotFound();

            var movie = await _context.Movies.FindAsync(id);
            if (movie == null || movie.Poster == null) return NotFound();

            return File(movie.Poster, "image/jpeg");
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
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,ImdbUrl,Genre,Year")] Movie movie)
        {
            if (id != movie.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(movie);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MovieExists(movie.Id))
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
            return View(movie);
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
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MovieExists(int id)
        {
            return _context.Movies.Any(e => e.Id == id);
        }
    }
}

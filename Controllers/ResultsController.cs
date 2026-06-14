using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuizBuddyAPI.Models;

namespace QuizBuddyAPI.Controllers
{
    [ApiController]
    [Route("api/results")]
    public class ResultsController : Controller
    {
        private readonly QuizBuddyContext _context;

        public ResultsController(QuizBuddyContext context)
        {
            _context = context;
        }

        // GET all results
        [HttpGet]
        public async Task<IActionResult> GetResults()
        {
            var results = await _context.Results
                .Include(r => r.User)
                .Include(r => r.Subject)
                .ToListAsync();
            return Ok(results);
        }

        // GET results by user
        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetByUser(
            int userId)
        {
            var results = await _context.Results
                .Where(r => r.UserId == userId)
                .Include(r => r.Subject)
                .ToListAsync();
            return Ok(results);
        }

        // POST save result
        [HttpPost]
        public async Task<IActionResult> SaveResult(
            [FromBody] Result result)
        {
            result.PlayedDate = DateTime.UtcNow;
            result.Score = (decimal)result.CorrectAnswers
                / result.TotalQuestions * 100;
            await _context.Results.AddAsync(result);
            await _context.SaveChangesAsync();
            return Ok(result);
        }
    }
}

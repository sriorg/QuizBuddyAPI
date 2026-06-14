using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuizBuddyAPI.Models;

namespace QuizBuddyAPI.Controllers
{
    [ApiController]
    [Route("api/questions")]
    public class QuestionsController : Controller
    {
        private readonly QuizBuddyContext _context;

        public QuestionsController(QuizBuddyContext context)
        {
            _context = context;
        }

        // GET all questions
        [HttpGet]
        public async Task<IActionResult> GetQuestions()
        {
            var questions = await _context.Questions
                .Include(q => q.Subject)
                .ToListAsync();
            return Ok(questions);
        }

        // GET questions by subject
        [HttpGet("subject/{subjectId}")]
        public async Task<IActionResult> GetBySubject(
            int subjectId)
        {
            var questions = await _context.Questions
                .Where(q => q.SubjectId == subjectId)
                .ToListAsync();
            return Ok(questions);
        }

        // POST create question
        [HttpPost]
        public async Task<IActionResult> CreateQuestion(
            [FromBody] Question question)
        {
            await _context.Questions.AddAsync(question);
            await _context.SaveChangesAsync();
            return Ok(question);
        }
    }
}

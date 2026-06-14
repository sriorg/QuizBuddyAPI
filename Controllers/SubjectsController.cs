using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuizBuddyAPI.Models;

namespace QuizBuddyAPI.Controllers
{
    [ApiController]
    [Route("api/subjects")]
    public class SubjectsController : Controller
    {
        private readonly QuizBuddyContext _context;

        public SubjectsController(QuizBuddyContext context)
        {
            _context = context;
        }

        // GET all subjects
        [HttpGet]
        public async Task<IActionResult> GetSubjects()
        {
            var subjects = await _context.Subjects
                .ToListAsync();
            return Ok(subjects);
        }

        // GET subject by id
        [HttpGet("{id}")]
        public async Task<IActionResult> GetSubject(int id)
        {
            var subject = await _context.Subjects
                .FirstOrDefaultAsync(s => s.Id == id);
            if (subject == null)
                return NotFound();
            return Ok(subject);
        }

        // POST create subject
        [HttpPost]
        public async Task<IActionResult> CreateSubject(
            [FromBody] Subject subject)
        {
            await _context.Subjects.AddAsync(subject);
            await _context.SaveChangesAsync();
            return CreatedAtAction(
                nameof(GetSubject),
                new { id = subject.Id },
                subject);
        }
    }
}

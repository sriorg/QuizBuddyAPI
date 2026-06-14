using System.ComponentModel.DataAnnotations.Schema;

namespace QuizBuddyAPI.Models
{
    public class Result
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("user_id")]
        public int UserId { get; set; }

        [Column("subject_id")]
        public int SubjectId { get; set; }

        [Column("total_questions")]
        public int TotalQuestions { get; set; }

        [Column("correct_answers")]
        public int CorrectAnswers { get; set; }

        [Column("score")]
        public decimal Score { get; set; }

        [Column("played_date")]
        public DateTime PlayedDate { get; set; }

        public User? User { get; set; }
        public Subject? Subject { get; set; }
    }
}

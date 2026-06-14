using System.ComponentModel.DataAnnotations.Schema;

namespace QuizBuddyAPI.Models
{
    public class Question
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("subject_id")]
        public int SubjectId { get; set; }

        [Column("question_text")]
        public string QuestionText { get; set; }

        [Column("option_a")]
        public string OptionA { get; set; }

        [Column("option_b")]
        public string OptionB { get; set; }

        [Column("option_c")]
        public string OptionC { get; set; }

        [Column("option_d")]
        public string OptionD { get; set; }

        [Column("correct_answer")]
        public char CorrectAnswer { get; set; }

        [Column("difficulty_level")]
        public string DifficultyLevel { get; set; }

        [Column("age_group")]
        public string AgeGroup { get; set; }

        public Subject? Subject { get; set; }
    }
}

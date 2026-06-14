using System.ComponentModel.DataAnnotations.Schema;

namespace QuizBuddyAPI.Models
{
    public class Subject
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("name")]
        public string Name { get; set; }

        [Column("age_group")]
        public string AgeGroup { get; set; }
    }
}

using System.ComponentModel.DataAnnotations.Schema;

namespace QuizBuddyAPI.Models
{
    public class User
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("name")]
        public string Name { get; set; }

        [Column("email")]
        public string Email { get; set; }

        [Column("age_group")]
        public string AgeGroup { get; set; }

        [Column("created_date")]
        public DateTime CreatedDate { get; set; }
    }
}

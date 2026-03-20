using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ktrgiuaky_DoDucDai_2380600402.Models
{
    public class Enrollment
    {
        public int Id { get; set; }

        public string UserId { get; set; }

        public int CourseId { get; set; }

        public DateTime EnrollDate { get; set; }

        [ForeignKey("UserId")]
        public ApplicationUser? User { get; set; }

        public Course? Course { get; set; }
    }
}

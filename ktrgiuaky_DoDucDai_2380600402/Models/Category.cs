using System.ComponentModel.DataAnnotations;

namespace ktrgiuaky_DoDucDai_2380600402.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public ICollection<Course>? Courses { get; set; }
    }
}

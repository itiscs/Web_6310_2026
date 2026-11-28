using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ContosApp.Models
{
    public class Course
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int CourseID { get; set; }

        [Display(Name = "Название курса")]
        public string Title { get; set; }

        [Display(Name = "Кредиты")]
        public int Credits { get; set; }

        [Display(Name = "Записи")]
        public ICollection<Enrollment>? Enrollments { get; set; }

    }
}

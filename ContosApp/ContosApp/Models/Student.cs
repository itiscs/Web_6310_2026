using System.ComponentModel.DataAnnotations;

namespace ContosApp.Models
{
    [Display(Name = "Студент")]
    public class Student
    {
        public int ID { get; set; }

        [Display(Name = "Фамилия")]
        [Required(ErrorMessage = "Обязательно введите имя")]
        //[Range(0, 100, ErrorMessage = "от 0 до 100")]
        //[Compare("FirstMidName")]
        //[RegularExpression("")]
        // [CustomValidation()]
        public string? LastName { get; set; }

        [Display(Name = "Имя")]
        public string FirstMidName { get; set; }

        [Display(Name = "Дата записи")]
        public DateTime EnrollmentDate { get; set; }

        [Display(Name = "Записи")]

        public ICollection<Enrollment>? Enrollments { get; set; }
    }
}

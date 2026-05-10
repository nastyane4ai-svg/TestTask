using System.ComponentModel.DataAnnotations;

namespace StudentRatingApp.Models
{
    public class Student
    {
        public int StudentId { get; set; }

        [Required]
        [Display(Name = "ФИО")]
        public string FullName { get; set; }

        [Range(0, 100)]
        [Display(Name = "Математика")]
        public int Math { get; set; }

        [Range(0, 100)]
        [Display(Name = "Информатика")]
        public int Informatics { get; set; }

        [Range(0, 100)]
        [Display(Name = "Физика")]
        public int Physics { get; set; }

        [Display(Name = "Общий балл")]
        public int TotalScore
        {
            get { return Math + Informatics + Physics; }
        }
    }
}
using System;
using System.ComponentModel.DataAnnotations;

namespace pr3.Models
{
    [MetadataType(typeof(StaffMetadata))]
    public partial class Staff
    {
        // Этот файл только для метаданных
    }

    public class StaffMetadata
    {
        [Required(ErrorMessage = "Имя обязательно для заполнения")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Имя должно содержать от 2 до 50 символов")]
        [RegularExpression(@"^[а-яА-ЯёЁa-zA-Z\s\-]+$", ErrorMessage = "Имя может содержать только буквы, пробелы и дефисы")]
        public string first_name { get; set; }

        [Required(ErrorMessage = "Фамилия обязательна для заполнения")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Фамилия должна содержать от 2 до 50 символов")]
        [RegularExpression(@"^[а-яА-ЯёЁa-zA-Z\s\-]+$", ErrorMessage = "Фамилия может содержать только буквы, пробелы и дефисы")]
        public string last_name { get; set; }

        [Required(ErrorMessage = "Должность обязательна для заполнения")]
        [StringLength(50, ErrorMessage = "Должность не может быть длиннее 50 символов")]
        public string position { get; set; }

        [Required(ErrorMessage = "Телефон обязателен для заполнения")]
        [RegularExpression(@"^\+?[0-9\s\-\(\)]+$", ErrorMessage = "Введите корректный номер телефона")]
        public string phone_number { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Дата найма")]
        public Nullable<System.DateTime> hire_date { get; set; }
    }
}
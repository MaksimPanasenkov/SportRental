using System.ComponentModel.DataAnnotations;

namespace SportRental.Models.DTOs
{
    public class RegisterRequest
    {
        [Required(ErrorMessage = "Это поле обязательно")]
        [RegularExpression(@"^[a-zA-Zа-яА-ЯёЁ\s\-]+$", ErrorMessage = "Используйте только буквы, пробелы и дефисы")]
        public required string FirstName { get; init; }

        [RegularExpression(@"^[a-zA-Zа-яА-ЯёЁ\s\-]+$", ErrorMessage = "Используйте только буквы, пробелы и дефисы")]
        public string? LastName { get; set; }

        [Required(ErrorMessage = "Это поле обязательно")]
        [RegularExpression(@"^\+7\d{10}$", ErrorMessage = "Номер должен быть в формате +7XXXXXXXXXX")]
        public required string Phone { get; init; }

        [Required(ErrorMessage = "Это поле обязательно")]
        [StringLength(20, MinimumLength = 8, ErrorMessage = "Длина пароля должна быть от 8 до 20 символов")]
        public required string Password { get; init; }
    }
}

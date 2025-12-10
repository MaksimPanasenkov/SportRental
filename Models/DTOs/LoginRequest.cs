using System.ComponentModel.DataAnnotations;

namespace SportRental.Models.DTOs
{
    public class LoginRequest
    {
        public LoginRequest(string phone, string password)
        {
            Phone = phone;
            Password = password;
        }

        [Required(ErrorMessage = "Это поле обязательно")]
        [RegularExpression(@"^\+7\d{10}$", ErrorMessage = "Номер должен быть в формате +7XXXXXXXXXX")]
        public required string Phone { get; init; }

        [Required(ErrorMessage = "Это поле обязательно")]
        [StringLength(20, MinimumLength = 8, ErrorMessage ="Длина пароля должна быть от 8 до 20 символов")]
        public required string Password { get; init; }
    }
}

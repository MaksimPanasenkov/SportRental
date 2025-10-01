namespace SportRental.Models.DTOs
{
    public class LoginRequest
    {
        public LoginRequest(string phone, string password)
        {
            Phone = phone;
            Password = password;
        }

        public required string Phone { get; init; }
        public required string Password { get; init; }
    }
}

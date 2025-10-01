namespace SportRental.Models.DTOs
{
    public class RegisterRequest
    {
        public required string FirstName { get; init; }
        public string? LastName { get; set; }
        public required string Phone { get; init; }
        public required string Password { get; init; }
    }
}

namespace SportRental.Services
{
    class RentalCalculator
    {
        public double DaysRented(DateTime start, DateTime end)
        {
            TimeSpan duration = end - start;
            return duration.TotalDays;
        }
        public decimal CalculateTotalPrice(decimal pricePerDay, double daysRented)
        {
            return pricePerDay * (decimal)daysRented;
        }
    }
}

namespace AluguelCarros.Api.Models
{
    public class Car
    {
        public int Id { get; set; }
        public string Model { get; set; } = null!;
        public string Plate { get; set; } = null!;
        public decimal PricePerDay { get; set; }
        public bool IsAvailable { get; set; } = true;
    }
}
 
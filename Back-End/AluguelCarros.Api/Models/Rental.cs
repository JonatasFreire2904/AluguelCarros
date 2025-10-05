using System;

namespace AluguelCarros.Api.Models
{
    public class Rental
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int CarId { get; set; }
        public DateTime StartDate { get; set; }
        public int Days { get; set; }
        
        public User? User { get; set; }
        public Car? Car { get; set; }
    }
}

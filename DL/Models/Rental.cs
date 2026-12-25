using System;
using System.Collections.Generic;
using System.Text;

namespace DL.Models
{
    public class Rental
    {
        public int IdRental { get; set; }
        public string? Customer { get; set; }
        public string? CarModel { get; set; }
        public DateTime StartDate { get; set; }
        public int Days { get; set; }
        public decimal PricePerDay { get; set; }

    }
}

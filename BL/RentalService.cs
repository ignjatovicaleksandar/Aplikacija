using DL;
using DL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL
{
    public class RentalService
    {
        private readonly RentalRepository _rentalRepository;

        public RentalService(RentalRepository rentalRepository)
        {
            _rentalRepository = rentalRepository;
        }
       public bool DeleteRental(int id)
        {
            return _rentalRepository.Delete(id);
        }
        public List<Rental> GetAllRentals()
        {
            return _rentalRepository.GetAll();
        }
        public List<Rental> GetTop3()
        {
            return _rentalRepository.GetAll()
                .OrderByDescending(r => r.PricePerDay).Take(3).ToList();
        }

        public List<Rental> GetLongerThan(int days)
        {
            return _rentalRepository.GetAll().Where(r => r.Days > days).ToList();
        }
        public decimal CalculateTotal(Rental r)
        {
            decimal ukupno = r.PricePerDay * r.Days;
            if (r.Days > 7)
            {
                ukupno = ukupno - ukupno * 0.1M;
            }
            return ukupno;
        }
        public decimal CalculateRevenue(List<Rental> rentals)
        {
            decimal totalRevenue = 0;
            foreach (var rental in rentals)
            {
                totalRevenue += CalculateTotal(rental);
            }
            return totalRevenue;
        }
        public bool AddRental(Rental rental)
        {
            if (string.IsNullOrWhiteSpace(rental.Customer))
                throw new ArgumentException("Kupac je obavezan");
            if (string.IsNullOrWhiteSpace(rental.CarModel))
                throw new ArgumentException("Automobil je obavezan");
            if (rental.PricePerDay < 0)
                throw new ArgumentException("Cena ne može biti negativna");

            return _rentalRepository.Insert(rental);
        }
    }
}

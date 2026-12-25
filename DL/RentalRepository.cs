using DL.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace DL
{
    public class RentalRepository
    {
        const string _connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=RentHubDB;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30";

        public List<Rental> GetAll()
        {
            List<Rental> rentals = new List<Rental>();
            using (SqlConnection sqlConnection = new SqlConnection(_connectionString))
            {
                sqlConnection.Open();
                SqlCommand command = sqlConnection.CreateCommand();
                command.CommandText = "SELECT * FROM Rentals order by StartDate";
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    Rental rental = new Rental();
                    rental.IdRental = reader.GetInt32(0);
                    rental.Customer = reader.GetString(1);
                    rental.CarModel = reader.GetString(2);
                    rental.StartDate = reader.GetDateTime(3);
                    rental.Days = reader.GetInt32(4);
                    rental.PricePerDay = reader.GetDecimal(5);
                    rentals.Add(rental);
                }

            }
            return rentals;
        }

        public bool Insert(Rental rental)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_connectionString))
            {
                sqlConnection.Open();
                SqlCommand command = sqlConnection.CreateCommand();
                command.CommandText = "INSERT INTO Rentals (Customer, CarModel, StartDate, Days, PricePerDay) VALUES(@Customer, @CarModel, @StartDate, @Days, @PricePerDay)";
                command.Parameters.AddWithValue("@Customer", rental.Customer);
                command.Parameters.AddWithValue("@CarModel", rental.CarModel);
                command.Parameters.AddWithValue("@StartDate", rental.StartDate);
                command.Parameters.AddWithValue("@Days", rental.Days);
                command.Parameters.AddWithValue("@PricePerDay", rental.PricePerDay);
                int rowsAffected = command.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }
        public bool Update(Rental rental)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_connectionString))
            {
                sqlConnection.Open();
                SqlCommand command = sqlConnection.CreateCommand();
                command.CommandText = "UPDATE Rentals SET Customer=@Customer, CarModel=@CarModel, StartDate=@StartDate, Days=@Days, PricePerDay=@PricePerDay WHERE IdRental=@IdRental";
                command.Parameters.AddWithValue("@IdRental", rental.IdRental);
                command.Parameters.AddWithValue("@Customer", rental.Customer);
                command.Parameters.AddWithValue("@CarModel", rental.CarModel);
                command.Parameters.AddWithValue("@StartDate", rental.StartDate);
                command.Parameters.AddWithValue("@Days", rental.Days);
                command.Parameters.AddWithValue("@PricePerDay", rental.PricePerDay);
                int rowsAffected = command.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        public bool Delete(int idRental)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_connectionString))
            {
                sqlConnection.Open();
                SqlCommand command = sqlConnection.CreateCommand();
                command.CommandText = "DELETE FROM Rentals WHERE IdRental=@IdRental";
                command.Parameters.AddWithValue("@IdRental", idRental);
                int rowsAffected = command.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

    }
}

using Microsoft.Data.SqlClient;
using System.ComponentModel;
using System.Security.Cryptography.X509Certificates;

namespace WebApplication30.Models
{


    public enum CarType
    {
        Sedan,
        SuperCar,
        SUV
    }
    public class Car
    {
        public int Id { get; set; }
        public CarType CarType { get; set; }
        public string Make { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
        public decimal Price { get; set; }
        public bool LeatherSeats { get; set; }
    }
    public class ManagerClass
    {
        private string _connectionString;
        public ManagerClass(string connectionString)
        {
            _connectionString = connectionString;

        }
        public void AddCar(Car car)
        {
            using var connection = new SqlConnection(_connectionString);
            var cmd = connection.CreateCommand();
            cmd.CommandText = "insert into cars (make,model,Year,price,cartype,leatherseats) values (@make,@model,@year,@price,@carType,@leatherseats)";
            cmd.Parameters.AddWithValue("@make", car.Make);
            cmd.Parameters.AddWithValue("@model", car.Model);
            cmd.Parameters.AddWithValue("@price", car.Price);
            cmd.Parameters.AddWithValue("@year", car.Year);
            cmd.Parameters.AddWithValue("@carType", car.CarType);
            cmd.Parameters.AddWithValue("@leatherSeats", car.LeatherSeats);
            connection.Open();
            cmd.ExecuteNonQuery();
        }

        public List<Car> GetCars()
        {
            using var connection = new SqlConnection(_connectionString);
            var cmd = connection.CreateCommand();
            cmd.CommandText = "select * from cars";
            var list = new List<Car>();
            connection.Open();
            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Car
                {
                    Id = (int)reader["id"],
                    Make = (string)reader["make"],
                    Model = (string)reader["model"],
                    Year = (int)reader["Year"],
                    Price = (decimal)reader["Price"],
                    CarType = (CarType)reader["carType"],
                    LeatherSeats = (bool)reader["leatherseats"]
                });
            }

            return list;
        }
    }
}

using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessInCSharp
{
    public class WarehouseAdoService
    {
        private readonly string _connectionString;

        public WarehouseAdoService()
        {
            _connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\anam.fatima\Desktop\SperidianInternship\CSharp\Book\Book_CSharp\DataAccessInCSharp\Dataset\WarehouseManagement.mdf;Integrated Security=True;Connect Timeout=30";
        }

        // 1. Create and test connection
        public void TestConnection()
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();
            Console.WriteLine("ADO.NET Connection successful!");
        }

        // 2. Insert a Customer
        public void InsertCustomer(string name, string address, string postalCode, string country, string phone)
        {
            var query = @"INSERT INTO Customers (Id, Name, Address, PostalCode, Country, PhoneNumber) 
                        VALUES (@Id, @Name, @Address, @PostalCode, @Country, @PhoneNumber)";

            using var connection = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@Id", Guid.NewGuid());
            cmd.Parameters.AddWithValue("@Name", name);
            cmd.Parameters.AddWithValue("@Address", address);
            cmd.Parameters.AddWithValue("@PostalCode", postalCode);
            cmd.Parameters.AddWithValue("@Country", country);
            cmd.Parameters.AddWithValue("@PhoneNumber", phone);

            connection.Open();
            cmd.ExecuteNonQuery();
            Console.WriteLine("Customer inserted.");
        }

        // 3. Fetch all customers
        public void GetAllCustomers()
        {
            var query = "SELECT * FROM Customers";

            using var connection = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(query, connection);
            connection.Open();

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                Console.WriteLine($"ID: {reader["Id"]}");
                Console.WriteLine($"Name: {reader["Name"]}");
                Console.WriteLine($"Phone: {reader["PhoneNumber"]}");
                Console.WriteLine(new string('-', 30));
            }
        }

        // 4. Update customer name by ID
        public void UpdateCustomerName(Guid customerId, string newName)
        {
            var query = "UPDATE Customers SET Name = @Name WHERE Id = @Id";

            using var connection = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@Name", newName);
            cmd.Parameters.AddWithValue("@Id", customerId);

            connection.Open();
            int rows = cmd.ExecuteNonQuery();
            Console.WriteLine($"{rows} customer(s) updated.");
        }

        // 5. Delete customer by ID
        public void DeleteCustomer(Guid customerId)
        {
            var query = "DELETE FROM Customers WHERE Id = @Id";

            using var connection = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@Id", customerId);
            connection.Open();

            int rows = cmd.ExecuteNonQuery();
            Console.WriteLine($"{rows} customer(s) deleted.");
        }
    }
}


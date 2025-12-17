using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Dynamic;
using MySqlConnector;

namespace gwen_salon_actual
{
    public class CustomerRepository
    {
        private readonly string _connectionString;

        public CustomerRepository(string connectionString) 
        {
            this._connectionString = connectionString;
        }

        public async void Create(Customer customer) {
            MySqlConnection connection = null;
            MySqlCommand command = null;


            connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            command = new MySqlCommand (
                $"INSERT INTO customer (first_name, last_name, type)" +
                $"VALUES (@first, @last, @type);", connection);

            command.Parameters.AddWithValue("@first", customer.FirstName);
            command.Parameters.AddWithValue("@last", customer.LastName);
            command.Parameters.AddWithValue("@type", customer.CustomerType);

            object result = await command.ExecuteScalarAsync();
            // return System.Convert.ToInt32(result);
        }
        public async Task<Customer> ReadById(int id) 
        {
            MySqlConnection connection = null;
            MySqlCommand command = null;
            MySqlDataReader reader = null;

            connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            command = new MySqlCommand(
                "SELECT customer_id, first_name, last_name, type FROM customer WHERE customer_id = @id;",
                connection);

            command.Parameters.AddWithValue("@id", id);

            reader = await command.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
                return null;

            return new Customer
            (
                reader.GetInt32("customer_id"),
                reader.GetString("first_name"),
                reader.GetString("last_name"),
                reader.GetString("type")
            );
        }
        public async Task<List<Customer>> ReadAll()
        {
            MySqlConnection connection = null;
            MySqlCommand command = null;
            MySqlDataReader reader = null;

            var customers = new List<Customer>();

            connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            command = new MySqlCommand(
                "SELECT customer_id, first_name, last_name, type FROM customer;",
                connection);

            reader = (MySqlDataReader)await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                customers.Add(new Customer
                (
                    reader.GetInt32("customer_id"),
                    reader.GetString("first_name"),
                    reader.GetString("last_name"),
                    reader.GetString("type")
                ));
            }

            return customers;
        }
        public async void Update(Customer customer) 
        {
            MySqlConnection connection = null;
            MySqlCommand command = null;

            connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            /*
            command = new MySqlCommand(
                "UPDATE customer" +
                "SET first_name = @first, last_name = @last, type = @type" +
                "WHERE customer_id = 4;",
                connection);

            */
            command = new MySqlCommand(
                "UPDATE customer SET first_name = @first, last_name = @last, type = @type WHERE customer_id = @id;",
            connection);


            command.Parameters.AddWithValue("@id", customer.CustomerId);
            command.Parameters.AddWithValue("@first", customer.FirstName);
            command.Parameters.AddWithValue("@last", customer.LastName);
            command.Parameters.AddWithValue("@type", customer.CustomerType);

            int affectedRows = await command.ExecuteNonQueryAsync();
            // return affectedRows > 0;
        }
        public async void Delete(int id) 
        {
            MySqlConnection connection = null;
            MySqlCommand command = null;

            connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            command = new MySqlCommand(
                "DELETE FROM customer WHERE customer_id = @id;",
                connection);

            command.Parameters.AddWithValue("@id", id);

            int affectedRows = await command.ExecuteNonQueryAsync();
        }
    }
}

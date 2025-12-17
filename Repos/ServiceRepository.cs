using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gwen_salon_actual
{
    public class ServiceRepository
    {
        private readonly string _connectionString;

        public ServiceRepository(string connectionString)
        {
            this._connectionString = connectionString;
        }

        public async void Create(Service service)
        {
            MySqlConnection connection = null;
            MySqlCommand command = null;


            connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            command = new MySqlCommand(
                $"INSERT INTO service (service_id, name, description)" +
                $"VALUES (@service, @name, @description);", connection);

            command.Parameters.AddWithValue("@service", service.ServiceId);
            command.Parameters.AddWithValue("@name", service.Name);
            command.Parameters.AddWithValue("@description", service.Description);

            object result = await command.ExecuteScalarAsync();
            // return System.Convert.ToInt32(result);
        }
        public async Task<Service> ReadById(int id)
        {
            MySqlConnection connection = null;
            MySqlCommand command = null;
            MySqlDataReader reader = null;

            connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            command = new MySqlCommand(
                "SELECT service_id, name, description FROM service WHERE service_id = @id;",
                connection);

            command.Parameters.AddWithValue("@id", id);

            reader = await command.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
                return null;

            return new Service
            (
                reader.GetInt32("service_id"),
                reader.GetString("name"),
                reader.GetString("description")
            );
        }
        public async Task<List<Service>> ReadAll()
        {
            MySqlConnection connection = null;
            MySqlCommand command = null;
            MySqlDataReader reader = null;

            var customers = new List<Service>();

            connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            command = new MySqlCommand(
                "SELECT service_id, name, description FROM service;",
                connection);

            reader = (MySqlDataReader)await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                customers.Add(new Service
                (
                    reader.GetInt32("service_id"),
                    reader.GetString("name"),
                    reader.GetString("description")
                ));
            }

            return customers;
        }
        public async void Update(Service service)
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
                "UPDATE service SET name = @name, description = @description service_id = @id;",
            connection);


            command.Parameters.AddWithValue("@id", service.ServiceId);
            command.Parameters.AddWithValue("@name", service.Name);
            command.Parameters.AddWithValue("@description", service.Description);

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
                "DELETE FROM service WHERE service_id = @id;",
                connection);

            command.Parameters.AddWithValue("@id", id);

            int affectedRows = await command.ExecuteNonQueryAsync();
        }
    }
}

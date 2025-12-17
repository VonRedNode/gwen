using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace gwen_salon_actual.Repos
{
    public class TransactionRepository
    {
        private readonly string _connectionString;

        public TransactionRepository(string connectionString)
        {
            this._connectionString = connectionString;
        }

        public async void Create(Transaction transaction)
        {
            MySqlConnection connection = null;
            MySqlCommand command = null;


            connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            command = new MySqlCommand(
                $"INSERT INTO transaction (transaction_id, service_id, customer_id, amount, occurred)" +
                $"VALUES (@transaction_id, @service_id, @customer_id, @amount, @occurred);", connection);

            command.Parameters.AddWithValue("@transaction_id", transaction.TransactionId);
            command.Parameters.AddWithValue("@service_id", transaction.ServiceId);
            command.Parameters.AddWithValue("@customer_id", transaction.CustomerId);
            command.Parameters.AddWithValue("@amount", transaction.Amount);
            command.Parameters.AddWithValue("@occurred", transaction.Occurred);


            object result = await command.ExecuteScalarAsync();
            // return System.Convert.ToInt32(result);
        }
        public async Task<Transaction> ReadById(int id)
        {
            MySqlConnection connection = null;
            MySqlCommand command = null;
            MySqlDataReader reader = null;

            connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            command = new MySqlCommand(
                "SELECT transaction_id, service_id, customer_id, amount, occurred FROM transaction WHERE transaction_id = @id;",
                connection);

            command.Parameters.AddWithValue("@id", id);

            reader = await command.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
                return null;

            return new Transaction
            (
                reader.GetInt32("transaction_id"),
                reader.GetInt32("service_id"),
                reader.GetInt32("customer_id"),
                reader.GetInt32("amount"),
                reader.GetDateTime("occurred")
            );
        }
        public async Task<List<Transaction>> ReadAll()
        {
            MySqlConnection connection = null;
            MySqlCommand command = null;
            MySqlDataReader reader = null;

            var transactions = new List<Transaction>();

            connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            command = new MySqlCommand(
                "SELECT transaction_id, service_id, customer_id, amount, occurred FROM transaction;",
                connection);

            reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                transactions.Add(new Transaction
                (
                    reader.GetInt32("transaction_id"),
                    reader.GetInt32("service_id"),
                    reader.GetInt32("customer_id"),
                    reader.GetInt32("amount"),
                    reader.GetDateTime("occurred")
                ));
            }

            return transactions;
        }
        public async void Update(Transaction transaction)
        {
            MySqlConnection connection = null;
            MySqlCommand command = null;

            connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            command = new MySqlCommand(
                "UPDATE transaction SET transaction_id = @transaction_id, service_id = @service_id, customer_id = @customer_id, amount = @amount, occurred = @occurred;",
            connection);


            command.Parameters.AddWithValue("@transaction_id", transaction.TransactionId);
            command.Parameters.AddWithValue("@service_id", transaction.ServiceId);
            command.Parameters.AddWithValue("@customer_id", transaction.CustomerId);
            command.Parameters.AddWithValue("@amount", transaction.Amount);
            command.Parameters.AddWithValue("@occurred", transaction.Occurred);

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
                "DELETE FROM transaction WHERE transaction_id = @id;",
                connection);

            command.Parameters.AddWithValue("@id", id);
            int affectedRows = await command.ExecuteNonQueryAsync();
        }
    }
}

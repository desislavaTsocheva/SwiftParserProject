using Microsoft.Data.Sqlite;
using Transaction = SwiftParserApp.Models.Transaction;

namespace SwiftParserApp.Data
{
    public static class DatabaseContext
    {
        private const string ConnectionString = "Data Source=swift_messages.db";
        public static void Initialize()
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            var createTableSql = @"
            CREATE TABLE IF NOT EXISTS Transactions (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Reference TEXT,
            Amount REAL,
            Currency TEXT,
            SenderAccount TEXT,
            SenderNameAndAddress TEXT,
            ReceiverAccount TEXT,
            ReceiverNameAndAddress TEXT,
            PaymentDetails TEXT,
            ChargeDetails TEXT
            )";

            using var command = new SqliteCommand(createTableSql, connection);
            command.ExecuteNonQuery();
        }

        public static void SaveTransaction(Transaction transaction)
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            string insertSql = @"
            INSERT INTO Transactions (Reference, Amount, Currency, SenderAccount, SenderNameAndAddress, ReceiverAccount, ReceiverNameAndAddress, PaymentDetails, ChargeDetails) 
            VALUES (@Reference, @Amount, @Currency, @SenderAccount, @SenderNameAndAddress, @ReceiverAccount, @ReceiverNameAndAddress, @PaymentDetails, @ChargeDetails);";

            using var command = new SqliteCommand(insertSql, connection);

            command.Parameters.AddWithValue("@Reference", (object?)transaction.Reference ?? DBNull.Value);
            command.Parameters.AddWithValue("@Amount", transaction.Amount);
            command.Parameters.AddWithValue("@Currency", (object?)transaction.Currency ?? DBNull.Value);
            command.Parameters.AddWithValue("@SenderAccount", (object?)transaction.SenderAccount ?? DBNull.Value);
            command.Parameters.AddWithValue("@ReceiverAccount", (object?)transaction.ReceiverAccount ?? DBNull.Value);
            command.Parameters.AddWithValue("@SenderNameAndAddress", (object?)transaction.SenderNameAndAddress ?? DBNull.Value);
            command.Parameters.AddWithValue("@ReceiverNameAndAddress", (object?)transaction.ReceiverNameAndAddress ?? DBNull.Value);
            command.Parameters.AddWithValue("@PaymentDetails", (object?)transaction.PaymentDetails ?? DBNull.Value);
            command.Parameters.AddWithValue("@ChargeDetails", (object?)transaction.ChargeDetails ?? DBNull.Value);
            command.ExecuteNonQuery();

            var idSql = "SELECT last_insert_rowid();";
            using var idCommand = new SqliteCommand(idSql, connection);

            var newId = idCommand.ExecuteScalar();
            if (newId != null)
            {
                transaction.Id = Convert.ToInt32(newId);
            }
        }
    }
}

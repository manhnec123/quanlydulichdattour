using System.Data;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace DAL.Helper
{
    /// <summary>Gọi stored procedure, cách dùng giống DatabaseHelper của bài mẫu.</summary>
    public class DatabaseHelper : IDatabaseHelper
    {
        private readonly string StrConnection;

        public DatabaseHelper(IConfiguration configuration)
        {
            StrConnection = configuration["ConnectionStrings:DefaultConnection"];
        }

        public DataTable ExecuteSProcedureReturnDataTable(out string msgError, string sprocedureName, params object[] paramObjects)
        {
            msgError = "";
            var table = new DataTable();
            try
            {
                using var connection = new SqlConnection(StrConnection);
                using var command = CreateCommand(connection, sprocedureName, paramObjects);
                using var adapter = new SqlDataAdapter(command);
                adapter.Fill(table); // tự mở và đóng kết nối
            }
            catch (Exception exception)
            {
                msgError = exception.ToString();
            }
            return table;
        }

        public object ExecuteScalarSProcedureWithTransaction(out string msgError, string sprocedureName, params object[] paramObjects)
        {
            msgError = "";
            try
            {
                using var connection = new SqlConnection(StrConnection);
                connection.Open();
                // Ra khỏi using mà chưa Commit thì transaction tự hoàn tác
                using var transaction = connection.BeginTransaction();
                using var command = CreateCommand(connection, sprocedureName, paramObjects);
                command.Transaction = transaction;
                var result = command.ExecuteScalar();
                transaction.Commit();
                return result;
            }
            catch (Exception exception)
            {
                msgError = exception.ToString();
                return null;
            }
        }

        private static SqlCommand CreateCommand(SqlConnection connection, string sprocedureName, object[] paramObjects)
        {
            var command = new SqlCommand(sprocedureName, connection) { CommandType = CommandType.StoredProcedure };
            for (int i = 0; i + 1 < paramObjects.Length; i += 2)
                command.Parameters.Add(new SqlParameter((string)paramObjects[i], paramObjects[i + 1] ?? DBNull.Value));
            return command;
        }
    }
}

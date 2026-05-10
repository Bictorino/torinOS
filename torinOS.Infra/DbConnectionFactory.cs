using System.Configuration;
using System.Data.Common;
using System.Threading.Tasks;
using Npgsql;

namespace torinOS.Infra
{
    public static class DbConnectionFactory
    {
        private static readonly string _connectionString =
            ConfigurationManager.ConnectionStrings["TorinOS"].ConnectionString;

        public static NpgsqlConnection CreateConnection() =>
            new NpgsqlConnection(_connectionString);

        public static async Task SetAuditUserAsync(DbConnection conn, DbTransaction tx)
        {
            var npConn = (NpgsqlConnection)conn;
            var npTx = (NpgsqlTransaction)tx;
            using (var cmd = new NpgsqlCommand(
                "SELECT set_config('app.usuario', @u, true)", npConn, npTx))
            {
                cmd.Parameters.AddWithValue("@u", SessionContext.NomeUsuario);
                await cmd.ExecuteScalarAsync();
            }
        }
    }
}

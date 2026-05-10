using System;
using System.Data.Common;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Npgsql;
using torinOS.Repositories.Interfaces;

namespace torinOS.Repositories
{
    public class AuditoriaRepository : IAuditoriaRepository
    {
        public async Task RegistrarAsync(
            string entidade, int idRegistro, string operacao,
            string usuario, object snapshot,
            DbConnection conn, DbTransaction tx)
        {
            const string sql = @"
                INSERT INTO auditoria (entidade, id_registro, operacao, data_hora, usuario, snapshot_json)
                VALUES (@entidade, @idRegistro, @operacao, @dataHora, @usuario, @snapshot)";

            var npConn = (NpgsqlConnection)conn;
            var npTx = (NpgsqlTransaction)tx;
            using (var cmd = new NpgsqlCommand(sql, npConn, npTx))
            {
                cmd.Parameters.AddWithValue("@entidade", entidade);
                cmd.Parameters.AddWithValue("@idRegistro", idRegistro);
                cmd.Parameters.AddWithValue("@operacao", operacao);
                cmd.Parameters.AddWithValue("@dataHora", DateTime.Now);
                cmd.Parameters.AddWithValue("@usuario", (object)usuario ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@snapshot",
                    snapshot != null ? JsonConvert.SerializeObject(snapshot) : (object)DBNull.Value);

                await cmd.ExecuteNonQueryAsync();
            }
        }
    }
}

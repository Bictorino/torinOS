using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;
using System.Threading.Tasks;
using Npgsql;
using torinOS.Entities;
using torinOS.Exceptions;
using torinOS.Common;
using torinOS.Infra;
using torinOS.Repositories.Interfaces;

namespace torinOS.Repositories
{
    public class OrdemServicoRepository : IOrdemServicoRepository
    {
        public async Task<OrdemServico> BuscarPorIdAsync(int id)
        {
            using (var conn = DbConnectionFactory.CreateConnection())
            {
                await conn.OpenAsync();
                const string sql = @"
                    SELECT os.id, os.cliente_id, c.nome, os.data_abertura, os.data_conclusao,
                           os.status, os.observacao, os.valor_total, os.versao
                    FROM ordens_servico os
                    JOIN clientes c ON c.id = os.cliente_id
                    WHERE os.id = @id";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    using (var r = await cmd.ExecuteReaderAsync())
                    {
                        if (await r.ReadAsync())
                        {
                            var ord = new OsOrd(r);
                            return MapOs(r, ord);
                        }
                        return null;
                    }
                }
            }
        }

        public async Task<IList<ItemOrdemServico>> CarregarItensAsync(int ordemServicoId)
        {
            var lista = new List<ItemOrdemServico>();
            using (var conn = DbConnectionFactory.CreateConnection())
            {
                await conn.OpenAsync();
                const string sql = @"
                    SELECT id, ordem_servico_id, servico_id, produto_id, tipo_item, item_nome,
                           quantidade, valor_unitario, percentual_imposto_aplicado, valor_total_item
                    FROM itens_ordem_servico
                    WHERE ordem_servico_id = @osId
                    ORDER BY id";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@osId", ordemServicoId);
                    using (var r = await cmd.ExecuteReaderAsync())
                    {
                        if (await r.ReadAsync())
                        {
                            var ord = new ItemOrd(r);
                            do { lista.Add(MapItem(r, ord)); } while (await r.ReadAsync());
                        }
                    }
                }
            }
            return lista;
        }

        public async Task<PaginatedResult<OrdemServico>> PesquisarAsync(
            DateTime? dataInicio, DateTime? dataFim,
            int? clienteId, StatusOS? status,
            int pagina, int tamanhoPagina)
        {
            var where = new StringBuilder("WHERE 1=1");
            var ps = new List<NpgsqlParameter>();

            if (dataInicio.HasValue)
            {
                where.Append(" AND os.data_abertura >= @de");
                ps.Add(new NpgsqlParameter("@de", dataInicio.Value.Date));
            }
            if (dataFim.HasValue)
            {
                where.Append(" AND os.data_abertura < @ate");
                ps.Add(new NpgsqlParameter("@ate", dataFim.Value.Date.AddDays(1)));
            }
            if (clienteId.HasValue)
            {
                where.Append(" AND os.cliente_id = @clienteId");
                ps.Add(new NpgsqlParameter("@clienteId", clienteId.Value));
            }
            if (status.HasValue)
            {
                where.Append(" AND os.status = @status");
                ps.Add(new NpgsqlParameter("@status", status.Value.ToString()));
            }

            var baseQuery = @"
                FROM ordens_servico os
                JOIN clientes c ON c.id = os.cliente_id " + where;

            using (var conn = DbConnectionFactory.CreateConnection())
            {
                await conn.OpenAsync();

                var total = 0;
                using (var cmd = new NpgsqlCommand($"SELECT COUNT(*) {baseQuery}", conn))
                {
                    foreach (var p in ps) cmd.Parameters.Add(Clone(p));
                    total = Convert.ToInt32(await cmd.ExecuteScalarAsync());
                }

                var lista = new List<OrdemServico>();
                var sqlData = $@"
                    SELECT os.id, os.cliente_id, c.nome, os.data_abertura, os.data_conclusao,
                           os.status, os.observacao, os.valor_total, os.versao
                    {baseQuery}
                    ORDER BY os.data_abertura DESC
                    LIMIT @lim OFFSET @off";

                using (var cmd = new NpgsqlCommand(sqlData, conn))
                {
                    foreach (var p in ps) cmd.Parameters.Add(Clone(p));
                    cmd.Parameters.AddWithValue("@lim", tamanhoPagina);
                    cmd.Parameters.AddWithValue("@off", (pagina - 1) * tamanhoPagina);
                    using (var r = await cmd.ExecuteReaderAsync())
                    {
                        if (await r.ReadAsync())
                        {
                            var ord = new OsOrd(r);
                            do { lista.Add(MapOs(r, ord)); } while (await r.ReadAsync());
                        }
                    }
                }

                return new PaginatedResult<OrdemServico> { Items = lista, Total = total };
            }
        }

        public async Task<int> InserirAsync(OrdemServico os, DbConnection conn, DbTransaction tx)
        {
            const string sqlOs = @"
                INSERT INTO ordens_servico
                    (cliente_id, data_abertura, data_conclusao, status, observacao, valor_total, versao)
                VALUES (@clienteId, @dataAbertura, @dataConclusao, @status, @observacao, @valorTotal, 1)
                RETURNING id";

            var npConn = (NpgsqlConnection)conn;
            var npTx = (NpgsqlTransaction)tx;

            using (var cmd = new NpgsqlCommand(sqlOs, npConn, npTx))
            {
                AddOsParams(cmd, os);
                os.Id = Convert.ToInt32(await cmd.ExecuteScalarAsync());
            }

            await InserirItensAsync(os, npConn, npTx);
            await InserirHistoricoAsync(os.Id, null, os.Status.ToString(), npConn, npTx);

            return os.Id;
        }

        public async Task AtualizarAsync(OrdemServico os, string statusAnterior, DbConnection conn, DbTransaction tx)
        {
            const string sqlOs = @"
                UPDATE ordens_servico
                SET cliente_id=@clienteId, data_conclusao=@dataConclusao,
                    status=@status, observacao=@observacao,
                    valor_total=@valorTotal, versao=versao+1
                WHERE id=@id AND versao=@versao";

            var npConn = (NpgsqlConnection)conn;
            var npTx = (NpgsqlTransaction)tx;

            using (var cmd = new NpgsqlCommand(sqlOs, npConn, npTx))
            {
                AddOsParams(cmd, os);
                cmd.Parameters.AddWithValue("@id", os.Id);
                cmd.Parameters.AddWithValue("@versao", os.Versao);
                var rows = await cmd.ExecuteNonQueryAsync();
                if (rows == 0)
                    throw new ConcurrencyException();
            }

            using (var cmd = new NpgsqlCommand(
                "DELETE FROM itens_ordem_servico WHERE ordem_servico_id=@osId", npConn, npTx))
            {
                cmd.Parameters.AddWithValue("@osId", os.Id);
                await cmd.ExecuteNonQueryAsync();
            }
            await InserirItensAsync(os, npConn, npTx);

            if (statusAnterior != os.Status.ToString())
                await InserirHistoricoAsync(os.Id, statusAnterior, os.Status.ToString(), npConn, npTx);
        }

        public async Task<bool> ExisteOsParaClienteAsync(int clienteId)
        {
            using (var conn = DbConnectionFactory.CreateConnection())
            {
                await conn.OpenAsync();
                const string sql = "SELECT EXISTS(SELECT 1 FROM ordens_servico WHERE cliente_id=@id)";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", clienteId);
                    return (bool)await cmd.ExecuteScalarAsync();
                }
            }
        }

        private static async Task InserirItensAsync(OrdemServico os, NpgsqlConnection conn, NpgsqlTransaction tx)
        {
            const string sql = @"
                INSERT INTO itens_ordem_servico
                    (ordem_servico_id, servico_id, produto_id, tipo_item, item_nome,
                     quantidade, valor_unitario, percentual_imposto_aplicado, valor_total_item)
                VALUES (@osId, @servicoId, @produtoId, @tipoItem, @itemNome,
                        @qtd, @valorUnit, @percImposto, @totalItem)";

            foreach (var item in os.Itens)
            {
                using (var cmd = new NpgsqlCommand(sql, conn, tx))
                {
                    cmd.Parameters.AddWithValue("@osId", os.Id);
                    cmd.Parameters.AddWithValue("@servicoId", (object)item.ServicoId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@produtoId", (object)item.ProdutoId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@tipoItem", item.TipoItem.ToString());
                    cmd.Parameters.AddWithValue("@itemNome", item.ItemNome ?? "");
                    cmd.Parameters.AddWithValue("@qtd", item.Quantidade);
                    cmd.Parameters.AddWithValue("@valorUnit", item.ValorUnitario);
                    cmd.Parameters.AddWithValue("@percImposto", item.PercentualImpostoAplicado);
                    cmd.Parameters.AddWithValue("@totalItem", item.ValorTotalItem);
                    await cmd.ExecuteNonQueryAsync();
                }
            }
        }

        private static async Task InserirHistoricoAsync(
            int osId, string statusAnterior, string statusNovo,
            NpgsqlConnection conn, NpgsqlTransaction tx)
        {
            const string sql = @"
                INSERT INTO historico_status_os (ordem_servico_id, status_anterior, status_novo, data_hora, usuario)
                VALUES (@osId, @anterior, @novo, @dt, @usuario)";
            using (var cmd = new NpgsqlCommand(sql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@osId", osId);
                cmd.Parameters.AddWithValue("@anterior", (object)statusAnterior ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@novo", statusNovo);
                cmd.Parameters.AddWithValue("@dt", DateTime.Now);
                cmd.Parameters.AddWithValue("@usuario", SessionContext.NomeUsuario);
                await cmd.ExecuteNonQueryAsync();
            }
        }

        private static void AddOsParams(NpgsqlCommand cmd, OrdemServico os)
        {
            cmd.Parameters.AddWithValue("@clienteId", os.ClienteId);
            cmd.Parameters.AddWithValue("@dataAbertura", os.DataAbertura);
            cmd.Parameters.AddWithValue("@dataConclusao", (object)os.DataConclusao ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@status", os.Status.ToString());
            cmd.Parameters.AddWithValue("@observacao", (object)os.Observacao ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@valorTotal", os.ValorTotal);
        }

        private static OrdemServico MapOs(DbDataReader r, OsOrd o) => new OrdemServico
        {
            Id            = r.GetInt32(o.Id),
            ClienteId     = r.GetInt32(o.ClienteId),
            ClienteNome   = r.GetString(o.ClienteNome),
            DataAbertura  = r.GetDateTime(o.DataAbertura),
            DataConclusao = r.IsDBNull(o.DataConclusao) ? (DateTime?)null : r.GetDateTime(o.DataConclusao),
            Status        = (StatusOS)Enum.Parse(typeof(StatusOS), r.GetString(o.Status)),
            Observacao    = r.IsDBNull(o.Observacao) ? null : r.GetString(o.Observacao),
            ValorTotal    = r.GetDecimal(o.ValorTotal),
            Versao        = r.GetInt32(o.Versao)
        };

        private static ItemOrdemServico MapItem(DbDataReader r, ItemOrd o) => new ItemOrdemServico
        {
            Id                       = r.GetInt32(o.Id),
            OrdemServicoId           = r.GetInt32(o.OrdemServicoId),
            ServicoId                = r.IsDBNull(o.ServicoId) ? (int?)null : r.GetInt32(o.ServicoId),
            ProdutoId                = r.IsDBNull(o.ProdutoId) ? (int?)null : r.GetInt32(o.ProdutoId),
            TipoItem                 = (TipoItemComercial)Enum.Parse(typeof(TipoItemComercial), r.GetString(o.TipoItem)),
            ItemNome                 = r.GetString(o.ItemNome),
            Quantidade               = r.GetInt32(o.Quantidade),
            ValorUnitario            = r.GetDecimal(o.ValorUnitario),
            PercentualImpostoAplicado = r.GetDecimal(o.PercentualImpostoAplicado),
            ValorTotalItem           = r.GetDecimal(o.ValorTotalItem)
        };

        private readonly struct OsOrd
        {
            public readonly int Id, ClienteId, ClienteNome, DataAbertura, DataConclusao,
                                Status, Observacao, ValorTotal, Versao;
            internal OsOrd(DbDataReader r)
            {
                Id            = r.GetOrdinal("id");
                ClienteId     = r.GetOrdinal("cliente_id");
                ClienteNome   = r.GetOrdinal("nome");
                DataAbertura  = r.GetOrdinal("data_abertura");
                DataConclusao = r.GetOrdinal("data_conclusao");
                Status        = r.GetOrdinal("status");
                Observacao    = r.GetOrdinal("observacao");
                ValorTotal    = r.GetOrdinal("valor_total");
                Versao        = r.GetOrdinal("versao");
            }
        }

        private readonly struct ItemOrd
        {
            public readonly int Id, OrdemServicoId, ServicoId, ProdutoId, TipoItem,
                                ItemNome, Quantidade, ValorUnitario, PercentualImpostoAplicado, ValorTotalItem;
            internal ItemOrd(DbDataReader r)
            {
                Id                        = r.GetOrdinal("id");
                OrdemServicoId            = r.GetOrdinal("ordem_servico_id");
                ServicoId                 = r.GetOrdinal("servico_id");
                ProdutoId                 = r.GetOrdinal("produto_id");
                TipoItem                  = r.GetOrdinal("tipo_item");
                ItemNome                  = r.GetOrdinal("item_nome");
                Quantidade                = r.GetOrdinal("quantidade");
                ValorUnitario             = r.GetOrdinal("valor_unitario");
                PercentualImpostoAplicado = r.GetOrdinal("percentual_imposto_aplicado");
                ValorTotalItem            = r.GetOrdinal("valor_total_item");
            }
        }

        private static NpgsqlParameter Clone(NpgsqlParameter p) =>
            new NpgsqlParameter(p.ParameterName, p.Value);
    }
}

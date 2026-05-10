using System;
using System.Windows.Forms;
using Npgsql;
using torinOS.Entities;
using torinOS.Exceptions;
using torinOS.Infra;
using torinOS.Services;

namespace torinOS.Forms
{
    public partial class FrmClientes : Form
    {
        private readonly ClienteService _service = new ClienteService();
        private readonly ErrorProvider _errorProvider;
        private const int TamanhoPagina = 20;
        private int _paginaAtual = 1;
        private int _totalPaginas = 1;
        private Cliente _clienteEmEdicao;

        public FrmClientes()
        {
            InitializeComponent();
            _errorProvider = new ErrorProvider { BlinkStyle = ErrorBlinkStyle.NeverBlink };
        }

        private bool ValidarCampos()
        {
            _errorProvider.Clear();
            var ok = true;
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            { _errorProvider.SetError(txtNome, "Campo obrigatório."); ok = false; }
            if (string.IsNullOrWhiteSpace(txtDocumento.Text))
            { _errorProvider.SetError(txtDocumento, "Campo obrigatório."); ok = false; }
            return ok;
        }

        private async void FrmClientes_Load(object sender, EventArgs e) 
        {
            dgvClientes.AutoGenerateColumns = false;
            await PesquisarAsync();
        }            

        private async void BtnPesquisar_Click(object sender, EventArgs e)
        {
            _paginaAtual = 1;
            await PesquisarAsync();
        }

        private void BtnLimpar_Click(object sender, EventArgs e)
        {
            txtNomeFiltro.Clear();
            txtDocFiltro.Clear();
            cmbAtivoFiltro.SelectedIndex = 0;
            _paginaAtual = 1;
        }

        private async void BtnAnterior_Click(object sender, EventArgs e)
        {
            if (_paginaAtual > 1) { _paginaAtual--; await PesquisarAsync(); }
        }

        private async void BtnProxima_Click(object sender, EventArgs e)
        {
            if (_paginaAtual < _totalPaginas) { _paginaAtual++; await PesquisarAsync(); }
        }

        private void BtnNovo_Click(object sender, EventArgs e)
        {
            _clienteEmEdicao = new Cliente();           
            PreencherDetalhe(_clienteEmEdicao);
            ExibirPainel(true);
            txtNome.Focus();
        }

        private void BtnEditar_Click(object sender, EventArgs e)
        {           
            var cliente = GetSelecionado();
            if (cliente == null) { MessageBox.Show("Selecione um cliente.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            _clienteEmEdicao = cliente;
            PreencherDetalhe(_clienteEmEdicao);
            ExibirPainel(true);
            txtNome.Focus();
        }

        private async void BtnExcluir_Click(object sender, EventArgs e)
        {
            var cliente = GetSelecionado();
            if (cliente == null) { MessageBox.Show("Selecione um cliente.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }

            if (cliente.Ativo)
            {
                var possuiOs = await _service.ExisteOsVinculadaAsync(cliente.Id);
                string mensagem = possuiOs
                    ? $"O cliente '{cliente.Nome}' possui Ordens de Serviço vinculadas. Deseja desativá-lo?"
                    : $"Desativar o cliente '{cliente.Nome}'?";

                if (MessageBox.Show(mensagem, "Confirmar",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

                await ExecutarAsync(async () =>
                {
                    await _service.ExcluirAsync(cliente.Id);
                    await PesquisarAsync();
                });
            }
            else
            {
                if (MessageBox.Show($"Ativar o cliente '{cliente.Nome}'?", "Confirmar",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

                await ExecutarAsync(async () =>
                {
                    await _service.AtivarAsync(cliente.Id);
                    await PesquisarAsync();
                });
            }
        }

        private void DgvClientes_SelectionChanged(object sender, EventArgs e)
        {
            var cliente = GetSelecionado();
            btnExcluir.Text = cliente != null && !cliente.Ativo ? "Ativar" : "Desativar";
        }

        private async void BtnSalvar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;
            ColetarDetalhe(_clienteEmEdicao);
            await ExecutarAsync(async () =>
            {
                await _service.SalvarAsync(_clienteEmEdicao);
                ExibirPainel(false);
                await PesquisarAsync();
            });
        }

        private void BtnCancelarDetalhe_Click(object sender, EventArgs e) => ExibirPainel(false);

        private async System.Threading.Tasks.Task PesquisarAsync()
        {
            btnPesquisar.Enabled = false;
            try
            {
                bool? ativo = cmbAtivoFiltro.SelectedIndex == 1 ? true :
                              cmbAtivoFiltro.SelectedIndex == 2 ? false : (bool?)null;

                var result = await _service.PesquisarAsync(
                    txtNomeFiltro.Text, txtDocFiltro.Text, ativo,
                    _paginaAtual, TamanhoPagina);

                _totalPaginas = result.TotalPaginas(TamanhoPagina);
                lblPagina.Text = $"Página {_paginaAtual} de {Math.Max(1, _totalPaginas)}";
                btnAnterior.Enabled = _paginaAtual > 1;
                btnProxima.Enabled = _paginaAtual < _totalPaginas;

                dgvClientes.DataSource = result.Items;
            }
            finally { btnPesquisar.Enabled = true; }
        }

        private async System.Threading.Tasks.Task ExecutarAsync(Func<System.Threading.Tasks.Task> acao)
        {
            try { await acao(); }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message, "Validação", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (PostgresException ex) when (ex.SqlState == "23505")
            {
                MessageBox.Show("Documento já cadastrado para outro cliente.", "Dados duplicados", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (PostgresException ex) when (ex.SqlState == "23503")
            {
                MessageBox.Show("Não é possível excluir: existem registros vinculados a este cliente.", "Restrição", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro inesperado. Consulte o log para detalhes.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Logger.Error("Erro em FrmClientes", ex);
            }
        }

        private Cliente GetSelecionado() =>
            dgvClientes.CurrentRow?.DataBoundItem as Cliente;

        private void PreencherDetalhe(Cliente c)
        {
            txtNome.Text = c.Nome ?? "";
            txtDocumento.Text = c.Documento ?? "";
            cmbTipo.SelectedIndex = c.Tipo == TipoPessoa.Fisica ? 0 : 1;
            txtEmail.Text = c.Email ?? "";
            txtTelefone.Text = c.Telefone ?? "";
            chkAtivo.Checked = c.Ativo;
        }

        private void ColetarDetalhe(Cliente c)
        {
            c.Nome = txtNome.Text.Trim();
            c.Documento = txtDocumento.Text.Trim();
            c.Tipo = cmbTipo.SelectedIndex == 0 ? TipoPessoa.Fisica : TipoPessoa.Juridica;
            c.Email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim();
            c.Telefone = string.IsNullOrWhiteSpace(txtTelefone.Text) ? null : txtTelefone.Text.Trim();
            c.Ativo = chkAtivo.Checked;
        }

        private void ExibirPainel(bool visivel)
        {
            if (!visivel) _errorProvider.Clear();
            pnlDetalhe.Visible = visivel;
        }
    }
}

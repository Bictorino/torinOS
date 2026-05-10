using System;
using System.Windows.Forms;
using Npgsql;
using torinOS.Entities;
using torinOS.Exceptions;
using torinOS.Infra;
using torinOS.Services;

namespace torinOS.Forms
{
    public partial class FrmUsuarios : Form
    {
        private readonly UsuarioService _service = new UsuarioService();
        private readonly ErrorProvider _errorProvider;
        private const int TamanhoPagina = 20;
        private int _paginaAtual = 1;
        private int _totalPaginas = 1;
        private Usuario _usuarioEmEdicao;
        private bool _modoNovo;

        public FrmUsuarios()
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
            if (string.IsNullOrWhiteSpace(txtLogin.Text))
            { _errorProvider.SetError(txtLogin, "Campo obrigatório."); ok = false; }
            if (_modoNovo && string.IsNullOrWhiteSpace(txtSenha.Text))
            { _errorProvider.SetError(txtSenha, "Senha obrigatória para novo usuário."); ok = false; }
            return ok;
        }

        private async void FrmUsuarios_Load(object sender, EventArgs e)
        {
            dgvUsuarios.AutoGenerateColumns = false;
            await PesquisarAsync();
        }

        private async void BtnPesquisar_Click(object sender, EventArgs e) { _paginaAtual = 1; await PesquisarAsync(); }

        private void BtnLimpar_Click(object sender, EventArgs e) { txtNomeFiltro.Clear(); txtLoginFiltro.Clear(); cmbAtivoFiltro.SelectedIndex = 0; _paginaAtual = 1; }

        private async void BtnAnterior_Click(object sender, EventArgs e) { if (_paginaAtual > 1) { _paginaAtual--; await PesquisarAsync(); } }

        private async void BtnProxima_Click(object sender, EventArgs e) { if (_paginaAtual < _totalPaginas) { _paginaAtual++; await PesquisarAsync(); } }

        private void BtnNovo_Click(object sender, EventArgs e)
        {            
            _usuarioEmEdicao = new Usuario();
            PreencherDetalhe(_usuarioEmEdicao, modoNovo: true);
            pnlDetalhe.Visible = true;
            txtNome.Focus();
        }

        private void BtnEditar_Click(object sender, EventArgs e)
        {            
            var u = dgvUsuarios.CurrentRow?.DataBoundItem as Usuario;
            if (u == null) { MessageBox.Show("Selecione um usuário.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            _usuarioEmEdicao = u;
            PreencherDetalhe(u, modoNovo: false);
            pnlDetalhe.Visible = true;
            txtNome.Focus();
        }

        private async void BtnDesativar_Click(object sender, EventArgs e)
        {
            var u = dgvUsuarios.CurrentRow?.DataBoundItem as Usuario;
            if (u == null) { MessageBox.Show("Selecione um usuário.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            var acao = u.Ativo ? "Desativar" : "Ativar";
            if (MessageBox.Show($"{acao} '{u.Nome}'?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            await ExecutarAsync(async () =>
            {
                if (u.Ativo)
                    await _service.DesativarAsync(u.Id);
                else
                    await _service.AtivarAsync(u.Id);
                await PesquisarAsync();
            });
        }

        private void DgvUsuarios_SelectionChanged(object sender, EventArgs e)
        {
            var u = dgvUsuarios.CurrentRow?.DataBoundItem as Usuario;
            btnDesativar.Text = u != null && !u.Ativo ? "Ativar" : "Desativar";
        }

        private async void BtnSalvar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;
            ColetarDetalhe(_usuarioEmEdicao);
            var novaSenha = string.IsNullOrWhiteSpace(txtSenha.Text) ? null : txtSenha.Text;
            await ExecutarAsync(async () =>
            {
                await _service.SalvarAsync(_usuarioEmEdicao, novaSenha);
                pnlDetalhe.Visible = false;
                await PesquisarAsync();
            });
        }

        private void BtnCancelarDetalhe_Click(object sender, EventArgs e)
        {
            _errorProvider.Clear();
            pnlDetalhe.Visible = false;
        }

        private async System.Threading.Tasks.Task PesquisarAsync()
        {
            btnPesquisar.Enabled = false;
            try
            {
                bool? ativo = cmbAtivoFiltro.SelectedIndex == 1 ? true :
                              cmbAtivoFiltro.SelectedIndex == 2 ? false : (bool?)null;
                var result = await _service.PesquisarAsync(txtNomeFiltro.Text, txtLoginFiltro.Text, ativo, _paginaAtual, TamanhoPagina);
                _totalPaginas = result.TotalPaginas(TamanhoPagina);
                lblPagina.Text = $"Página {_paginaAtual} de {Math.Max(1, _totalPaginas)}";
                btnAnterior.Enabled = _paginaAtual > 1;
                btnProxima.Enabled = _paginaAtual < _totalPaginas;
                dgvUsuarios.DataSource = result.Items;
            }
            finally { btnPesquisar.Enabled = true; }
        }

        private async System.Threading.Tasks.Task ExecutarAsync(Func<System.Threading.Tasks.Task> acao)
        {
            try { await acao(); }
            catch (BusinessException ex) { MessageBox.Show(ex.Message, "Validação", MessageBoxButtons.OK, MessageBoxIcon.Information); }
            catch (PostgresException ex) when (ex.SqlState == "23505") { MessageBox.Show("Login já cadastrado para outro usuário.", "Dados duplicados", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            catch (Exception ex) { MessageBox.Show("Erro inesperado.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); Logger.Error("Erro em FrmUsuarios", ex); }
        }

        private void PreencherDetalhe(Usuario u, bool modoNovo)
        {
            _modoNovo = modoNovo;
            _errorProvider.Clear();
            txtNome.Text = u.Nome ?? "";
            txtLogin.Text = u.Login ?? "";
            txtSenha.Clear();
            lblSenha.Text = modoNovo ? "Senha *:" : "Nova Senha:";
            chkAdmin.Checked = u.IsAdmin;
            chkAtivo.Checked = u.Ativo;
        }

        private void ColetarDetalhe(Usuario u)
        {
            u.Nome = txtNome.Text.Trim();
            u.Login = txtLogin.Text.Trim();
            u.IsAdmin = chkAdmin.Checked;
            u.Ativo = chkAtivo.Checked;
        }
    }
}

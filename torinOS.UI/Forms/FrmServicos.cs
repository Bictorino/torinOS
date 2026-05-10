using System;
using System.Windows.Forms;
using torinOS.Entities;
using torinOS.Exceptions;
using torinOS.Infra;
using torinOS.Services;

namespace torinOS.Forms
{
    public partial class FrmServicos : Form
    {
        private readonly ServicoService _service = new ServicoService();
        private readonly ErrorProvider _errorProvider;
        private const int TamanhoPagina = 20;
        private int _paginaAtual = 1;
        private int _totalPaginas = 1;
        private Servico _servicoEmEdicao;

        public FrmServicos()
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
            if (nudValorBase.Value <= 0)
            { _errorProvider.SetError(nudValorBase, "Valor deve ser maior que zero."); ok = false; }
            return ok;
        }

        private async void FrmServicos_Load(object sender, EventArgs e)
        {
            dgvServicos.AutoGenerateColumns = false;
            await PesquisarAsync();
        }

        private async void BtnPesquisar_Click(object sender, EventArgs e) { _paginaAtual = 1; await PesquisarAsync(); }

        private void BtnLimpar_Click(object sender, EventArgs e) { txtNomeFiltro.Clear(); cmbAtivoFiltro.SelectedIndex = 0; _paginaAtual = 1; }

        private async void BtnAnterior_Click(object sender, EventArgs e) { if (_paginaAtual > 1) { _paginaAtual--; await PesquisarAsync(); } }

        private async void BtnProxima_Click(object sender, EventArgs e) { if (_paginaAtual < _totalPaginas) { _paginaAtual++; await PesquisarAsync(); } }

        private void BtnNovo_Click(object sender, EventArgs e)
        {            
            _errorProvider.Clear();
            _servicoEmEdicao = new Servico();
            PreencherDetalhe(_servicoEmEdicao);
            pnlDetalhe.Visible = true;
            txtNome.Focus();
        }

        private void BtnEditar_Click(object sender, EventArgs e)
        {           
            var s = dgvServicos.CurrentRow?.DataBoundItem as Servico;
            if (s == null) { MessageBox.Show("Selecione um serviço.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            _servicoEmEdicao = s;
            PreencherDetalhe(s);
            pnlDetalhe.Visible = true;
            txtNome.Focus();
        }

        private async void BtnDesativar_Click(object sender, EventArgs e)
        {
            var s = dgvServicos.CurrentRow?.DataBoundItem as Servico;
            if (s == null) { MessageBox.Show("Selecione um serviço.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            var acao = s.Ativo ? "Desativar" : "Ativar";
            if (MessageBox.Show($"{acao} '{s.Nome}'?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            await ExecutarAsync(async () =>
            {
                if (s.Ativo)
                    await _service.DesativarAsync(s.Id);
                else
                    await _service.AtivarAsync(s.Id);
                await PesquisarAsync();
            });
        }

        private void DgvServicos_SelectionChanged(object sender, EventArgs e)
        {
            var s = dgvServicos.CurrentRow?.DataBoundItem as Servico;
            btnDesativar.Text = s != null && !s.Ativo ? "Ativar" : "Desativar";
        }

        private async void BtnSalvar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;
            ColetarDetalhe(_servicoEmEdicao);
            await ExecutarAsync(async () => { await _service.SalvarAsync(_servicoEmEdicao); pnlDetalhe.Visible = false; await PesquisarAsync(); });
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
                var result = await _service.PesquisarAsync(txtNomeFiltro.Text, ativo, _paginaAtual, TamanhoPagina);
                _totalPaginas = result.TotalPaginas(TamanhoPagina);
                lblPagina.Text = $"Página {_paginaAtual} de {Math.Max(1, _totalPaginas)}";
                btnAnterior.Enabled = _paginaAtual > 1;
                btnProxima.Enabled = _paginaAtual < _totalPaginas;
                dgvServicos.DataSource = result.Items;
            }
            finally { btnPesquisar.Enabled = true; }
        }

        private async System.Threading.Tasks.Task ExecutarAsync(Func<System.Threading.Tasks.Task> acao)
        {
            try { await acao(); }
            catch (BusinessException ex) { MessageBox.Show(ex.Message, "Validação", MessageBoxButtons.OK, MessageBoxIcon.Information); }
            catch (Exception ex) { MessageBox.Show("Erro inesperado.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); Logger.Error("Erro em FrmServicos", ex); }
        }

        private void PreencherDetalhe(Servico s)
        {
            txtNome.Text = s.Nome ?? "";
            txtDescricao.Text = s.Descricao ?? "";
            txtCodigoInterno.Text = s.CodigoInterno ?? "";
            txtUnidadeMedida.Text = string.IsNullOrWhiteSpace(s.UnidadeMedida) ? "hora" : s.UnidadeMedida;
            nudValorBase.Value = s.ValorBase > 0 ? s.ValorBase : 0;
            nudPercentual.Value = s.PercentualImposto;
            chkAtivo.Checked = s.Ativo;
        }

        private void ColetarDetalhe(Servico s)
        {
            s.Nome = txtNome.Text.Trim();
            s.Descricao = string.IsNullOrWhiteSpace(txtDescricao.Text) ? null : txtDescricao.Text.Trim();
            s.CodigoInterno = string.IsNullOrWhiteSpace(txtCodigoInterno.Text) ? null : txtCodigoInterno.Text.Trim();
            s.UnidadeMedida = string.IsNullOrWhiteSpace(txtUnidadeMedida.Text) ? "hora" : txtUnidadeMedida.Text.Trim();
            s.ValorBase = nudValorBase.Value;
            s.PercentualImposto = nudPercentual.Value;
            s.Ativo = chkAtivo.Checked;
        }
    }
}

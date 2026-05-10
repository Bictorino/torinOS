using System;
using System.Windows.Forms;
using torinOS.Entities;
using torinOS.Exceptions;
using torinOS.Infra;
using torinOS.Services;

namespace torinOS.Forms
{
    public partial class FrmPesquisaOS : Form
    {
        private readonly OrdemServicoService _osService = new OrdemServicoService();
        private readonly ClienteService _clienteService = new ClienteService();
        private const int TamanhoPagina = 20;
        private int _paginaAtual = 1;
        private int _totalPaginas = 1;

        public FrmPesquisaOS()
        {
            InitializeComponent();
        }

        private async void FrmPesquisaOS_Load(object sender, EventArgs e)
        {
            dgvOS.AutoGenerateColumns = false;
            await CarregarClientesAsync();
            await PesquisarAsync();
        }

        private async void BtnPesquisar_Click(object sender, EventArgs e)
        {
            _paginaAtual = 1;
            await PesquisarAsync();
        }

        private void BtnLimpar_Click(object sender, EventArgs e)
        {
            chkUsarDataDe.Checked = false;
            chkUsarDataAte.Checked = false;
            cmbCliente.SelectedIndex = -1;
            cmbStatus.SelectedIndex = 0;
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

        private void BtnNovaOS_Click(object sender, EventArgs e) =>
            AbrirDetalheOS(0);

        private void BtnAbrirOS_Click(object sender, EventArgs e)
        {
            var os = dgvOS.CurrentRow?.DataBoundItem as OrdemServico;
            if (os == null)
            {
                MessageBox.Show("Selecione uma OS.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            AbrirDetalheOS(os.Id);
        }

        private void DgvOS_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var os = dgvOS.Rows[e.RowIndex].DataBoundItem as OrdemServico;
            if (os == null) return;
            AbrirDetalheOS(os.Id);
        }

        private void ChkUsarDataDe_CheckedChanged(object sender, EventArgs e) =>
            dtpDataDe.Enabled = chkUsarDataDe.Checked;

        private void ChkUsarDataAte_CheckedChanged(object sender, EventArgs e) =>
            dtpDataAte.Enabled = chkUsarDataAte.Checked;

        private void AbrirDetalheOS(int osId)
        {
            foreach (Form f in Application.OpenForms)
            {
                if (f is FrmOrdemServicoDetalhe d && d.OsId == osId)
                {
                    d.BringToFront();
                    d.Focus();
                    return;
                }
            }
            var frm = new FrmOrdemServicoDetalhe(osId);
            frm.FormClosed += async (s, ev) => await PesquisarAsync();
            frm.Show();
        }

        private async System.Threading.Tasks.Task PesquisarAsync()
        {
            btnPesquisar.Enabled = false;
            try
            {
                DateTime? dataDe = chkUsarDataDe.Checked ? dtpDataDe.Value : (DateTime?)null;
                DateTime? dataAte = chkUsarDataAte.Checked ? dtpDataAte.Value : (DateTime?)null;
                int? clienteId = cmbCliente.SelectedItem is Cliente c ? (int?)c.Id : null;
                StatusOS? status = null;
                if (cmbStatus.SelectedIndex > 0 && System.Enum.TryParse<StatusOS>(cmbStatus.SelectedItem.ToString(), out var s))
                    status = s;

                var result = await _osService.PesquisarAsync(dataDe, dataAte, clienteId, status, _paginaAtual, TamanhoPagina);
                _totalPaginas = result.TotalPaginas(TamanhoPagina);
                lblPagina.Text = $"Página {_paginaAtual} de {Math.Max(1, _totalPaginas)}";
                btnAnterior.Enabled = _paginaAtual > 1;
                btnProxima.Enabled = _paginaAtual < _totalPaginas;
                dgvOS.DataSource = result.Items;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao pesquisar OS.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Logger.Error("Erro em FrmPesquisaOS.PesquisarAsync", ex);
            }
            finally { btnPesquisar.Enabled = true; }
        }

        private async System.Threading.Tasks.Task CarregarClientesAsync()
        {
            try
            {
                var clientes = await _clienteService.ListarAtivosAsync();
                cmbCliente.DisplayMember = "Nome";
                cmbCliente.ValueMember   = "Id";
                cmbCliente.DataSource    = clientes;
                cmbCliente.SelectedIndex = -1;
            }
            catch (Exception ex) { Logger.Error("Erro ao carregar clientes em FrmPesquisaOS", ex); }
        }
    }
}

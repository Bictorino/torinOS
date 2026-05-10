using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using torinOS.Entities;
using torinOS.Exceptions;
using torinOS.Infra;
using torinOS.Services;

namespace torinOS.Forms
{
    public partial class FrmOrdemServicoDetalhe : Form
    {
        private readonly OrdemServicoService _osService = new OrdemServicoService();
        private readonly ServicoService _servicoService = new ServicoService();
        private readonly ClienteService _clienteService = new ClienteService();
        private readonly ErrorProvider _errorProvider;

        private OrdemServico _os;
        private readonly int _osId;
        public int OsId => _osId;
        private IList<Servico> _servicos = new List<Servico>();

        private BindingSource _bindingSourceItens = new BindingSource();

        public FrmOrdemServicoDetalhe(int osId)
        {
            _osId = osId;
            InitializeComponent();
            _errorProvider = new ErrorProvider { BlinkStyle = ErrorBlinkStyle.NeverBlink };
        }

        private async void FrmOrdemServicoDetalhe_Load(object sender, EventArgs e)
        {
            dgvItens.AutoGenerateColumns = false;
            await CarregarDadosIniciais();

            if (_osId == 0)
            {
                _os = new OrdemServico { DataAbertura = DateTime.Now };
                _bindingSourceItens.DataSource = _os.Itens;
                dgvItens.DataSource = _bindingSourceItens;
                PreencherHeader();
                AtualizarControlesEdicao();
            }
            else
            {
                await CarregarOsAsync();
            }
        }

        private async System.Threading.Tasks.Task CarregarDadosIniciais()
        {
            try
            {
                var clientes = await _clienteService.ListarAtivosAsync();
                cmbCliente.DisplayMember = "Nome";
                cmbCliente.ValueMember   = "Id";
                cmbCliente.DataSource    = clientes.ToList();
                cmbCliente.SelectedIndex = -1;

                _servicos = await _servicoService.ListarAtivosAsync();
                cmbServico.DisplayMember = "Nome";
                cmbServico.ValueMember   = "Id";
                cmbServico.DataSource    = _servicos.ToList();
                cmbServico.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar dados.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Logger.Error("Erro ao carregar dados em FrmOrdemServicoDetalhe", ex);
            }
        }

        private async System.Threading.Tasks.Task CarregarOsAsync()
        {
            try
            {
                _os = await _osService.BuscarComItensAsync(_osId);
                if (_os == null) { MessageBox.Show("OS não encontrada.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); Close(); return; }
                PreencherHeader();
                _bindingSourceItens.DataSource = _os.Itens;
                dgvItens.DataSource = _bindingSourceItens;                
                AtualizarControlesEdicao();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar OS.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Logger.Error("Erro ao carregar OS", ex);
                Close();
            }
        }

        private void PreencherHeader()
        {
            Text = _os.Id == 0 ? "Nova Ordem de Serviço" : $"OS #{_os.Id}";
            lblIdOs.Text = _os.Id == 0 ? "Nova OS" : $"OS #{_os.Id}  |  Versão: {_os.Versao}";

            cmbCliente.SelectedValue = _os.ClienteId;

            dtpDataAbertura.Value = _os.DataAbertura;
            txtObservacao.Text = _os.Observacao ?? "";
            AtualizarComboStatus();
            AtualizarValorTotal();
        }

        private void AtualizarComboStatus()
        {
            cmbStatus.Items.Clear();
            cmbStatus.Items.Add(_os.Status.ToString());
            foreach (var t in _os.TransicoesValidas())
                cmbStatus.Items.Add(t.ToString());
            cmbStatus.SelectedIndex = 0;
        }

        private void RecarregarGridItens()
        {
            _bindingSourceItens.ResetBindings(false);
        }

        private void AtualizarValorTotal()
        {
            _os.RecalcularTotal();
            lblValorTotal.Text = $"Valor Total: {_os.ValorTotal:C2}";
        }

        private void AtualizarControlesEdicao()
        {
            var podeEditar = _os.PodeEditarItens;
            btnAdicionarItem.Enabled = podeEditar;
            btnRemoverItem.Enabled = podeEditar;
            btnSalvar.Enabled = true;
            cmbCliente.Enabled = podeEditar && _os.Id == 0;
        }

        private void BtnAdicionarItem_Click(object sender, EventArgs e)
        {
            if (!_os.PodeEditarItens)
            {
                MessageBox.Show("Não é possível adicionar itens a uma OS concluída ou cancelada.",
                    "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            cmbServico.SelectedIndex = -1;
            nudQuantidade.Value = 1;
            lblValorUnitarioItem.Text = "R$ 0,00";
            lblPercentualItem.Text = "0%";
            lblTotalItem.Text = "R$ 0,00";
            pnlNovoItem.Visible = true;
            cmbServico.Focus();
        }

        private void BtnCancelarItem_Click(object sender, EventArgs e)
        {
            _errorProvider.SetError(cmbServico, "");
            pnlNovoItem.Visible = false;
        }

        private void CmbServico_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (pnlNovoItem.Visible)
                RecalcularNovoItem();
        }

        private void NudQuantidade_ValueChanged(object sender, EventArgs e) => RecalcularNovoItem();

        private void RecalcularNovoItem()
        {
            if (cmbServico.SelectedItem is Servico s)
            {
                var item = new ItemOrdemServico
                {
                    ServicoId = s.Id,
                    Quantidade = (int)nudQuantidade.Value,
                    ValorUnitario = s.ValorBase,
                    PercentualImpostoAplicado = s.PercentualImposto
                };
                item.Calcular();
                lblValorUnitarioItem.Text = s.ValorBase.ToString("C2");
                lblPercentualItem.Text = s.PercentualImposto.ToString("0.##") + "%";
                lblTotalItem.Text = item.ValorTotalItem.ToString("C2");
            }
        }

        private void BtnConfirmarItem_Click(object sender, EventArgs e)
        {
            _errorProvider.SetError(cmbServico, "");
            if (!(cmbServico.SelectedItem is Servico s))
            {
                _errorProvider.SetError(cmbServico, "Selecione um serviço.");
                cmbServico.Focus();
                return;
            }

            var item = new ItemOrdemServico
            {
                ServicoId = s.Id,
                ProdutoId = null,
                TipoItem = TipoItemComercial.Servico,
                ItemNome = s.Nome,
                Quantidade = (int)nudQuantidade.Value,
                ValorUnitario = s.ValorBase,
                PercentualImpostoAplicado = s.PercentualImposto
            };
            item.Calcular();
            _os.Itens.Add(item);
            RecarregarGridItens();
            AtualizarValorTotal();
            pnlNovoItem.Visible = false;
        }

        private void BtnRemoverItem_Click(object sender, EventArgs e)
        {
            if (dgvItens.CurrentRow?.DataBoundItem is ItemOrdemServico item)
            {
                _os.Itens.Remove(item);
                RecarregarGridItens();
                AtualizarValorTotal();
            }
        }

        private bool ValidarHeader()
        {
            _errorProvider.SetError(cmbCliente, "");
            if (cmbCliente.SelectedItem == null)
            {
                _errorProvider.SetError(cmbCliente, "Selecione um cliente.");
                cmbCliente.Focus();
                return false;
            }
            return true;
        }

        private async void BtnSalvar_Click(object sender, EventArgs e)
        {
            if (!ValidarHeader()) return;
            ColetarHeader();
            btnSalvar.Enabled = false;
            try
            {
                await _osService.SalvarAsync(_os);
                MessageBox.Show("OS salva com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (_osId == 0) Close();
                else await CarregarOsAsync();
            }
            catch (ConcurrencyException ex)
            {
                MessageBox.Show(ex.Message, "Conflito", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                if (MessageBox.Show("Deseja recarregar a OS?", "Recarregar",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    await CarregarOsAsync();
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message, "Validação", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro inesperado ao salvar.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Logger.Error("Erro ao salvar OS", ex);
            }
            finally { btnSalvar.Enabled = true; }
        }

        private void BtnCancelar_Click(object sender, EventArgs e) => Close();

        private void ColetarHeader()
        {
            if (cmbCliente.SelectedItem is Cliente c) _os.ClienteId = c.Id;
            _os.DataAbertura = dtpDataAbertura.Value;
            _os.Observacao = string.IsNullOrWhiteSpace(txtObservacao.Text) ? null : txtObservacao.Text.Trim();

            if (cmbStatus.SelectedItem is string statusStr && System.Enum.TryParse<StatusOS>(statusStr, out var status))
            {
                _os.Status = status;
                if (status == StatusOS.Concluida && _os.DataConclusao == null)
                    _os.DataConclusao = DateTime.Now;
            }
        }
    }
}

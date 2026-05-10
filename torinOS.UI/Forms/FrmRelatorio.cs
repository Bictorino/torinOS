using System;
using System.IO;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using torinOS.Entities;
using torinOS.Exceptions;
using torinOS.Infra;
using torinOS.Services;

namespace torinOS.Forms
{
    public partial class FrmRelatorio : Form
    {
        private readonly ClienteService   _clienteService   = new ClienteService();
        private readonly RelatorioService _relatorioService = new RelatorioService();

        public FrmRelatorio()
        {
            InitializeComponent();
        }

        private async void FrmRelatorio_Load(object sender, EventArgs e)
        {
            try
            {
                reportViewer.ProcessingMode = ProcessingMode.Local;

                var clientes = await _clienteService.ListarAtivosAsync();
                cmbCliente.Items.Clear();
                cmbCliente.Items.Add("(Todos)");
                foreach (var c in clientes)
                    cmbCliente.Items.Add(c);
                cmbCliente.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                Logger.Error("Erro ao carregar filtros em FrmRelatorio", ex);
            }
        }

        private async void BtnGerarRelatorio_Click(object sender, EventArgs e)
        {
            btnGerarRelatorio.Enabled = false;
            try
            {
                var rdlcPath = Path.Combine(Application.StartupPath, "Reports", "RelatorioOs.rdlc");
                if (!File.Exists(rdlcPath))
                {
                    MessageBox.Show(
                        "Arquivo de relatório não encontrado:\n" + rdlcPath,
                        "Relatório", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }               
                DateTime? de        = chkUsarDataDe.Checked  ? dtpDataDe.Value.Date             : (DateTime?)null;
                DateTime? ate       = chkUsarDataAte.Checked ? dtpDataAte.Value.Date.AddDays(1)  : (DateTime?)null;
                int?      clienteId = cmbCliente.SelectedItem is Cliente c ? c.Id                : (int?)null;
                string    status    = cmbStatus.SelectedIndex == 0         ? null                : cmbStatus.SelectedItem?.ToString();

                var dados = await _relatorioService.BuscarAsync(de, ate, clienteId, status);

                if (dados.Count == 0)
                {
                    MessageBox.Show(
                        "Nenhuma OS encontrada para os filtros selecionados.",
                        "Relatório", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                
                reportViewer.LocalReport.ReportPath = rdlcPath;
                reportViewer.LocalReport.DataSources.Clear();
                reportViewer.LocalReport.DataSources.Add(
                    new ReportDataSource("RelatorioDataSet", dados));

                reportViewer.RefreshReport();
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                Logger.Error("Erro ao gerar relatório", ex);
                MessageBox.Show(
                    "Erro ao gerar o relatório.\n" + ex.Message,
                    "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnGerarRelatorio.Enabled = true;
            }
        }

        private void chkUsarDataDe_CheckedChanged(object sender, EventArgs e)
        {
            dtpDataDe.Enabled = chkUsarDataDe.Checked;
        }

        private void chkUsarDataAte_CheckedChanged(object sender, EventArgs e)
        {
            dtpDataAte.Enabled = chkUsarDataAte.Checked && dtpDataDe.Enabled;
        }
    }
}

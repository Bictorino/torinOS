namespace torinOS.Forms
{
    partial class FrmRelatorio
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmRelatorio));
            this.grpFiltros = new System.Windows.Forms.GroupBox();
            this.chkUsarDataDe = new System.Windows.Forms.CheckBox();
            this.dtpDataDe = new System.Windows.Forms.DateTimePicker();
            this.chkUsarDataAte = new System.Windows.Forms.CheckBox();
            this.dtpDataAte = new System.Windows.Forms.DateTimePicker();
            this.lblCliente = new System.Windows.Forms.Label();
            this.cmbCliente = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.btnGerarRelatorio = new System.Windows.Forms.Button();
            this.pnlVisualizador = new System.Windows.Forms.Panel();
            this.reportViewer = new Microsoft.Reporting.WinForms.ReportViewer();
            this.grpFiltros.SuspendLayout();
            this.pnlVisualizador.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpFiltros
            // 
            this.grpFiltros.Controls.Add(this.chkUsarDataDe);
            this.grpFiltros.Controls.Add(this.dtpDataDe);
            this.grpFiltros.Controls.Add(this.chkUsarDataAte);
            this.grpFiltros.Controls.Add(this.dtpDataAte);
            this.grpFiltros.Controls.Add(this.lblCliente);
            this.grpFiltros.Controls.Add(this.cmbCliente);
            this.grpFiltros.Controls.Add(this.lblStatus);
            this.grpFiltros.Controls.Add(this.cmbStatus);
            this.grpFiltros.Controls.Add(this.btnGerarRelatorio);
            this.grpFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpFiltros.Location = new System.Drawing.Point(0, 0);
            this.grpFiltros.Name = "grpFiltros";
            this.grpFiltros.Size = new System.Drawing.Size(980, 62);
            this.grpFiltros.TabIndex = 0;
            this.grpFiltros.TabStop = false;
            this.grpFiltros.Text = "Filtros do Relatório";
            // 
            // chkUsarDataDe
            // 
            this.chkUsarDataDe.AutoSize = true;
            this.chkUsarDataDe.Location = new System.Drawing.Point(8, 22);
            this.chkUsarDataDe.Name = "chkUsarDataDe";
            this.chkUsarDataDe.Size = new System.Drawing.Size(50, 20);
            this.chkUsarDataDe.TabIndex = 0;
            this.chkUsarDataDe.Text = "De:";
            this.chkUsarDataDe.CheckedChanged += new System.EventHandler(this.chkUsarDataDe_CheckedChanged);
            // 
            // dtpDataDe
            // 
            this.dtpDataDe.Enabled = false;
            this.dtpDataDe.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDataDe.Location = new System.Drawing.Point(50, 20);
            this.dtpDataDe.Name = "dtpDataDe";
            this.dtpDataDe.Size = new System.Drawing.Size(100, 22);
            this.dtpDataDe.TabIndex = 1;
            // 
            // chkUsarDataAte
            // 
            this.chkUsarDataAte.AutoSize = true;
            this.chkUsarDataAte.Location = new System.Drawing.Point(165, 22);
            this.chkUsarDataAte.Name = "chkUsarDataAte";
            this.chkUsarDataAte.Size = new System.Drawing.Size(52, 20);
            this.chkUsarDataAte.TabIndex = 2;
            this.chkUsarDataAte.Text = "Até:";
            this.chkUsarDataAte.CheckedChanged += new System.EventHandler(this.chkUsarDataAte_CheckedChanged);
            // 
            // dtpDataAte
            // 
            this.dtpDataAte.Enabled = false;
            this.dtpDataAte.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDataAte.Location = new System.Drawing.Point(208, 20);
            this.dtpDataAte.Name = "dtpDataAte";
            this.dtpDataAte.Size = new System.Drawing.Size(100, 22);
            this.dtpDataAte.TabIndex = 3;
            // 
            // lblCliente
            // 
            this.lblCliente.AutoSize = true;
            this.lblCliente.Location = new System.Drawing.Point(323, 23);
            this.lblCliente.Name = "lblCliente";
            this.lblCliente.Size = new System.Drawing.Size(51, 16);
            this.lblCliente.TabIndex = 4;
            this.lblCliente.Text = "Cliente:";
            // 
            // cmbCliente
            // 
            this.cmbCliente.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCliente.Location = new System.Drawing.Point(368, 20);
            this.cmbCliente.Name = "cmbCliente";
            this.cmbCliente.Size = new System.Drawing.Size(180, 24);
            this.cmbCliente.TabIndex = 5;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(562, 23);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(47, 16);
            this.lblStatus.TabIndex = 6;
            this.lblStatus.Text = "Status:";
            // 
            // cmbStatus
            // 
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.Items.AddRange(new object[] {
            "Todos",
            "Aberta",
            "EmAndamento",
            "Concluida",
            "Cancelada"});
            this.cmbStatus.Location = new System.Drawing.Point(606, 20);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(120, 24);
            this.cmbStatus.TabIndex = 7;
            // 
            // btnGerarRelatorio
            // 
            this.btnGerarRelatorio.Location = new System.Drawing.Point(740, 19);
            this.btnGerarRelatorio.Name = "btnGerarRelatorio";
            this.btnGerarRelatorio.Size = new System.Drawing.Size(120, 26);
            this.btnGerarRelatorio.TabIndex = 8;
            this.btnGerarRelatorio.Text = "Gerar Relatório";
            this.btnGerarRelatorio.Click += new System.EventHandler(this.BtnGerarRelatorio_Click);
            // 
            // pnlVisualizador
            // 
            this.pnlVisualizador.Controls.Add(this.reportViewer);
            this.pnlVisualizador.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlVisualizador.Location = new System.Drawing.Point(0, 62);
            this.pnlVisualizador.Name = "pnlVisualizador";
            this.pnlVisualizador.Size = new System.Drawing.Size(980, 518);
            this.pnlVisualizador.TabIndex = 1;
            // 
            // reportViewer
            // 
            this.reportViewer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.reportViewer.Location = new System.Drawing.Point(0, 0);
            this.reportViewer.Name = "reportViewer";
            this.reportViewer.Size = new System.Drawing.Size(980, 518);
            this.reportViewer.TabIndex = 0;
            // 
            // FrmRelatorio
            // 
            this.ClientSize = new System.Drawing.Size(980, 580);
            this.Controls.Add(this.pnlVisualizador);
            this.Controls.Add(this.grpFiltros);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FrmRelatorio";
            this.Text = "Relatório de Ordens de Serviço";
            this.Load += new System.EventHandler(this.FrmRelatorio_Load);
            this.grpFiltros.ResumeLayout(false);
            this.grpFiltros.PerformLayout();
            this.pnlVisualizador.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.GroupBox        grpFiltros;
        private System.Windows.Forms.CheckBox        chkUsarDataDe;
        private System.Windows.Forms.DateTimePicker  dtpDataDe;
        private System.Windows.Forms.CheckBox        chkUsarDataAte;
        private System.Windows.Forms.DateTimePicker  dtpDataAte;
        private System.Windows.Forms.Label           lblCliente;
        private System.Windows.Forms.ComboBox        cmbCliente;
        private System.Windows.Forms.Label           lblStatus;
        private System.Windows.Forms.ComboBox        cmbStatus;
        private System.Windows.Forms.Button          btnGerarRelatorio;
        private System.Windows.Forms.Panel           pnlVisualizador;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer;
    }
}

namespace torinOS.Forms
{
    partial class FrmPesquisaOS
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmPesquisaOS));
            this.pnlAcoes = new System.Windows.Forms.Panel();
            this.btnAbrirOS = new System.Windows.Forms.Button();
            this.btnNovaOS = new System.Windows.Forms.Button();
            this.grpFiltros = new System.Windows.Forms.GroupBox();
            this.btnLimpar = new System.Windows.Forms.Button();
            this.btnPesquisar = new System.Windows.Forms.Button();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbCliente = new System.Windows.Forms.ComboBox();
            this.lblCliente = new System.Windows.Forms.Label();
            this.dtpDataAte = new System.Windows.Forms.DateTimePicker();
            this.chkUsarDataAte = new System.Windows.Forms.CheckBox();
            this.dtpDataDe = new System.Windows.Forms.DateTimePicker();
            this.chkUsarDataDe = new System.Windows.Forms.CheckBox();
            this.dgvOS = new System.Windows.Forms.DataGridView();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCliente = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDataAbertura = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colValorTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDataConclusao = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlPaginacao = new System.Windows.Forms.Panel();
            this.btnProxima = new System.Windows.Forms.Button();
            this.lblPagina = new System.Windows.Forms.Label();
            this.btnAnterior = new System.Windows.Forms.Button();
            this.pnlAcoes.SuspendLayout();
            this.grpFiltros.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOS)).BeginInit();
            this.pnlPaginacao.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlAcoes
            // 
            this.pnlAcoes.Controls.Add(this.btnAbrirOS);
            this.pnlAcoes.Controls.Add(this.btnNovaOS);
            this.pnlAcoes.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAcoes.Location = new System.Drawing.Point(0, 0);
            this.pnlAcoes.Margin = new System.Windows.Forms.Padding(4);
            this.pnlAcoes.Name = "pnlAcoes";
            this.pnlAcoes.Size = new System.Drawing.Size(1307, 49);
            this.pnlAcoes.TabIndex = 0;
            // 
            // btnAbrirOS
            // 
            this.btnAbrirOS.Location = new System.Drawing.Point(155, 10);
            this.btnAbrirOS.Margin = new System.Windows.Forms.Padding(4);
            this.btnAbrirOS.Name = "btnAbrirOS";
            this.btnAbrirOS.Size = new System.Drawing.Size(133, 32);
            this.btnAbrirOS.TabIndex = 1;
            this.btnAbrirOS.Text = "Abrir OS";
            this.btnAbrirOS.UseVisualStyleBackColor = true;
            this.btnAbrirOS.Click += new System.EventHandler(this.BtnAbrirOS_Click);
            // 
            // btnNovaOS
            // 
            this.btnNovaOS.Location = new System.Drawing.Point(11, 10);
            this.btnNovaOS.Margin = new System.Windows.Forms.Padding(4);
            this.btnNovaOS.Name = "btnNovaOS";
            this.btnNovaOS.Size = new System.Drawing.Size(133, 32);
            this.btnNovaOS.TabIndex = 0;
            this.btnNovaOS.Text = "Nova OS";
            this.btnNovaOS.UseVisualStyleBackColor = true;
            this.btnNovaOS.Click += new System.EventHandler(this.BtnNovaOS_Click);
            // 
            // grpFiltros
            // 
            this.grpFiltros.Controls.Add(this.btnLimpar);
            this.grpFiltros.Controls.Add(this.btnPesquisar);
            this.grpFiltros.Controls.Add(this.cmbStatus);
            this.grpFiltros.Controls.Add(this.lblStatus);
            this.grpFiltros.Controls.Add(this.cmbCliente);
            this.grpFiltros.Controls.Add(this.lblCliente);
            this.grpFiltros.Controls.Add(this.dtpDataAte);
            this.grpFiltros.Controls.Add(this.chkUsarDataAte);
            this.grpFiltros.Controls.Add(this.dtpDataDe);
            this.grpFiltros.Controls.Add(this.chkUsarDataDe);
            this.grpFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpFiltros.Location = new System.Drawing.Point(0, 49);
            this.grpFiltros.Margin = new System.Windows.Forms.Padding(4);
            this.grpFiltros.Name = "grpFiltros";
            this.grpFiltros.Padding = new System.Windows.Forms.Padding(4);
            this.grpFiltros.Size = new System.Drawing.Size(1307, 76);
            this.grpFiltros.TabIndex = 1;
            this.grpFiltros.TabStop = false;
            this.grpFiltros.Text = "Filtros";
            // 
            // btnLimpar
            // 
            this.btnLimpar.Location = new System.Drawing.Point(1117, 23);
            this.btnLimpar.Margin = new System.Windows.Forms.Padding(4);
            this.btnLimpar.Name = "btnLimpar";
            this.btnLimpar.Size = new System.Drawing.Size(93, 32);
            this.btnLimpar.TabIndex = 9;
            this.btnLimpar.Text = "Limpar";
            this.btnLimpar.UseVisualStyleBackColor = true;
            this.btnLimpar.Click += new System.EventHandler(this.BtnLimpar_Click);
            // 
            // btnPesquisar
            // 
            this.btnPesquisar.Location = new System.Drawing.Point(987, 23);
            this.btnPesquisar.Margin = new System.Windows.Forms.Padding(4);
            this.btnPesquisar.Name = "btnPesquisar";
            this.btnPesquisar.Size = new System.Drawing.Size(120, 32);
            this.btnPesquisar.TabIndex = 8;
            this.btnPesquisar.Text = "Pesquisar";
            this.btnPesquisar.UseVisualStyleBackColor = true;
            this.btnPesquisar.Click += new System.EventHandler(this.BtnPesquisar_Click);
            // 
            // cmbStatus
            // 
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Items.AddRange(new object[] {
            "Todos",
            "Aberta",
            "EmAndamento",
            "Concluida",
            "Cancelada"});
            this.cmbStatus.Location = new System.Drawing.Point(808, 25);
            this.cmbStatus.Margin = new System.Windows.Forms.Padding(4);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(159, 24);
            this.cmbStatus.TabIndex = 7;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(749, 28);
            this.lblStatus.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(47, 16);
            this.lblStatus.TabIndex = 6;
            this.lblStatus.Text = "Status:";
            // 
            // cmbCliente
            // 
            this.cmbCliente.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbCliente.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbCliente.FormattingEnabled = true;
            this.cmbCliente.Location = new System.Drawing.Point(491, 25);
            this.cmbCliente.Margin = new System.Windows.Forms.Padding(4);
            this.cmbCliente.Name = "cmbCliente";
            this.cmbCliente.Size = new System.Drawing.Size(239, 24);
            this.cmbCliente.TabIndex = 5;
            // 
            // lblCliente
            // 
            this.lblCliente.AutoSize = true;
            this.lblCliente.Location = new System.Drawing.Point(431, 28);
            this.lblCliente.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCliente.Name = "lblCliente";
            this.lblCliente.Size = new System.Drawing.Size(51, 16);
            this.lblCliente.TabIndex = 4;
            this.lblCliente.Text = "Cliente:";
            // 
            // dtpDataAte
            // 
            this.dtpDataAte.Enabled = false;
            this.dtpDataAte.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDataAte.Location = new System.Drawing.Point(277, 25);
            this.dtpDataAte.Margin = new System.Windows.Forms.Padding(4);
            this.dtpDataAte.Name = "dtpDataAte";
            this.dtpDataAte.Size = new System.Drawing.Size(132, 22);
            this.dtpDataAte.TabIndex = 3;
            // 
            // chkUsarDataAte
            // 
            this.chkUsarDataAte.AutoSize = true;
            this.chkUsarDataAte.Location = new System.Drawing.Point(220, 27);
            this.chkUsarDataAte.Margin = new System.Windows.Forms.Padding(4);
            this.chkUsarDataAte.Name = "chkUsarDataAte";
            this.chkUsarDataAte.Size = new System.Drawing.Size(52, 20);
            this.chkUsarDataAte.TabIndex = 2;
            this.chkUsarDataAte.Text = "Até:";
            this.chkUsarDataAte.UseVisualStyleBackColor = true;
            this.chkUsarDataAte.CheckedChanged += new System.EventHandler(this.ChkUsarDataAte_CheckedChanged);
            // 
            // dtpDataDe
            // 
            this.dtpDataDe.Enabled = false;
            this.dtpDataDe.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDataDe.Location = new System.Drawing.Point(67, 25);
            this.dtpDataDe.Margin = new System.Windows.Forms.Padding(4);
            this.dtpDataDe.Name = "dtpDataDe";
            this.dtpDataDe.Size = new System.Drawing.Size(132, 22);
            this.dtpDataDe.TabIndex = 1;
            // 
            // chkUsarDataDe
            // 
            this.chkUsarDataDe.AutoSize = true;
            this.chkUsarDataDe.Location = new System.Drawing.Point(11, 27);
            this.chkUsarDataDe.Margin = new System.Windows.Forms.Padding(4);
            this.chkUsarDataDe.Name = "chkUsarDataDe";
            this.chkUsarDataDe.Size = new System.Drawing.Size(50, 20);
            this.chkUsarDataDe.TabIndex = 0;
            this.chkUsarDataDe.Text = "De:";
            this.chkUsarDataDe.UseVisualStyleBackColor = true;
            this.chkUsarDataDe.CheckedChanged += new System.EventHandler(this.ChkUsarDataDe_CheckedChanged);
            // 
            // dgvOS
            // 
            this.dgvOS.AllowUserToAddRows = false;
            this.dgvOS.AllowUserToDeleteRows = false;
            this.dgvOS.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOS.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colId,
            this.colCliente,
            this.colDataAbertura,
            this.colStatus,
            this.colValorTotal,
            this.colDataConclusao});
            this.dgvOS.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOS.Location = new System.Drawing.Point(0, 125);
            this.dgvOS.Margin = new System.Windows.Forms.Padding(4);
            this.dgvOS.MultiSelect = false;
            this.dgvOS.Name = "dgvOS";
            this.dgvOS.ReadOnly = true;
            this.dgvOS.RowHeadersWidth = 51;
            this.dgvOS.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOS.Size = new System.Drawing.Size(1307, 545);
            this.dgvOS.TabIndex = 2;
            this.dgvOS.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvOS_CellDoubleClick);
            // 
            // colId
            // 
            this.colId.DataPropertyName = "Id";
            this.colId.HeaderText = "Id";
            this.colId.MinimumWidth = 6;
            this.colId.Name = "colId";
            this.colId.ReadOnly = true;
            this.colId.Visible = false;
            this.colId.Width = 60;
            // 
            // colCliente
            // 
            this.colCliente.DataPropertyName = "ClienteNome";
            this.colCliente.HeaderText = "Cliente";
            this.colCliente.MinimumWidth = 6;
            this.colCliente.Name = "colCliente";
            this.colCliente.ReadOnly = true;
            this.colCliente.Width = 220;
            // 
            // colDataAbertura
            // 
            this.colDataAbertura.DataPropertyName = "DataAberturaDisplay";
            this.colDataAbertura.HeaderText = "Data Abertura";
            this.colDataAbertura.MinimumWidth = 6;
            this.colDataAbertura.Name = "colDataAbertura";
            this.colDataAbertura.ReadOnly = true;
            this.colDataAbertura.Width = 130;
            // 
            // colStatus
            // 
            this.colStatus.DataPropertyName = "StatusDisplay";
            this.colStatus.HeaderText = "Status";
            this.colStatus.MinimumWidth = 6;
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            this.colStatus.Width = 110;
            // 
            // colValorTotal
            // 
            this.colValorTotal.DataPropertyName = "ValorTotalDisplay";
            this.colValorTotal.HeaderText = "Valor Total";
            this.colValorTotal.MinimumWidth = 6;
            this.colValorTotal.Name = "colValorTotal";
            this.colValorTotal.ReadOnly = true;
            this.colValorTotal.Width = 110;
            // 
            // colDataConclusao
            // 
            this.colDataConclusao.DataPropertyName = "DataConclusaoDisplay";
            this.colDataConclusao.HeaderText = "Data Conclusão";
            this.colDataConclusao.MinimumWidth = 6;
            this.colDataConclusao.Name = "colDataConclusao";
            this.colDataConclusao.ReadOnly = true;
            this.colDataConclusao.Width = 130;
            // 
            // pnlPaginacao
            // 
            this.pnlPaginacao.Controls.Add(this.btnProxima);
            this.pnlPaginacao.Controls.Add(this.lblPagina);
            this.pnlPaginacao.Controls.Add(this.btnAnterior);
            this.pnlPaginacao.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlPaginacao.Location = new System.Drawing.Point(0, 670);
            this.pnlPaginacao.Margin = new System.Windows.Forms.Padding(4);
            this.pnlPaginacao.Name = "pnlPaginacao";
            this.pnlPaginacao.Size = new System.Drawing.Size(1307, 44);
            this.pnlPaginacao.TabIndex = 3;
            // 
            // btnProxima
            // 
            this.btnProxima.Location = new System.Drawing.Point(307, 6);
            this.btnProxima.Margin = new System.Windows.Forms.Padding(4);
            this.btnProxima.Name = "btnProxima";
            this.btnProxima.Size = new System.Drawing.Size(120, 32);
            this.btnProxima.TabIndex = 2;
            this.btnProxima.Text = "Próxima >";
            this.btnProxima.UseVisualStyleBackColor = true;
            this.btnProxima.Click += new System.EventHandler(this.BtnProxima_Click);
            // 
            // lblPagina
            // 
            this.lblPagina.AutoSize = true;
            this.lblPagina.Location = new System.Drawing.Point(147, 12);
            this.lblPagina.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPagina.Name = "lblPagina";
            this.lblPagina.Size = new System.Drawing.Size(89, 16);
            this.lblPagina.TabIndex = 1;
            this.lblPagina.Text = "Página 1 de 1";
            // 
            // btnAnterior
            // 
            this.btnAnterior.Location = new System.Drawing.Point(7, 6);
            this.btnAnterior.Margin = new System.Windows.Forms.Padding(4);
            this.btnAnterior.Name = "btnAnterior";
            this.btnAnterior.Size = new System.Drawing.Size(120, 32);
            this.btnAnterior.TabIndex = 0;
            this.btnAnterior.Text = "< Anterior";
            this.btnAnterior.UseVisualStyleBackColor = true;
            this.btnAnterior.Click += new System.EventHandler(this.BtnAnterior_Click);
            // 
            // FrmPesquisaOS
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1307, 714);
            this.Controls.Add(this.dgvOS);
            this.Controls.Add(this.pnlPaginacao);
            this.Controls.Add(this.grpFiltros);
            this.Controls.Add(this.pnlAcoes);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FrmPesquisaOS";
            this.Text = "Ordens de Serviço";
            this.Load += new System.EventHandler(this.FrmPesquisaOS_Load);
            this.pnlAcoes.ResumeLayout(false);
            this.grpFiltros.ResumeLayout(false);
            this.grpFiltros.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOS)).EndInit();
            this.pnlPaginacao.ResumeLayout(false);
            this.pnlPaginacao.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlAcoes;
        private System.Windows.Forms.Button btnNovaOS;
        private System.Windows.Forms.Button btnAbrirOS;
        private System.Windows.Forms.GroupBox grpFiltros;
        private System.Windows.Forms.CheckBox chkUsarDataDe;
        private System.Windows.Forms.DateTimePicker dtpDataDe;
        private System.Windows.Forms.CheckBox chkUsarDataAte;
        private System.Windows.Forms.DateTimePicker dtpDataAte;
        private System.Windows.Forms.Label lblCliente;
        private System.Windows.Forms.ComboBox cmbCliente;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Button btnPesquisar;
        private System.Windows.Forms.Button btnLimpar;
        private System.Windows.Forms.DataGridView dgvOS;
        private System.Windows.Forms.Panel pnlPaginacao;
        private System.Windows.Forms.Button btnAnterior;
        private System.Windows.Forms.Label lblPagina;
        private System.Windows.Forms.Button btnProxima;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCliente;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDataAbertura;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colValorTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDataConclusao;
    }
}

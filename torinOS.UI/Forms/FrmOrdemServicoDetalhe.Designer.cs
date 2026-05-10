namespace torinOS.Forms
{
    partial class FrmOrdemServicoDetalhe
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmOrdemServicoDetalhe));
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.txtObservacao = new System.Windows.Forms.TextBox();
            this.lblObservacao = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.lblStatusLbl = new System.Windows.Forms.Label();
            this.dtpDataAbertura = new System.Windows.Forms.DateTimePicker();
            this.lblDataAbertura = new System.Windows.Forms.Label();
            this.cmbCliente = new System.Windows.Forms.ComboBox();
            this.lblClienteLbl = new System.Windows.Forms.Label();
            this.lblIdOs = new System.Windows.Forms.Label();
            this.pnlItensContainer = new System.Windows.Forms.Panel();
            this.dgvItens = new System.Windows.Forms.DataGridView();
            this.colItemServico = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colItemQtd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colItemValorUnit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colItemPercImposto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colItemTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlItensToolbar = new System.Windows.Forms.Panel();
            this.btnRemoverItem = new System.Windows.Forms.Button();
            this.btnAdicionarItem = new System.Windows.Forms.Button();
            this.lblItens = new System.Windows.Forms.Label();
            this.pnlNovoItem = new System.Windows.Forms.Panel();
            this.grpNovoItem = new System.Windows.Forms.GroupBox();
            this.btnCancelarItem = new System.Windows.Forms.Button();
            this.btnConfirmarItem = new System.Windows.Forms.Button();
            this.lblTotalItem = new System.Windows.Forms.Label();
            this.lblTotalItemLabel = new System.Windows.Forms.Label();
            this.lblPercentualItem = new System.Windows.Forms.Label();
            this.lblPercLabel = new System.Windows.Forms.Label();
            this.lblValorUnitarioItem = new System.Windows.Forms.Label();
            this.lblVuLabel = new System.Windows.Forms.Label();
            this.nudQuantidade = new System.Windows.Forms.NumericUpDown();
            this.lblQtdItem = new System.Windows.Forms.Label();
            this.cmbServico = new System.Windows.Forms.ComboBox();
            this.lblServicoItem = new System.Windows.Forms.Label();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnSalvar = new System.Windows.Forms.Button();
            this.lblValorTotal = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlItensContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItens)).BeginInit();
            this.pnlItensToolbar.SuspendLayout();
            this.pnlNovoItem.SuspendLayout();
            this.grpNovoItem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantidade)).BeginInit();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.txtObservacao);
            this.pnlHeader.Controls.Add(this.lblObservacao);
            this.pnlHeader.Controls.Add(this.cmbStatus);
            this.pnlHeader.Controls.Add(this.lblStatusLbl);
            this.pnlHeader.Controls.Add(this.dtpDataAbertura);
            this.pnlHeader.Controls.Add(this.lblDataAbertura);
            this.pnlHeader.Controls.Add(this.cmbCliente);
            this.pnlHeader.Controls.Add(this.lblClienteLbl);
            this.pnlHeader.Controls.Add(this.lblIdOs);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(4);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Padding = new System.Windows.Forms.Padding(11, 10, 11, 10);
            this.pnlHeader.Size = new System.Drawing.Size(1280, 135);
            this.pnlHeader.TabIndex = 0;
            // 
            // txtObservacao
            // 
            this.txtObservacao.Location = new System.Drawing.Point(113, 85);
            this.txtObservacao.Margin = new System.Windows.Forms.Padding(4);
            this.txtObservacao.Name = "txtObservacao";
            this.txtObservacao.Size = new System.Drawing.Size(905, 22);
            this.txtObservacao.TabIndex = 8;
            // 
            // lblObservacao
            // 
            this.lblObservacao.AutoSize = true;
            this.lblObservacao.Location = new System.Drawing.Point(11, 89);
            this.lblObservacao.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblObservacao.Name = "lblObservacao";
            this.lblObservacao.Size = new System.Drawing.Size(85, 16);
            this.lblObservacao.TabIndex = 7;
            this.lblObservacao.Text = "Observação:";
            // 
            // cmbStatus
            // 
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Location = new System.Drawing.Point(833, 43);
            this.cmbStatus.Margin = new System.Windows.Forms.Padding(4);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(185, 24);
            this.cmbStatus.TabIndex = 6;
            // 
            // lblStatusLbl
            // 
            this.lblStatusLbl.AutoSize = true;
            this.lblStatusLbl.Location = new System.Drawing.Point(773, 47);
            this.lblStatusLbl.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblStatusLbl.Name = "lblStatusLbl";
            this.lblStatusLbl.Size = new System.Drawing.Size(47, 16);
            this.lblStatusLbl.TabIndex = 5;
            this.lblStatusLbl.Text = "Status:";
            // 
            // dtpDataAbertura
            // 
            this.dtpDataAbertura.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDataAbertura.Location = new System.Drawing.Point(607, 43);
            this.dtpDataAbertura.Margin = new System.Windows.Forms.Padding(4);
            this.dtpDataAbertura.Name = "dtpDataAbertura";
            this.dtpDataAbertura.Size = new System.Drawing.Size(145, 22);
            this.dtpDataAbertura.TabIndex = 4;
            // 
            // lblDataAbertura
            // 
            this.lblDataAbertura.AutoSize = true;
            this.lblDataAbertura.Location = new System.Drawing.Point(487, 47);
            this.lblDataAbertura.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDataAbertura.Name = "lblDataAbertura";
            this.lblDataAbertura.Size = new System.Drawing.Size(93, 16);
            this.lblDataAbertura.TabIndex = 3;
            this.lblDataAbertura.Text = "Data Abertura:";
            // 
            // cmbCliente
            // 
            this.cmbCliente.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbCliente.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbCliente.FormattingEnabled = true;
            this.cmbCliente.Location = new System.Drawing.Point(93, 43);
            this.cmbCliente.Margin = new System.Windows.Forms.Padding(4);
            this.cmbCliente.Name = "cmbCliente";
            this.cmbCliente.Size = new System.Drawing.Size(372, 24);
            this.cmbCliente.TabIndex = 2;
            // 
            // lblClienteLbl
            // 
            this.lblClienteLbl.AutoSize = true;
            this.lblClienteLbl.Location = new System.Drawing.Point(11, 47);
            this.lblClienteLbl.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblClienteLbl.Name = "lblClienteLbl";
            this.lblClienteLbl.Size = new System.Drawing.Size(59, 16);
            this.lblClienteLbl.TabIndex = 1;
            this.lblClienteLbl.Text = "Cliente *:";
            // 
            // lblIdOs
            // 
            this.lblIdOs.AutoSize = true;
            this.lblIdOs.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblIdOs.Location = new System.Drawing.Point(11, 10);
            this.lblIdOs.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblIdOs.Name = "lblIdOs";
            this.lblIdOs.Size = new System.Drawing.Size(0, 20);
            this.lblIdOs.TabIndex = 0;
            // 
            // pnlItensContainer
            // 
            this.pnlItensContainer.Controls.Add(this.dgvItens);
            this.pnlItensContainer.Controls.Add(this.pnlItensToolbar);
            this.pnlItensContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlItensContainer.Location = new System.Drawing.Point(0, 135);
            this.pnlItensContainer.Margin = new System.Windows.Forms.Padding(4);
            this.pnlItensContainer.Name = "pnlItensContainer";
            this.pnlItensContainer.Size = new System.Drawing.Size(1280, 502);
            this.pnlItensContainer.TabIndex = 1;
            // 
            // dgvItens
            // 
            this.dgvItens.AllowUserToAddRows = false;
            this.dgvItens.AllowUserToDeleteRows = false;
            this.dgvItens.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvItens.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colItemServico,
            this.colItemQtd,
            this.colItemValorUnit,
            this.colItemPercImposto,
            this.colItemTotal});
            this.dgvItens.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvItens.Location = new System.Drawing.Point(0, 44);
            this.dgvItens.Margin = new System.Windows.Forms.Padding(4);
            this.dgvItens.MultiSelect = false;
            this.dgvItens.Name = "dgvItens";
            this.dgvItens.ReadOnly = true;
            this.dgvItens.RowHeadersWidth = 51;
            this.dgvItens.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvItens.Size = new System.Drawing.Size(1280, 458);
            this.dgvItens.TabIndex = 1;
            // 
            // colItemServico
            // 
            this.colItemServico.DataPropertyName = "ItemNome";
            this.colItemServico.HeaderText = "Item";
            this.colItemServico.MinimumWidth = 6;
            this.colItemServico.Name = "colItemServico";
            this.colItemServico.ReadOnly = true;
            this.colItemServico.Width = 250;
            // 
            // colItemQtd
            // 
            this.colItemQtd.DataPropertyName = "Quantidade";
            this.colItemQtd.HeaderText = "Qtd";
            this.colItemQtd.MinimumWidth = 6;
            this.colItemQtd.Name = "colItemQtd";
            this.colItemQtd.ReadOnly = true;
            this.colItemQtd.Width = 60;
            // 
            // colItemValorUnit
            // 
            this.colItemValorUnit.DataPropertyName = "ValorUnitarioDisplay";
            this.colItemValorUnit.HeaderText = "Valor Unit.";
            this.colItemValorUnit.MinimumWidth = 6;
            this.colItemValorUnit.Name = "colItemValorUnit";
            this.colItemValorUnit.ReadOnly = true;
            this.colItemValorUnit.Width = 110;
            // 
            // colItemPercImposto
            // 
            this.colItemPercImposto.DataPropertyName = "PercentualDisplay";
            this.colItemPercImposto.HeaderText = "% Imposto";
            this.colItemPercImposto.MinimumWidth = 6;
            this.colItemPercImposto.Name = "colItemPercImposto";
            this.colItemPercImposto.ReadOnly = true;
            this.colItemPercImposto.Width = 110;
            // 
            // colItemTotal
            // 
            this.colItemTotal.DataPropertyName = "ValorTotalItemDisplay";
            this.colItemTotal.HeaderText = "Total Item";
            this.colItemTotal.MinimumWidth = 6;
            this.colItemTotal.Name = "colItemTotal";
            this.colItemTotal.ReadOnly = true;
            this.colItemTotal.Width = 110;
            // 
            // pnlItensToolbar
            // 
            this.pnlItensToolbar.Controls.Add(this.btnRemoverItem);
            this.pnlItensToolbar.Controls.Add(this.btnAdicionarItem);
            this.pnlItensToolbar.Controls.Add(this.lblItens);
            this.pnlItensToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlItensToolbar.Location = new System.Drawing.Point(0, 0);
            this.pnlItensToolbar.Margin = new System.Windows.Forms.Padding(4);
            this.pnlItensToolbar.Name = "pnlItensToolbar";
            this.pnlItensToolbar.Size = new System.Drawing.Size(1280, 44);
            this.pnlItensToolbar.TabIndex = 0;
            // 
            // btnRemoverItem
            // 
            this.btnRemoverItem.Location = new System.Drawing.Point(237, 6);
            this.btnRemoverItem.Margin = new System.Windows.Forms.Padding(4);
            this.btnRemoverItem.Name = "btnRemoverItem";
            this.btnRemoverItem.Size = new System.Drawing.Size(133, 32);
            this.btnRemoverItem.TabIndex = 2;
            this.btnRemoverItem.Text = "− Remover Item";
            this.btnRemoverItem.UseVisualStyleBackColor = true;
            this.btnRemoverItem.Click += new System.EventHandler(this.BtnRemoverItem_Click);
            // 
            // btnAdicionarItem
            // 
            this.btnAdicionarItem.Location = new System.Drawing.Point(80, 6);
            this.btnAdicionarItem.Margin = new System.Windows.Forms.Padding(4);
            this.btnAdicionarItem.Name = "btnAdicionarItem";
            this.btnAdicionarItem.Size = new System.Drawing.Size(147, 32);
            this.btnAdicionarItem.TabIndex = 1;
            this.btnAdicionarItem.Text = "+ Adicionar Item";
            this.btnAdicionarItem.UseVisualStyleBackColor = true;
            this.btnAdicionarItem.Click += new System.EventHandler(this.BtnAdicionarItem_Click);
            // 
            // lblItens
            // 
            this.lblItens.AutoSize = true;
            this.lblItens.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblItens.Location = new System.Drawing.Point(7, 12);
            this.lblItens.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblItens.Name = "lblItens";
            this.lblItens.Size = new System.Drawing.Size(48, 20);
            this.lblItens.TabIndex = 0;
            this.lblItens.Text = "Itens:";
            // 
            // pnlNovoItem
            // 
            this.pnlNovoItem.Controls.Add(this.grpNovoItem);
            this.pnlNovoItem.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlNovoItem.Location = new System.Drawing.Point(0, 637);
            this.pnlNovoItem.Margin = new System.Windows.Forms.Padding(4);
            this.pnlNovoItem.Name = "pnlNovoItem";
            this.pnlNovoItem.Size = new System.Drawing.Size(1280, 111);
            this.pnlNovoItem.TabIndex = 2;
            this.pnlNovoItem.Visible = false;
            // 
            // grpNovoItem
            // 
            this.grpNovoItem.Controls.Add(this.btnCancelarItem);
            this.grpNovoItem.Controls.Add(this.btnConfirmarItem);
            this.grpNovoItem.Controls.Add(this.lblTotalItem);
            this.grpNovoItem.Controls.Add(this.lblTotalItemLabel);
            this.grpNovoItem.Controls.Add(this.lblPercentualItem);
            this.grpNovoItem.Controls.Add(this.lblPercLabel);
            this.grpNovoItem.Controls.Add(this.lblValorUnitarioItem);
            this.grpNovoItem.Controls.Add(this.lblVuLabel);
            this.grpNovoItem.Controls.Add(this.nudQuantidade);
            this.grpNovoItem.Controls.Add(this.lblQtdItem);
            this.grpNovoItem.Controls.Add(this.cmbServico);
            this.grpNovoItem.Controls.Add(this.lblServicoItem);
            this.grpNovoItem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpNovoItem.Location = new System.Drawing.Point(0, 0);
            this.grpNovoItem.Margin = new System.Windows.Forms.Padding(4);
            this.grpNovoItem.Name = "grpNovoItem";
            this.grpNovoItem.Padding = new System.Windows.Forms.Padding(4);
            this.grpNovoItem.Size = new System.Drawing.Size(1280, 111);
            this.grpNovoItem.TabIndex = 0;
            this.grpNovoItem.TabStop = false;
            this.grpNovoItem.Text = "Novo Item";
            // 
            // btnCancelarItem
            // 
            this.btnCancelarItem.Location = new System.Drawing.Point(168, 68);
            this.btnCancelarItem.Margin = new System.Windows.Forms.Padding(4);
            this.btnCancelarItem.Name = "btnCancelarItem";
            this.btnCancelarItem.Size = new System.Drawing.Size(120, 32);
            this.btnCancelarItem.TabIndex = 11;
            this.btnCancelarItem.Text = "Cancelar";
            this.btnCancelarItem.UseVisualStyleBackColor = true;
            this.btnCancelarItem.Click += new System.EventHandler(this.BtnCancelarItem_Click);
            // 
            // btnConfirmarItem
            // 
            this.btnConfirmarItem.Location = new System.Drawing.Point(11, 68);
            this.btnConfirmarItem.Margin = new System.Windows.Forms.Padding(4);
            this.btnConfirmarItem.Name = "btnConfirmarItem";
            this.btnConfirmarItem.Size = new System.Drawing.Size(147, 32);
            this.btnConfirmarItem.TabIndex = 10;
            this.btnConfirmarItem.Text = "✔ Confirmar Item";
            this.btnConfirmarItem.UseVisualStyleBackColor = true;
            this.btnConfirmarItem.Click += new System.EventHandler(this.BtnConfirmarItem_Click);
            // 
            // lblTotalItem
            // 
            this.lblTotalItem.AutoSize = true;
            this.lblTotalItem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTotalItem.Location = new System.Drawing.Point(968, 27);
            this.lblTotalItem.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalItem.Name = "lblTotalItem";
            this.lblTotalItem.Size = new System.Drawing.Size(63, 20);
            this.lblTotalItem.TabIndex = 9;
            this.lblTotalItem.Text = "R$ 0,00";
            // 
            // lblTotalItemLabel
            // 
            this.lblTotalItemLabel.AutoSize = true;
            this.lblTotalItemLabel.Location = new System.Drawing.Point(920, 27);
            this.lblTotalItemLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalItemLabel.Name = "lblTotalItemLabel";
            this.lblTotalItemLabel.Size = new System.Drawing.Size(41, 16);
            this.lblTotalItemLabel.TabIndex = 8;
            this.lblTotalItemLabel.Text = "Total:";
            // 
            // lblPercentualItem
            // 
            this.lblPercentualItem.AutoSize = true;
            this.lblPercentualItem.Location = new System.Drawing.Point(851, 27);
            this.lblPercentualItem.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPercentualItem.Name = "lblPercentualItem";
            this.lblPercentualItem.Size = new System.Drawing.Size(26, 16);
            this.lblPercentualItem.TabIndex = 7;
            this.lblPercentualItem.Text = "0%";
            // 
            // lblPercLabel
            // 
            this.lblPercLabel.AutoSize = true;
            this.lblPercLabel.Location = new System.Drawing.Point(787, 27);
            this.lblPercLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPercLabel.Name = "lblPercLabel";
            this.lblPercLabel.Size = new System.Drawing.Size(50, 16);
            this.lblPercLabel.TabIndex = 6;
            this.lblPercLabel.Text = "% Imp.:";
            // 
            // lblValorUnitarioItem
            // 
            this.lblValorUnitarioItem.AutoSize = true;
            this.lblValorUnitarioItem.Location = new System.Drawing.Point(680, 27);
            this.lblValorUnitarioItem.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblValorUnitarioItem.Name = "lblValorUnitarioItem";
            this.lblValorUnitarioItem.Size = new System.Drawing.Size(51, 16);
            this.lblValorUnitarioItem.TabIndex = 5;
            this.lblValorUnitarioItem.Text = "R$ 0,00";
            // 
            // lblVuLabel
            // 
            this.lblVuLabel.AutoSize = true;
            this.lblVuLabel.Location = new System.Drawing.Point(587, 27);
            this.lblVuLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblVuLabel.Name = "lblVuLabel";
            this.lblVuLabel.Size = new System.Drawing.Size(71, 16);
            this.lblVuLabel.TabIndex = 4;
            this.lblVuLabel.Text = "Valor Unit.:";
            // 
            // nudQuantidade
            // 
            this.nudQuantidade.Location = new System.Drawing.Point(473, 23);
            this.nudQuantidade.Margin = new System.Windows.Forms.Padding(4);
            this.nudQuantidade.Maximum = new decimal(new int[] {
            99999,
            0,
            0,
            0});
            this.nudQuantidade.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudQuantidade.Name = "nudQuantidade";
            this.nudQuantidade.Size = new System.Drawing.Size(93, 22);
            this.nudQuantidade.TabIndex = 3;
            this.nudQuantidade.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudQuantidade.ValueChanged += new System.EventHandler(this.NudQuantidade_ValueChanged);
            // 
            // lblQtdItem
            // 
            this.lblQtdItem.AutoSize = true;
            this.lblQtdItem.Location = new System.Drawing.Point(433, 27);
            this.lblQtdItem.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblQtdItem.Name = "lblQtdItem";
            this.lblQtdItem.Size = new System.Drawing.Size(31, 16);
            this.lblQtdItem.TabIndex = 2;
            this.lblQtdItem.Text = "Qtd:";
            // 
            // cmbServico
            // 
            this.cmbServico.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbServico.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbServico.FormattingEnabled = true;
            this.cmbServico.Location = new System.Drawing.Point(80, 23);
            this.cmbServico.Margin = new System.Windows.Forms.Padding(4);
            this.cmbServico.Name = "cmbServico";
            this.cmbServico.Size = new System.Drawing.Size(332, 24);
            this.cmbServico.TabIndex = 1;
            this.cmbServico.SelectedIndexChanged += new System.EventHandler(this.CmbServico_SelectedIndexChanged);
            // 
            // lblServicoItem
            // 
            this.lblServicoItem.AutoSize = true;
            this.lblServicoItem.Location = new System.Drawing.Point(11, 27);
            this.lblServicoItem.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblServicoItem.Name = "lblServicoItem";
            this.lblServicoItem.Size = new System.Drawing.Size(56, 16);
            this.lblServicoItem.TabIndex = 0;
            this.lblServicoItem.Text = "Serviço:";
            // 
            // pnlFooter
            // 
            this.pnlFooter.Controls.Add(this.btnCancelar);
            this.pnlFooter.Controls.Add(this.btnSalvar);
            this.pnlFooter.Controls.Add(this.lblValorTotal);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 748);
            this.pnlFooter.Margin = new System.Windows.Forms.Padding(4);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(1280, 52);
            this.pnlFooter.TabIndex = 3;
            // 
            // btnCancelar
            // 
            this.btnCancelar.Location = new System.Drawing.Point(1131, 10);
            this.btnCancelar.Margin = new System.Windows.Forms.Padding(4);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(120, 34);
            this.btnCancelar.TabIndex = 2;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.BtnCancelar_Click);
            // 
            // btnSalvar
            // 
            this.btnSalvar.Location = new System.Drawing.Point(1000, 10);
            this.btnSalvar.Margin = new System.Windows.Forms.Padding(4);
            this.btnSalvar.Name = "btnSalvar";
            this.btnSalvar.Size = new System.Drawing.Size(120, 34);
            this.btnSalvar.TabIndex = 1;
            this.btnSalvar.Text = "Salvar";
            this.btnSalvar.UseVisualStyleBackColor = true;
            this.btnSalvar.Click += new System.EventHandler(this.BtnSalvar_Click);
            // 
            // lblValorTotal
            // 
            this.lblValorTotal.AutoSize = true;
            this.lblValorTotal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblValorTotal.Location = new System.Drawing.Point(11, 12);
            this.lblValorTotal.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblValorTotal.Name = "lblValorTotal";
            this.lblValorTotal.Size = new System.Drawing.Size(196, 28);
            this.lblValorTotal.TabIndex = 0;
            this.lblValorTotal.Text = "Valor Total: R$ 0,00";
            // 
            // FrmOrdemServicoDetalhe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 800);
            this.Controls.Add(this.pnlItensContainer);
            this.Controls.Add(this.pnlNovoItem);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlHeader);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FrmOrdemServicoDetalhe";
            this.Text = "Ordem de Serviço";
            this.Load += new System.EventHandler(this.FrmOrdemServicoDetalhe_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlItensContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvItens)).EndInit();
            this.pnlItensToolbar.ResumeLayout(false);
            this.pnlItensToolbar.PerformLayout();
            this.pnlNovoItem.ResumeLayout(false);
            this.grpNovoItem.ResumeLayout(false);
            this.grpNovoItem.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantidade)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            this.pnlFooter.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblIdOs;
        private System.Windows.Forms.Label lblClienteLbl;
        private System.Windows.Forms.ComboBox cmbCliente;
        private System.Windows.Forms.Label lblDataAbertura;
        private System.Windows.Forms.DateTimePicker dtpDataAbertura;
        private System.Windows.Forms.Label lblStatusLbl;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Label lblObservacao;
        private System.Windows.Forms.TextBox txtObservacao;
        private System.Windows.Forms.Panel pnlItensContainer;
        private System.Windows.Forms.Panel pnlItensToolbar;
        private System.Windows.Forms.Label lblItens;
        private System.Windows.Forms.Button btnAdicionarItem;
        private System.Windows.Forms.Button btnRemoverItem;
        private System.Windows.Forms.DataGridView dgvItens;
        private System.Windows.Forms.Panel pnlNovoItem;
        private System.Windows.Forms.GroupBox grpNovoItem;
        private System.Windows.Forms.Label lblServicoItem;
        private System.Windows.Forms.ComboBox cmbServico;
        private System.Windows.Forms.Label lblQtdItem;
        private System.Windows.Forms.NumericUpDown nudQuantidade;
        private System.Windows.Forms.Label lblVuLabel;
        private System.Windows.Forms.Label lblValorUnitarioItem;
        private System.Windows.Forms.Label lblPercLabel;
        private System.Windows.Forms.Label lblPercentualItem;
        private System.Windows.Forms.Label lblTotalItemLabel;
        private System.Windows.Forms.Label lblTotalItem;
        private System.Windows.Forms.Button btnConfirmarItem;
        private System.Windows.Forms.Button btnCancelarItem;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Label lblValorTotal;
        private System.Windows.Forms.Button btnSalvar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemServico;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemQtd;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemValorUnit;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemPercImposto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemTotal;
    }
}

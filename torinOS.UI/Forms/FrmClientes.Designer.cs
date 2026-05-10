namespace torinOS.Forms
{
    partial class FrmClientes
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmClientes));
            this.pnlAcoes = new System.Windows.Forms.Panel();
            this.btnExcluir = new System.Windows.Forms.Button();
            this.btnEditar = new System.Windows.Forms.Button();
            this.btnNovo = new System.Windows.Forms.Button();
            this.grpFiltros = new System.Windows.Forms.GroupBox();
            this.btnLimpar = new System.Windows.Forms.Button();
            this.btnPesquisar = new System.Windows.Forms.Button();
            this.cmbAtivoFiltro = new System.Windows.Forms.ComboBox();
            this.lblAtivoFiltro = new System.Windows.Forms.Label();
            this.txtDocFiltro = new System.Windows.Forms.TextBox();
            this.lblDocFiltro = new System.Windows.Forms.Label();
            this.txtNomeFiltro = new System.Windows.Forms.TextBox();
            this.lblNomeFiltro = new System.Windows.Forms.Label();
            this.dgvClientes = new System.Windows.Forms.DataGridView();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNome = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDocumento = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTipo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTelefone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAtivo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlPaginacao = new System.Windows.Forms.Panel();
            this.btnProxima = new System.Windows.Forms.Button();
            this.lblPagina = new System.Windows.Forms.Label();
            this.btnAnterior = new System.Windows.Forms.Button();
            this.pnlDetalhe = new System.Windows.Forms.Panel();
            this.grpDetalhe = new System.Windows.Forms.GroupBox();
            this.btnCancelarDetalhe = new System.Windows.Forms.Button();
            this.btnSalvar = new System.Windows.Forms.Button();
            this.chkAtivo = new System.Windows.Forms.CheckBox();
            this.txtTelefone = new System.Windows.Forms.TextBox();
            this.lblTelefone = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.cmbTipo = new System.Windows.Forms.ComboBox();
            this.lblTipo = new System.Windows.Forms.Label();
            this.txtDocumento = new System.Windows.Forms.TextBox();
            this.lblDocumento = new System.Windows.Forms.Label();
            this.txtNome = new System.Windows.Forms.TextBox();
            this.lblNome = new System.Windows.Forms.Label();
            this.pnlAcoes.SuspendLayout();
            this.grpFiltros.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClientes)).BeginInit();
            this.pnlPaginacao.SuspendLayout();
            this.pnlDetalhe.SuspendLayout();
            this.grpDetalhe.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlAcoes
            // 
            this.pnlAcoes.Controls.Add(this.btnExcluir);
            this.pnlAcoes.Controls.Add(this.btnEditar);
            this.pnlAcoes.Controls.Add(this.btnNovo);
            this.pnlAcoes.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAcoes.Location = new System.Drawing.Point(0, 0);
            this.pnlAcoes.Margin = new System.Windows.Forms.Padding(4);
            this.pnlAcoes.Name = "pnlAcoes";
            this.pnlAcoes.Size = new System.Drawing.Size(1200, 49);
            this.pnlAcoes.TabIndex = 0;
            // 
            // btnExcluir
            // 
            this.btnExcluir.Location = new System.Drawing.Point(245, 10);
            this.btnExcluir.Margin = new System.Windows.Forms.Padding(4);
            this.btnExcluir.Name = "btnExcluir";
            this.btnExcluir.Size = new System.Drawing.Size(107, 32);
            this.btnExcluir.TabIndex = 2;
            this.btnExcluir.Text = "Desativar";
            this.btnExcluir.UseVisualStyleBackColor = true;
            this.btnExcluir.Click += new System.EventHandler(this.BtnExcluir_Click);
            // 
            // btnEditar
            // 
            this.btnEditar.Location = new System.Drawing.Point(128, 10);
            this.btnEditar.Margin = new System.Windows.Forms.Padding(4);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Size = new System.Drawing.Size(107, 32);
            this.btnEditar.TabIndex = 1;
            this.btnEditar.Text = "Editar";
            this.btnEditar.UseVisualStyleBackColor = true;
            this.btnEditar.Click += new System.EventHandler(this.BtnEditar_Click);
            // 
            // btnNovo
            // 
            this.btnNovo.Location = new System.Drawing.Point(11, 10);
            this.btnNovo.Margin = new System.Windows.Forms.Padding(4);
            this.btnNovo.Name = "btnNovo";
            this.btnNovo.Size = new System.Drawing.Size(107, 32);
            this.btnNovo.TabIndex = 0;
            this.btnNovo.Text = "Novo";
            this.btnNovo.UseVisualStyleBackColor = true;
            this.btnNovo.Click += new System.EventHandler(this.BtnNovo_Click);
            // 
            // grpFiltros
            // 
            this.grpFiltros.Controls.Add(this.btnLimpar);
            this.grpFiltros.Controls.Add(this.btnPesquisar);
            this.grpFiltros.Controls.Add(this.cmbAtivoFiltro);
            this.grpFiltros.Controls.Add(this.lblAtivoFiltro);
            this.grpFiltros.Controls.Add(this.txtDocFiltro);
            this.grpFiltros.Controls.Add(this.lblDocFiltro);
            this.grpFiltros.Controls.Add(this.txtNomeFiltro);
            this.grpFiltros.Controls.Add(this.lblNomeFiltro);
            this.grpFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpFiltros.Location = new System.Drawing.Point(0, 49);
            this.grpFiltros.Margin = new System.Windows.Forms.Padding(4);
            this.grpFiltros.Name = "grpFiltros";
            this.grpFiltros.Padding = new System.Windows.Forms.Padding(4);
            this.grpFiltros.Size = new System.Drawing.Size(1200, 74);
            this.grpFiltros.TabIndex = 1;
            this.grpFiltros.TabStop = false;
            this.grpFiltros.Text = "Filtros";
            // 
            // btnLimpar
            // 
            this.btnLimpar.Location = new System.Drawing.Point(951, 22);
            this.btnLimpar.Margin = new System.Windows.Forms.Padding(4);
            this.btnLimpar.Name = "btnLimpar";
            this.btnLimpar.Size = new System.Drawing.Size(93, 32);
            this.btnLimpar.TabIndex = 7;
            this.btnLimpar.Text = "Limpar";
            this.btnLimpar.UseVisualStyleBackColor = true;
            this.btnLimpar.Click += new System.EventHandler(this.BtnLimpar_Click);
            // 
            // btnPesquisar
            // 
            this.btnPesquisar.Location = new System.Drawing.Point(820, 22);
            this.btnPesquisar.Margin = new System.Windows.Forms.Padding(4);
            this.btnPesquisar.Name = "btnPesquisar";
            this.btnPesquisar.Size = new System.Drawing.Size(120, 32);
            this.btnPesquisar.TabIndex = 6;
            this.btnPesquisar.Text = "Pesquisar";
            this.btnPesquisar.UseVisualStyleBackColor = true;
            this.btnPesquisar.Click += new System.EventHandler(this.BtnPesquisar_Click);
            // 
            // cmbAtivoFiltro
            // 
            this.cmbAtivoFiltro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAtivoFiltro.FormattingEnabled = true;
            this.cmbAtivoFiltro.Items.AddRange(new object[] {
            "Todos",
            "Sim",
            "Não"});
            this.cmbAtivoFiltro.Location = new System.Drawing.Point(693, 23);
            this.cmbAtivoFiltro.Margin = new System.Windows.Forms.Padding(4);
            this.cmbAtivoFiltro.Name = "cmbAtivoFiltro";
            this.cmbAtivoFiltro.Size = new System.Drawing.Size(105, 24);
            this.cmbAtivoFiltro.TabIndex = 5;
            // 
            // lblAtivoFiltro
            // 
            this.lblAtivoFiltro.AutoSize = true;
            this.lblAtivoFiltro.Location = new System.Drawing.Point(644, 27);
            this.lblAtivoFiltro.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAtivoFiltro.Name = "lblAtivoFiltro";
            this.lblAtivoFiltro.Size = new System.Drawing.Size(40, 16);
            this.lblAtivoFiltro.TabIndex = 4;
            this.lblAtivoFiltro.Text = "Ativo:";
            // 
            // txtDocFiltro
            // 
            this.txtDocFiltro.Location = new System.Drawing.Point(427, 23);
            this.txtDocFiltro.Margin = new System.Windows.Forms.Padding(4);
            this.txtDocFiltro.Name = "txtDocFiltro";
            this.txtDocFiltro.Size = new System.Drawing.Size(199, 22);
            this.txtDocFiltro.TabIndex = 3;
            // 
            // lblDocFiltro
            // 
            this.lblDocFiltro.AutoSize = true;
            this.lblDocFiltro.Location = new System.Drawing.Point(331, 27);
            this.lblDocFiltro.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDocFiltro.Name = "lblDocFiltro";
            this.lblDocFiltro.Size = new System.Drawing.Size(79, 16);
            this.lblDocFiltro.TabIndex = 2;
            this.lblDocFiltro.Text = "Documento:";
            // 
            // txtNomeFiltro
            // 
            this.txtNomeFiltro.Location = new System.Drawing.Point(73, 23);
            this.txtNomeFiltro.Margin = new System.Windows.Forms.Padding(4);
            this.txtNomeFiltro.Name = "txtNomeFiltro";
            this.txtNomeFiltro.Size = new System.Drawing.Size(239, 22);
            this.txtNomeFiltro.TabIndex = 1;
            // 
            // lblNomeFiltro
            // 
            this.lblNomeFiltro.AutoSize = true;
            this.lblNomeFiltro.Location = new System.Drawing.Point(11, 27);
            this.lblNomeFiltro.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNomeFiltro.Name = "lblNomeFiltro";
            this.lblNomeFiltro.Size = new System.Drawing.Size(47, 16);
            this.lblNomeFiltro.TabIndex = 0;
            this.lblNomeFiltro.Text = "Nome:";
            // 
            // dgvClientes
            // 
            this.dgvClientes.AllowUserToAddRows = false;
            this.dgvClientes.AllowUserToDeleteRows = false;
            this.dgvClientes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvClientes.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colId,
            this.colNome,
            this.colDocumento,
            this.colTipo,
            this.colEmail,
            this.colTelefone,
            this.colAtivo});
            this.dgvClientes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvClientes.Location = new System.Drawing.Point(0, 123);
            this.dgvClientes.Margin = new System.Windows.Forms.Padding(4);
            this.dgvClientes.MultiSelect = false;
            this.dgvClientes.Name = "dgvClientes";
            this.dgvClientes.ReadOnly = true;
            this.dgvClientes.RowHeadersWidth = 51;
            this.dgvClientes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvClientes.Size = new System.Drawing.Size(1200, 387);
            this.dgvClientes.TabIndex = 2;
            this.dgvClientes.SelectionChanged += new System.EventHandler(this.DgvClientes_SelectionChanged);
            // 
            // colId
            // 
            this.colId.DataPropertyName = "Id";
            this.colId.HeaderText = "Id";
            this.colId.MinimumWidth = 6;
            this.colId.Name = "colId";
            this.colId.ReadOnly = true;
            this.colId.Visible = false;
            this.colId.Width = 50;
            // 
            // colNome
            // 
            this.colNome.DataPropertyName = "Nome";
            this.colNome.HeaderText = "Nome";
            this.colNome.MinimumWidth = 6;
            this.colNome.Name = "colNome";
            this.colNome.ReadOnly = true;
            this.colNome.Width = 200;
            // 
            // colDocumento
            // 
            this.colDocumento.DataPropertyName = "Documento";
            this.colDocumento.HeaderText = "Documento";
            this.colDocumento.MinimumWidth = 6;
            this.colDocumento.Name = "colDocumento";
            this.colDocumento.ReadOnly = true;
            this.colDocumento.Width = 130;
            // 
            // colTipo
            // 
            this.colTipo.DataPropertyName = "TipoDisplay";
            this.colTipo.HeaderText = "Tipo";
            this.colTipo.MinimumWidth = 6;
            this.colTipo.Name = "colTipo";
            this.colTipo.ReadOnly = true;
            this.colTipo.Width = 80;
            // 
            // colEmail
            // 
            this.colEmail.DataPropertyName = "Email";
            this.colEmail.HeaderText = "Email";
            this.colEmail.MinimumWidth = 6;
            this.colEmail.Name = "colEmail";
            this.colEmail.ReadOnly = true;
            this.colEmail.Width = 180;
            // 
            // colTelefone
            // 
            this.colTelefone.DataPropertyName = "Telefone";
            this.colTelefone.HeaderText = "Telefone";
            this.colTelefone.MinimumWidth = 6;
            this.colTelefone.Name = "colTelefone";
            this.colTelefone.ReadOnly = true;
            this.colTelefone.Width = 110;
            // 
            // colAtivo
            // 
            this.colAtivo.DataPropertyName = "AtivoDisplay";
            this.colAtivo.HeaderText = "Ativo";
            this.colAtivo.MinimumWidth = 6;
            this.colAtivo.Name = "colAtivo";
            this.colAtivo.ReadOnly = true;
            this.colAtivo.Width = 125;
            // 
            // pnlPaginacao
            // 
            this.pnlPaginacao.Controls.Add(this.btnProxima);
            this.pnlPaginacao.Controls.Add(this.lblPagina);
            this.pnlPaginacao.Controls.Add(this.btnAnterior);
            this.pnlPaginacao.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlPaginacao.Location = new System.Drawing.Point(0, 510);
            this.pnlPaginacao.Margin = new System.Windows.Forms.Padding(4);
            this.pnlPaginacao.Name = "pnlPaginacao";
            this.pnlPaginacao.Size = new System.Drawing.Size(1200, 44);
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
            // pnlDetalhe
            // 
            this.pnlDetalhe.Controls.Add(this.grpDetalhe);
            this.pnlDetalhe.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlDetalhe.Location = new System.Drawing.Point(0, 554);
            this.pnlDetalhe.Margin = new System.Windows.Forms.Padding(4);
            this.pnlDetalhe.Name = "pnlDetalhe";
            this.pnlDetalhe.Size = new System.Drawing.Size(1200, 160);
            this.pnlDetalhe.TabIndex = 4;
            this.pnlDetalhe.Visible = false;
            // 
            // grpDetalhe
            // 
            this.grpDetalhe.Controls.Add(this.btnCancelarDetalhe);
            this.grpDetalhe.Controls.Add(this.btnSalvar);
            this.grpDetalhe.Controls.Add(this.chkAtivo);
            this.grpDetalhe.Controls.Add(this.txtTelefone);
            this.grpDetalhe.Controls.Add(this.lblTelefone);
            this.grpDetalhe.Controls.Add(this.txtEmail);
            this.grpDetalhe.Controls.Add(this.lblEmail);
            this.grpDetalhe.Controls.Add(this.cmbTipo);
            this.grpDetalhe.Controls.Add(this.lblTipo);
            this.grpDetalhe.Controls.Add(this.txtDocumento);
            this.grpDetalhe.Controls.Add(this.lblDocumento);
            this.grpDetalhe.Controls.Add(this.txtNome);
            this.grpDetalhe.Controls.Add(this.lblNome);
            this.grpDetalhe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpDetalhe.Location = new System.Drawing.Point(0, 0);
            this.grpDetalhe.Margin = new System.Windows.Forms.Padding(4);
            this.grpDetalhe.Name = "grpDetalhe";
            this.grpDetalhe.Padding = new System.Windows.Forms.Padding(4);
            this.grpDetalhe.Size = new System.Drawing.Size(1200, 160);
            this.grpDetalhe.TabIndex = 0;
            this.grpDetalhe.TabStop = false;
            this.grpDetalhe.Text = "Dados do Cliente";
            // 
            // btnCancelarDetalhe
            // 
            this.btnCancelarDetalhe.Location = new System.Drawing.Point(141, 111);
            this.btnCancelarDetalhe.Margin = new System.Windows.Forms.Padding(4);
            this.btnCancelarDetalhe.Name = "btnCancelarDetalhe";
            this.btnCancelarDetalhe.Size = new System.Drawing.Size(120, 32);
            this.btnCancelarDetalhe.TabIndex = 12;
            this.btnCancelarDetalhe.Text = "Cancelar";
            this.btnCancelarDetalhe.UseVisualStyleBackColor = true;
            this.btnCancelarDetalhe.Click += new System.EventHandler(this.BtnCancelarDetalhe_Click);
            // 
            // btnSalvar
            // 
            this.btnSalvar.Location = new System.Drawing.Point(11, 111);
            this.btnSalvar.Margin = new System.Windows.Forms.Padding(4);
            this.btnSalvar.Name = "btnSalvar";
            this.btnSalvar.Size = new System.Drawing.Size(120, 32);
            this.btnSalvar.TabIndex = 11;
            this.btnSalvar.Text = "Salvar";
            this.btnSalvar.UseVisualStyleBackColor = true;
            this.btnSalvar.Click += new System.EventHandler(this.BtnSalvar_Click);
            // 
            // chkAtivo
            // 
            this.chkAtivo.AutoSize = true;
            this.chkAtivo.Checked = true;
            this.chkAtivo.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAtivo.Location = new System.Drawing.Point(660, 70);
            this.chkAtivo.Margin = new System.Windows.Forms.Padding(4);
            this.chkAtivo.Name = "chkAtivo";
            this.chkAtivo.Size = new System.Drawing.Size(59, 20);
            this.chkAtivo.TabIndex = 10;
            this.chkAtivo.Text = "Ativo";
            this.chkAtivo.UseVisualStyleBackColor = true;
            // 
            // txtTelefone
            // 
            this.txtTelefone.Location = new System.Drawing.Point(453, 68);
            this.txtTelefone.Margin = new System.Windows.Forms.Padding(4);
            this.txtTelefone.Name = "txtTelefone";
            this.txtTelefone.Size = new System.Drawing.Size(185, 22);
            this.txtTelefone.TabIndex = 9;
            // 
            // lblTelefone
            // 
            this.lblTelefone.AutoSize = true;
            this.lblTelefone.Location = new System.Drawing.Point(371, 71);
            this.lblTelefone.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTelefone.Name = "lblTelefone";
            this.lblTelefone.Size = new System.Drawing.Size(64, 16);
            this.lblTelefone.TabIndex = 8;
            this.lblTelefone.Text = "Telefone:";
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(87, 68);
            this.txtEmail.Margin = new System.Windows.Forms.Padding(4);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(265, 22);
            this.txtEmail.TabIndex = 7;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(11, 71);
            this.lblEmail.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(48, 16);
            this.lblEmail.TabIndex = 6;
            this.lblEmail.Text = "E-mail:";
            // 
            // cmbTipo
            // 
            this.cmbTipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipo.FormattingEnabled = true;
            this.cmbTipo.Items.AddRange(new object[] {
            "Física",
            "Jurídica"});
            this.cmbTipo.Location = new System.Drawing.Point(727, 26);
            this.cmbTipo.Margin = new System.Windows.Forms.Padding(4);
            this.cmbTipo.Name = "cmbTipo";
            this.cmbTipo.Size = new System.Drawing.Size(132, 24);
            this.cmbTipo.TabIndex = 5;
            // 
            // lblTipo
            // 
            this.lblTipo.AutoSize = true;
            this.lblTipo.Location = new System.Drawing.Point(683, 30);
            this.lblTipo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTipo.Name = "lblTipo";
            this.lblTipo.Size = new System.Drawing.Size(38, 16);
            this.lblTipo.TabIndex = 4;
            this.lblTipo.Text = "Tipo:";
            // 
            // txtDocumento
            // 
            this.txtDocumento.Location = new System.Drawing.Point(477, 26);
            this.txtDocumento.Margin = new System.Windows.Forms.Padding(4);
            this.txtDocumento.Name = "txtDocumento";
            this.txtDocumento.Size = new System.Drawing.Size(185, 22);
            this.txtDocumento.TabIndex = 3;
            // 
            // lblDocumento
            // 
            this.lblDocumento.AutoSize = true;
            this.lblDocumento.Location = new System.Drawing.Point(371, 30);
            this.lblDocumento.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDocumento.Name = "lblDocumento";
            this.lblDocumento.Size = new System.Drawing.Size(87, 16);
            this.lblDocumento.TabIndex = 2;
            this.lblDocumento.Text = "Documento *:";
            // 
            // txtNome
            // 
            this.txtNome.Location = new System.Drawing.Point(87, 26);
            this.txtNome.Margin = new System.Windows.Forms.Padding(4);
            this.txtNome.Name = "txtNome";
            this.txtNome.Size = new System.Drawing.Size(265, 22);
            this.txtNome.TabIndex = 1;
            // 
            // lblNome
            // 
            this.lblNome.AutoSize = true;
            this.lblNome.Location = new System.Drawing.Point(11, 30);
            this.lblNome.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNome.Name = "lblNome";
            this.lblNome.Size = new System.Drawing.Size(55, 16);
            this.lblNome.TabIndex = 0;
            this.lblNome.Text = "Nome *:";
            // 
            // FrmClientes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 714);
            this.Controls.Add(this.dgvClientes);
            this.Controls.Add(this.pnlPaginacao);
            this.Controls.Add(this.pnlDetalhe);
            this.Controls.Add(this.grpFiltros);
            this.Controls.Add(this.pnlAcoes);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FrmClientes";
            this.Text = "Clientes";
            this.Load += new System.EventHandler(this.FrmClientes_Load);
            this.pnlAcoes.ResumeLayout(false);
            this.grpFiltros.ResumeLayout(false);
            this.grpFiltros.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClientes)).EndInit();
            this.pnlPaginacao.ResumeLayout(false);
            this.pnlPaginacao.PerformLayout();
            this.pnlDetalhe.ResumeLayout(false);
            this.grpDetalhe.ResumeLayout(false);
            this.grpDetalhe.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlAcoes;
        private System.Windows.Forms.Button btnNovo;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Button btnExcluir;
        private System.Windows.Forms.GroupBox grpFiltros;
        private System.Windows.Forms.Label lblNomeFiltro;
        private System.Windows.Forms.TextBox txtNomeFiltro;
        private System.Windows.Forms.Label lblDocFiltro;
        private System.Windows.Forms.TextBox txtDocFiltro;
        private System.Windows.Forms.Label lblAtivoFiltro;
        private System.Windows.Forms.ComboBox cmbAtivoFiltro;
        private System.Windows.Forms.Button btnPesquisar;
        private System.Windows.Forms.Button btnLimpar;
        private System.Windows.Forms.DataGridView dgvClientes;
        private System.Windows.Forms.Panel pnlPaginacao;
        private System.Windows.Forms.Button btnAnterior;
        private System.Windows.Forms.Label lblPagina;
        private System.Windows.Forms.Button btnProxima;
        private System.Windows.Forms.Panel pnlDetalhe;
        private System.Windows.Forms.GroupBox grpDetalhe;
        private System.Windows.Forms.Label lblNome;
        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.Label lblDocumento;
        private System.Windows.Forms.TextBox txtDocumento;
        private System.Windows.Forms.Label lblTipo;
        private System.Windows.Forms.ComboBox cmbTipo;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblTelefone;
        private System.Windows.Forms.TextBox txtTelefone;
        private System.Windows.Forms.CheckBox chkAtivo;
        private System.Windows.Forms.Button btnSalvar;
        private System.Windows.Forms.Button btnCancelarDetalhe;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNome;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDocumento;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTipo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTelefone;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAtivo;
    }
}

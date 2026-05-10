namespace torinOS.Forms
{
    partial class FrmServicos
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmServicos));
            this.pnlAcoes = new System.Windows.Forms.Panel();
            this.btnDesativar = new System.Windows.Forms.Button();
            this.btnEditar = new System.Windows.Forms.Button();
            this.btnNovo = new System.Windows.Forms.Button();
            this.grpFiltros = new System.Windows.Forms.GroupBox();
            this.btnLimpar = new System.Windows.Forms.Button();
            this.btnPesquisar = new System.Windows.Forms.Button();
            this.cmbAtivoFiltro = new System.Windows.Forms.ComboBox();
            this.lblAtivoFiltro = new System.Windows.Forms.Label();
            this.txtNomeFiltro = new System.Windows.Forms.TextBox();
            this.lblNomeFiltro = new System.Windows.Forms.Label();
            this.dgvServicos = new System.Windows.Forms.DataGridView();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNome = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCodigo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUnidade = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colValorBase = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPercentual = new System.Windows.Forms.DataGridViewTextBoxColumn();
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
            this.nudPercentual = new System.Windows.Forms.NumericUpDown();
            this.lblPercentual = new System.Windows.Forms.Label();
            this.nudValorBase = new System.Windows.Forms.NumericUpDown();
            this.lblValorBase = new System.Windows.Forms.Label();
            this.txtUnidadeMedida = new System.Windows.Forms.TextBox();
            this.lblUnidadeMedida = new System.Windows.Forms.Label();
            this.txtCodigoInterno = new System.Windows.Forms.TextBox();
            this.lblCodigoInterno = new System.Windows.Forms.Label();
            this.txtDescricao = new System.Windows.Forms.TextBox();
            this.lblDescricao = new System.Windows.Forms.Label();
            this.txtNome = new System.Windows.Forms.TextBox();
            this.lblNome = new System.Windows.Forms.Label();
            this.pnlAcoes.SuspendLayout();
            this.grpFiltros.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvServicos)).BeginInit();
            this.pnlPaginacao.SuspendLayout();
            this.pnlDetalhe.SuspendLayout();
            this.grpDetalhe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPercentual)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudValorBase)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlAcoes
            // 
            this.pnlAcoes.Controls.Add(this.btnDesativar);
            this.pnlAcoes.Controls.Add(this.btnEditar);
            this.pnlAcoes.Controls.Add(this.btnNovo);
            this.pnlAcoes.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAcoes.Location = new System.Drawing.Point(0, 0);
            this.pnlAcoes.Margin = new System.Windows.Forms.Padding(4);
            this.pnlAcoes.Name = "pnlAcoes";
            this.pnlAcoes.Size = new System.Drawing.Size(1147, 49);
            this.pnlAcoes.TabIndex = 0;
            // 
            // btnDesativar
            // 
            this.btnDesativar.Location = new System.Drawing.Point(245, 10);
            this.btnDesativar.Margin = new System.Windows.Forms.Padding(4);
            this.btnDesativar.Name = "btnDesativar";
            this.btnDesativar.Size = new System.Drawing.Size(107, 32);
            this.btnDesativar.TabIndex = 2;
            this.btnDesativar.Text = "Desativar";
            this.btnDesativar.UseVisualStyleBackColor = true;
            this.btnDesativar.Click += new System.EventHandler(this.BtnDesativar_Click);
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
            this.grpFiltros.Controls.Add(this.txtNomeFiltro);
            this.grpFiltros.Controls.Add(this.lblNomeFiltro);
            this.grpFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpFiltros.Location = new System.Drawing.Point(0, 49);
            this.grpFiltros.Margin = new System.Windows.Forms.Padding(4);
            this.grpFiltros.Name = "grpFiltros";
            this.grpFiltros.Padding = new System.Windows.Forms.Padding(4);
            this.grpFiltros.Size = new System.Drawing.Size(1147, 74);
            this.grpFiltros.TabIndex = 1;
            this.grpFiltros.TabStop = false;
            this.grpFiltros.Text = "Filtros";
            // 
            // btnLimpar
            // 
            this.btnLimpar.Location = new System.Drawing.Point(664, 22);
            this.btnLimpar.Margin = new System.Windows.Forms.Padding(4);
            this.btnLimpar.Name = "btnLimpar";
            this.btnLimpar.Size = new System.Drawing.Size(93, 32);
            this.btnLimpar.TabIndex = 5;
            this.btnLimpar.Text = "Limpar";
            this.btnLimpar.UseVisualStyleBackColor = true;
            this.btnLimpar.Click += new System.EventHandler(this.BtnLimpar_Click);
            // 
            // btnPesquisar
            // 
            this.btnPesquisar.Location = new System.Drawing.Point(533, 22);
            this.btnPesquisar.Margin = new System.Windows.Forms.Padding(4);
            this.btnPesquisar.Name = "btnPesquisar";
            this.btnPesquisar.Size = new System.Drawing.Size(120, 32);
            this.btnPesquisar.TabIndex = 4;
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
            this.cmbAtivoFiltro.Location = new System.Drawing.Point(409, 23);
            this.cmbAtivoFiltro.Margin = new System.Windows.Forms.Padding(4);
            this.cmbAtivoFiltro.Name = "cmbAtivoFiltro";
            this.cmbAtivoFiltro.Size = new System.Drawing.Size(105, 24);
            this.cmbAtivoFiltro.TabIndex = 3;
            // 
            // lblAtivoFiltro
            // 
            this.lblAtivoFiltro.AutoSize = true;
            this.lblAtivoFiltro.Location = new System.Drawing.Point(360, 27);
            this.lblAtivoFiltro.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAtivoFiltro.Name = "lblAtivoFiltro";
            this.lblAtivoFiltro.Size = new System.Drawing.Size(40, 16);
            this.lblAtivoFiltro.TabIndex = 2;
            this.lblAtivoFiltro.Text = "Ativo:";
            // 
            // txtNomeFiltro
            // 
            this.txtNomeFiltro.Location = new System.Drawing.Point(73, 23);
            this.txtNomeFiltro.Margin = new System.Windows.Forms.Padding(4);
            this.txtNomeFiltro.Name = "txtNomeFiltro";
            this.txtNomeFiltro.Size = new System.Drawing.Size(265, 22);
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
            // dgvServicos
            // 
            this.dgvServicos.AllowUserToAddRows = false;
            this.dgvServicos.AllowUserToDeleteRows = false;
            this.dgvServicos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvServicos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colId,
            this.colNome,
            this.colCodigo,
            this.colUnidade,
            this.colValorBase,
            this.colPercentual,
            this.colAtivo});
            this.dgvServicos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvServicos.Location = new System.Drawing.Point(0, 123);
            this.dgvServicos.Margin = new System.Windows.Forms.Padding(4);
            this.dgvServicos.MultiSelect = false;
            this.dgvServicos.Name = "dgvServicos";
            this.dgvServicos.ReadOnly = true;
            this.dgvServicos.RowHeadersWidth = 51;
            this.dgvServicos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvServicos.Size = new System.Drawing.Size(1147, 283);
            this.dgvServicos.TabIndex = 2;
            this.dgvServicos.SelectionChanged += new System.EventHandler(this.DgvServicos_SelectionChanged);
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
            this.colNome.Width = 220;
            // 
            // colCodigo
            // 
            this.colCodigo.DataPropertyName = "CodigoInterno";
            this.colCodigo.HeaderText = "Código";
            this.colCodigo.MinimumWidth = 6;
            this.colCodigo.Name = "colCodigo";
            this.colCodigo.ReadOnly = true;
            this.colCodigo.Width = 125;
            // 
            // colUnidade
            // 
            this.colUnidade.DataPropertyName = "UnidadeMedida";
            this.colUnidade.HeaderText = "Unidade";
            this.colUnidade.MinimumWidth = 6;
            this.colUnidade.Name = "colUnidade";
            this.colUnidade.ReadOnly = true;
            this.colUnidade.Width = 80;
            // 
            // colValorBase
            // 
            this.colValorBase.DataPropertyName = "ValorBaseDisplay";
            this.colValorBase.HeaderText = "Valor Base";
            this.colValorBase.MinimumWidth = 6;
            this.colValorBase.Name = "colValorBase";
            this.colValorBase.ReadOnly = true;
            this.colValorBase.Width = 110;
            // 
            // colPercentual
            // 
            this.colPercentual.DataPropertyName = "PercentualImpostoDisplay";
            this.colPercentual.HeaderText = "% Imposto";
            this.colPercentual.MinimumWidth = 6;
            this.colPercentual.Name = "colPercentual";
            this.colPercentual.ReadOnly = true;
            this.colPercentual.Width = 125;
            // 
            // colAtivo
            // 
            this.colAtivo.DataPropertyName = "AtivoDisplay";
            this.colAtivo.HeaderText = "Ativo";
            this.colAtivo.MinimumWidth = 6;
            this.colAtivo.Name = "colAtivo";
            this.colAtivo.ReadOnly = true;
            this.colAtivo.Width = 60;
            // 
            // pnlPaginacao
            // 
            this.pnlPaginacao.Controls.Add(this.btnProxima);
            this.pnlPaginacao.Controls.Add(this.lblPagina);
            this.pnlPaginacao.Controls.Add(this.btnAnterior);
            this.pnlPaginacao.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlPaginacao.Location = new System.Drawing.Point(0, 406);
            this.pnlPaginacao.Margin = new System.Windows.Forms.Padding(4);
            this.pnlPaginacao.Name = "pnlPaginacao";
            this.pnlPaginacao.Size = new System.Drawing.Size(1147, 44);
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
            this.pnlDetalhe.Location = new System.Drawing.Point(0, 450);
            this.pnlDetalhe.Margin = new System.Windows.Forms.Padding(4);
            this.pnlDetalhe.Name = "pnlDetalhe";
            this.pnlDetalhe.Size = new System.Drawing.Size(1147, 215);
            this.pnlDetalhe.TabIndex = 4;
            this.pnlDetalhe.Visible = false;
            // 
            // grpDetalhe
            // 
            this.grpDetalhe.Controls.Add(this.btnCancelarDetalhe);
            this.grpDetalhe.Controls.Add(this.btnSalvar);
            this.grpDetalhe.Controls.Add(this.chkAtivo);
            this.grpDetalhe.Controls.Add(this.nudPercentual);
            this.grpDetalhe.Controls.Add(this.lblPercentual);
            this.grpDetalhe.Controls.Add(this.nudValorBase);
            this.grpDetalhe.Controls.Add(this.lblValorBase);
            this.grpDetalhe.Controls.Add(this.txtUnidadeMedida);
            this.grpDetalhe.Controls.Add(this.lblUnidadeMedida);
            this.grpDetalhe.Controls.Add(this.txtCodigoInterno);
            this.grpDetalhe.Controls.Add(this.lblCodigoInterno);
            this.grpDetalhe.Controls.Add(this.txtDescricao);
            this.grpDetalhe.Controls.Add(this.lblDescricao);
            this.grpDetalhe.Controls.Add(this.txtNome);
            this.grpDetalhe.Controls.Add(this.lblNome);
            this.grpDetalhe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpDetalhe.Location = new System.Drawing.Point(0, 0);
            this.grpDetalhe.Margin = new System.Windows.Forms.Padding(4);
            this.grpDetalhe.Name = "grpDetalhe";
            this.grpDetalhe.Padding = new System.Windows.Forms.Padding(4);
            this.grpDetalhe.Size = new System.Drawing.Size(1147, 215);
            this.grpDetalhe.TabIndex = 0;
            this.grpDetalhe.TabStop = false;
            this.grpDetalhe.Text = "Dados do Serviço";
            // 
            // btnCancelarDetalhe
            // 
            this.btnCancelarDetalhe.Location = new System.Drawing.Point(141, 116);
            this.btnCancelarDetalhe.Margin = new System.Windows.Forms.Padding(4);
            this.btnCancelarDetalhe.Name = "btnCancelarDetalhe";
            this.btnCancelarDetalhe.Size = new System.Drawing.Size(120, 32);
            this.btnCancelarDetalhe.TabIndex = 14;
            this.btnCancelarDetalhe.Text = "Cancelar";
            this.btnCancelarDetalhe.UseVisualStyleBackColor = true;
            this.btnCancelarDetalhe.Click += new System.EventHandler(this.BtnCancelarDetalhe_Click);
            // 
            // btnSalvar
            // 
            this.btnSalvar.Location = new System.Drawing.Point(11, 116);
            this.btnSalvar.Margin = new System.Windows.Forms.Padding(4);
            this.btnSalvar.Name = "btnSalvar";
            this.btnSalvar.Size = new System.Drawing.Size(120, 32);
            this.btnSalvar.TabIndex = 13;
            this.btnSalvar.Text = "Salvar";
            this.btnSalvar.UseVisualStyleBackColor = true;
            this.btnSalvar.Click += new System.EventHandler(this.BtnSalvar_Click);
            // 
            // chkAtivo
            // 
            this.chkAtivo.AutoSize = true;
            this.chkAtivo.Checked = true;
            this.chkAtivo.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAtivo.Location = new System.Drawing.Point(973, 70);
            this.chkAtivo.Margin = new System.Windows.Forms.Padding(4);
            this.chkAtivo.Name = "chkAtivo";
            this.chkAtivo.Size = new System.Drawing.Size(59, 20);
            this.chkAtivo.TabIndex = 12;
            this.chkAtivo.Text = "Ativo";
            this.chkAtivo.UseVisualStyleBackColor = true;
            // 
            // nudPercentual
            // 
            this.nudPercentual.DecimalPlaces = 2;
            this.nudPercentual.Location = new System.Drawing.Point(847, 68);
            this.nudPercentual.Margin = new System.Windows.Forms.Padding(4);
            this.nudPercentual.Name = "nudPercentual";
            this.nudPercentual.Size = new System.Drawing.Size(107, 22);
            this.nudPercentual.TabIndex = 11;
            // 
            // lblPercentual
            // 
            this.lblPercentual.AutoSize = true;
            this.lblPercentual.Location = new System.Drawing.Point(747, 71);
            this.lblPercentual.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPercentual.Name = "lblPercentual";
            this.lblPercentual.Size = new System.Drawing.Size(73, 16);
            this.lblPercentual.TabIndex = 10;
            this.lblPercentual.Text = "% Imposto:";
            // 
            // nudValorBase
            // 
            this.nudValorBase.DecimalPlaces = 2;
            this.nudValorBase.Location = new System.Drawing.Point(580, 68);
            this.nudValorBase.Margin = new System.Windows.Forms.Padding(4);
            this.nudValorBase.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.nudValorBase.Name = "nudValorBase";
            this.nudValorBase.Size = new System.Drawing.Size(147, 22);
            this.nudValorBase.TabIndex = 9;
            // 
            // lblValorBase
            // 
            this.lblValorBase.AutoSize = true;
            this.lblValorBase.Location = new System.Drawing.Point(473, 71);
            this.lblValorBase.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblValorBase.Name = "lblValorBase";
            this.lblValorBase.Size = new System.Drawing.Size(85, 16);
            this.lblValorBase.TabIndex = 8;
            this.lblValorBase.Text = "Valor Base *:";
            // 
            // txtUnidadeMedida
            // 
            this.txtUnidadeMedida.Location = new System.Drawing.Point(344, 68);
            this.txtUnidadeMedida.Margin = new System.Windows.Forms.Padding(4);
            this.txtUnidadeMedida.Name = "txtUnidadeMedida";
            this.txtUnidadeMedida.Size = new System.Drawing.Size(105, 22);
            this.txtUnidadeMedida.TabIndex = 7;
            // 
            // lblUnidadeMedida
            // 
            this.lblUnidadeMedida.AutoSize = true;
            this.lblUnidadeMedida.Location = new System.Drawing.Point(267, 71);
            this.lblUnidadeMedida.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblUnidadeMedida.Name = "lblUnidadeMedida";
            this.lblUnidadeMedida.Size = new System.Drawing.Size(62, 16);
            this.lblUnidadeMedida.TabIndex = 6;
            this.lblUnidadeMedida.Text = "Unidade:";
            // 
            // txtCodigoInterno
            // 
            this.txtCodigoInterno.Location = new System.Drawing.Point(87, 68);
            this.txtCodigoInterno.Margin = new System.Windows.Forms.Padding(4);
            this.txtCodigoInterno.Name = "txtCodigoInterno";
            this.txtCodigoInterno.Size = new System.Drawing.Size(159, 22);
            this.txtCodigoInterno.TabIndex = 5;
            // 
            // lblCodigoInterno
            // 
            this.lblCodigoInterno.AutoSize = true;
            this.lblCodigoInterno.Location = new System.Drawing.Point(11, 71);
            this.lblCodigoInterno.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCodigoInterno.Name = "lblCodigoInterno";
            this.lblCodigoInterno.Size = new System.Drawing.Size(54, 16);
            this.lblCodigoInterno.TabIndex = 4;
            this.lblCodigoInterno.Text = "Código:";
            // 
            // txtDescricao
            // 
            this.txtDescricao.Location = new System.Drawing.Point(483, 26);
            this.txtDescricao.Margin = new System.Windows.Forms.Padding(4);
            this.txtDescricao.Name = "txtDescricao";
            this.txtDescricao.Size = new System.Drawing.Size(505, 22);
            this.txtDescricao.TabIndex = 3;
            // 
            // lblDescricao
            // 
            this.lblDescricao.AutoSize = true;
            this.lblDescricao.Location = new System.Drawing.Point(400, 30);
            this.lblDescricao.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDescricao.Name = "lblDescricao";
            this.lblDescricao.Size = new System.Drawing.Size(72, 16);
            this.lblDescricao.TabIndex = 2;
            this.lblDescricao.Text = "Descrição:";
            // 
            // txtNome
            // 
            this.txtNome.Location = new System.Drawing.Point(87, 26);
            this.txtNome.Margin = new System.Windows.Forms.Padding(4);
            this.txtNome.Name = "txtNome";
            this.txtNome.Size = new System.Drawing.Size(292, 22);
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
            // FrmServicos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1147, 665);
            this.Controls.Add(this.dgvServicos);
            this.Controls.Add(this.pnlPaginacao);
            this.Controls.Add(this.pnlDetalhe);
            this.Controls.Add(this.grpFiltros);
            this.Controls.Add(this.pnlAcoes);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FrmServicos";
            this.Text = "Serviços";
            this.Load += new System.EventHandler(this.FrmServicos_Load);
            this.pnlAcoes.ResumeLayout(false);
            this.grpFiltros.ResumeLayout(false);
            this.grpFiltros.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvServicos)).EndInit();
            this.pnlPaginacao.ResumeLayout(false);
            this.pnlPaginacao.PerformLayout();
            this.pnlDetalhe.ResumeLayout(false);
            this.grpDetalhe.ResumeLayout(false);
            this.grpDetalhe.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPercentual)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudValorBase)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlAcoes;
        private System.Windows.Forms.Button btnNovo;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Button btnDesativar;
        private System.Windows.Forms.GroupBox grpFiltros;
        private System.Windows.Forms.Label lblNomeFiltro;
        private System.Windows.Forms.TextBox txtNomeFiltro;
        private System.Windows.Forms.Label lblAtivoFiltro;
        private System.Windows.Forms.ComboBox cmbAtivoFiltro;
        private System.Windows.Forms.Button btnPesquisar;
        private System.Windows.Forms.Button btnLimpar;
        private System.Windows.Forms.DataGridView dgvServicos;
        private System.Windows.Forms.Panel pnlPaginacao;
        private System.Windows.Forms.Button btnAnterior;
        private System.Windows.Forms.Label lblPagina;
        private System.Windows.Forms.Button btnProxima;
        private System.Windows.Forms.Panel pnlDetalhe;
        private System.Windows.Forms.GroupBox grpDetalhe;
        private System.Windows.Forms.Label lblNome;
        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.Label lblDescricao;
        private System.Windows.Forms.TextBox txtDescricao;
        private System.Windows.Forms.Label lblCodigoInterno;
        private System.Windows.Forms.TextBox txtCodigoInterno;
        private System.Windows.Forms.Label lblUnidadeMedida;
        private System.Windows.Forms.TextBox txtUnidadeMedida;
        private System.Windows.Forms.Label lblValorBase;
        private System.Windows.Forms.NumericUpDown nudValorBase;
        private System.Windows.Forms.Label lblPercentual;
        private System.Windows.Forms.NumericUpDown nudPercentual;
        private System.Windows.Forms.CheckBox chkAtivo;
        private System.Windows.Forms.Button btnSalvar;
        private System.Windows.Forms.Button btnCancelarDetalhe;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNome;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCodigo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUnidade;
        private System.Windows.Forms.DataGridViewTextBoxColumn colValorBase;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPercentual;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAtivo;
    }
}

namespace torinOS.Forms
{
    partial class FrmUsuarios
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmUsuarios));
            this.pnlAcoes = new System.Windows.Forms.Panel();
            this.btnDesativar = new System.Windows.Forms.Button();
            this.btnEditar = new System.Windows.Forms.Button();
            this.btnNovo = new System.Windows.Forms.Button();
            this.grpFiltros = new System.Windows.Forms.GroupBox();
            this.btnLimpar = new System.Windows.Forms.Button();
            this.btnPesquisar = new System.Windows.Forms.Button();
            this.cmbAtivoFiltro = new System.Windows.Forms.ComboBox();
            this.lblAtivoFiltro = new System.Windows.Forms.Label();
            this.txtLoginFiltro = new System.Windows.Forms.TextBox();
            this.lblLoginFiltro = new System.Windows.Forms.Label();
            this.txtNomeFiltro = new System.Windows.Forms.TextBox();
            this.lblNomeFiltro = new System.Windows.Forms.Label();
            this.dgvUsuarios = new System.Windows.Forms.DataGridView();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNome = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLogin = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAdmin = new System.Windows.Forms.DataGridViewTextBoxColumn();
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
            this.chkAdmin = new System.Windows.Forms.CheckBox();
            this.txtSenha = new System.Windows.Forms.TextBox();
            this.lblSenha = new System.Windows.Forms.Label();
            this.txtLogin = new System.Windows.Forms.TextBox();
            this.lblLogin = new System.Windows.Forms.Label();
            this.txtNome = new System.Windows.Forms.TextBox();
            this.lblNome = new System.Windows.Forms.Label();
            this.pnlAcoes.SuspendLayout();
            this.grpFiltros.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsuarios)).BeginInit();
            this.pnlPaginacao.SuspendLayout();
            this.pnlDetalhe.SuspendLayout();
            this.grpDetalhe.SuspendLayout();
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
            this.grpFiltros.Controls.Add(this.txtLoginFiltro);
            this.grpFiltros.Controls.Add(this.lblLoginFiltro);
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
            this.btnLimpar.Location = new System.Drawing.Point(861, 22);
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
            this.btnPesquisar.Location = new System.Drawing.Point(731, 22);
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
            this.cmbAtivoFiltro.Location = new System.Drawing.Point(607, 23);
            this.cmbAtivoFiltro.Margin = new System.Windows.Forms.Padding(4);
            this.cmbAtivoFiltro.Name = "cmbAtivoFiltro";
            this.cmbAtivoFiltro.Size = new System.Drawing.Size(105, 24);
            this.cmbAtivoFiltro.TabIndex = 5;
            // 
            // lblAtivoFiltro
            // 
            this.lblAtivoFiltro.AutoSize = true;
            this.lblAtivoFiltro.Location = new System.Drawing.Point(557, 27);
            this.lblAtivoFiltro.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAtivoFiltro.Name = "lblAtivoFiltro";
            this.lblAtivoFiltro.Size = new System.Drawing.Size(40, 16);
            this.lblAtivoFiltro.TabIndex = 4;
            this.lblAtivoFiltro.Text = "Ativo:";
            // 
            // txtLoginFiltro
            // 
            this.txtLoginFiltro.Location = new System.Drawing.Point(353, 23);
            this.txtLoginFiltro.Margin = new System.Windows.Forms.Padding(4);
            this.txtLoginFiltro.Name = "txtLoginFiltro";
            this.txtLoginFiltro.Size = new System.Drawing.Size(185, 22);
            this.txtLoginFiltro.TabIndex = 3;
            // 
            // lblLoginFiltro
            // 
            this.lblLoginFiltro.AutoSize = true;
            this.lblLoginFiltro.Location = new System.Drawing.Point(304, 27);
            this.lblLoginFiltro.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLoginFiltro.Name = "lblLoginFiltro";
            this.lblLoginFiltro.Size = new System.Drawing.Size(43, 16);
            this.lblLoginFiltro.TabIndex = 2;
            this.lblLoginFiltro.Text = "Login:";
            // 
            // txtNomeFiltro
            // 
            this.txtNomeFiltro.Location = new System.Drawing.Point(73, 23);
            this.txtNomeFiltro.Margin = new System.Windows.Forms.Padding(4);
            this.txtNomeFiltro.Name = "txtNomeFiltro";
            this.txtNomeFiltro.Size = new System.Drawing.Size(212, 22);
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
            // dgvUsuarios
            // 
            this.dgvUsuarios.AllowUserToAddRows = false;
            this.dgvUsuarios.AllowUserToDeleteRows = false;
            this.dgvUsuarios.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUsuarios.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colId,
            this.colNome,
            this.colLogin,
            this.colAdmin,
            this.colAtivo});
            this.dgvUsuarios.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvUsuarios.Location = new System.Drawing.Point(0, 123);
            this.dgvUsuarios.Margin = new System.Windows.Forms.Padding(4);
            this.dgvUsuarios.MultiSelect = false;
            this.dgvUsuarios.Name = "dgvUsuarios";
            this.dgvUsuarios.ReadOnly = true;
            this.dgvUsuarios.RowHeadersWidth = 51;
            this.dgvUsuarios.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUsuarios.Size = new System.Drawing.Size(1147, 395);
            this.dgvUsuarios.TabIndex = 2;
            this.dgvUsuarios.SelectionChanged += new System.EventHandler(this.DgvUsuarios_SelectionChanged);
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
            // colLogin
            // 
            this.colLogin.DataPropertyName = "Login";
            this.colLogin.HeaderText = "Login";
            this.colLogin.MinimumWidth = 6;
            this.colLogin.Name = "colLogin";
            this.colLogin.ReadOnly = true;
            this.colLogin.Width = 150;
            // 
            // colAdmin
            // 
            this.colAdmin.DataPropertyName = "AdminDisplay";
            this.colAdmin.HeaderText = "Admin";
            this.colAdmin.MinimumWidth = 6;
            this.colAdmin.Name = "colAdmin";
            this.colAdmin.ReadOnly = true;
            this.colAdmin.Width = 70;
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
            this.pnlPaginacao.Location = new System.Drawing.Point(0, 518);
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
            this.pnlDetalhe.Location = new System.Drawing.Point(0, 562);
            this.pnlDetalhe.Margin = new System.Windows.Forms.Padding(4);
            this.pnlDetalhe.Name = "pnlDetalhe";
            this.pnlDetalhe.Size = new System.Drawing.Size(1147, 135);
            this.pnlDetalhe.TabIndex = 4;
            this.pnlDetalhe.Visible = false;
            // 
            // grpDetalhe
            // 
            this.grpDetalhe.Controls.Add(this.btnCancelarDetalhe);
            this.grpDetalhe.Controls.Add(this.btnSalvar);
            this.grpDetalhe.Controls.Add(this.chkAtivo);
            this.grpDetalhe.Controls.Add(this.chkAdmin);
            this.grpDetalhe.Controls.Add(this.txtSenha);
            this.grpDetalhe.Controls.Add(this.lblSenha);
            this.grpDetalhe.Controls.Add(this.txtLogin);
            this.grpDetalhe.Controls.Add(this.lblLogin);
            this.grpDetalhe.Controls.Add(this.txtNome);
            this.grpDetalhe.Controls.Add(this.lblNome);
            this.grpDetalhe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpDetalhe.Location = new System.Drawing.Point(0, 0);
            this.grpDetalhe.Margin = new System.Windows.Forms.Padding(4);
            this.grpDetalhe.Name = "grpDetalhe";
            this.grpDetalhe.Padding = new System.Windows.Forms.Padding(4);
            this.grpDetalhe.Size = new System.Drawing.Size(1147, 135);
            this.grpDetalhe.TabIndex = 0;
            this.grpDetalhe.TabStop = false;
            this.grpDetalhe.Text = "Dados do Usuário";
            // 
            // btnCancelarDetalhe
            // 
            this.btnCancelarDetalhe.Location = new System.Drawing.Point(141, 101);
            this.btnCancelarDetalhe.Margin = new System.Windows.Forms.Padding(4);
            this.btnCancelarDetalhe.Name = "btnCancelarDetalhe";
            this.btnCancelarDetalhe.Size = new System.Drawing.Size(120, 32);
            this.btnCancelarDetalhe.TabIndex = 9;
            this.btnCancelarDetalhe.Text = "Cancelar";
            this.btnCancelarDetalhe.UseVisualStyleBackColor = true;
            this.btnCancelarDetalhe.Click += new System.EventHandler(this.BtnCancelarDetalhe_Click);
            // 
            // btnSalvar
            // 
            this.btnSalvar.Location = new System.Drawing.Point(11, 101);
            this.btnSalvar.Margin = new System.Windows.Forms.Padding(4);
            this.btnSalvar.Name = "btnSalvar";
            this.btnSalvar.Size = new System.Drawing.Size(120, 32);
            this.btnSalvar.TabIndex = 8;
            this.btnSalvar.Text = "Salvar";
            this.btnSalvar.UseVisualStyleBackColor = true;
            this.btnSalvar.Click += new System.EventHandler(this.BtnSalvar_Click);
            // 
            // chkAtivo
            // 
            this.chkAtivo.AutoSize = true;
            this.chkAtivo.Checked = true;
            this.chkAtivo.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAtivo.Location = new System.Drawing.Point(173, 74);
            this.chkAtivo.Margin = new System.Windows.Forms.Padding(4);
            this.chkAtivo.Name = "chkAtivo";
            this.chkAtivo.Size = new System.Drawing.Size(59, 20);
            this.chkAtivo.TabIndex = 7;
            this.chkAtivo.Text = "Ativo";
            this.chkAtivo.UseVisualStyleBackColor = true;
            // 
            // chkAdmin
            // 
            this.chkAdmin.AutoSize = true;
            this.chkAdmin.Location = new System.Drawing.Point(11, 74);
            this.chkAdmin.Margin = new System.Windows.Forms.Padding(4);
            this.chkAdmin.Name = "chkAdmin";
            this.chkAdmin.Size = new System.Drawing.Size(112, 20);
            this.chkAdmin.TabIndex = 6;
            this.chkAdmin.Text = "Administrador";
            this.chkAdmin.UseVisualStyleBackColor = true;
            // 
            // txtSenha
            // 
            this.txtSenha.Location = new System.Drawing.Point(680, 26);
            this.txtSenha.Margin = new System.Windows.Forms.Padding(4);
            this.txtSenha.Name = "txtSenha";
            this.txtSenha.PasswordChar = '●';
            this.txtSenha.Size = new System.Drawing.Size(185, 22);
            this.txtSenha.TabIndex = 5;
            // 
            // lblSenha
            // 
            this.lblSenha.AutoSize = true;
            this.lblSenha.Location = new System.Drawing.Point(613, 30);
            this.lblSenha.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSenha.Name = "lblSenha";
            this.lblSenha.Size = new System.Drawing.Size(57, 16);
            this.lblSenha.TabIndex = 4;
            this.lblSenha.Text = "Senha *:";
            // 
            // txtLogin
            // 
            this.txtLogin.Location = new System.Drawing.Point(407, 26);
            this.txtLogin.Margin = new System.Windows.Forms.Padding(4);
            this.txtLogin.Name = "txtLogin";
            this.txtLogin.Size = new System.Drawing.Size(185, 22);
            this.txtLogin.TabIndex = 3;
            // 
            // lblLogin
            // 
            this.lblLogin.AutoSize = true;
            this.lblLogin.Location = new System.Drawing.Point(347, 30);
            this.lblLogin.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLogin.Name = "lblLogin";
            this.lblLogin.Size = new System.Drawing.Size(51, 16);
            this.lblLogin.TabIndex = 2;
            this.lblLogin.Text = "Login *:";
            // 
            // txtNome
            // 
            this.txtNome.Location = new System.Drawing.Point(87, 26);
            this.txtNome.Margin = new System.Windows.Forms.Padding(4);
            this.txtNome.Name = "txtNome";
            this.txtNome.Size = new System.Drawing.Size(239, 22);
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
            // FrmUsuarios
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1147, 697);
            this.Controls.Add(this.dgvUsuarios);
            this.Controls.Add(this.pnlPaginacao);
            this.Controls.Add(this.pnlDetalhe);
            this.Controls.Add(this.grpFiltros);
            this.Controls.Add(this.pnlAcoes);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FrmUsuarios";
            this.Text = "Usuários";
            this.Load += new System.EventHandler(this.FrmUsuarios_Load);
            this.pnlAcoes.ResumeLayout(false);
            this.grpFiltros.ResumeLayout(false);
            this.grpFiltros.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsuarios)).EndInit();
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
        private System.Windows.Forms.Button btnDesativar;
        private System.Windows.Forms.GroupBox grpFiltros;
        private System.Windows.Forms.Label lblNomeFiltro;
        private System.Windows.Forms.TextBox txtNomeFiltro;
        private System.Windows.Forms.Label lblLoginFiltro;
        private System.Windows.Forms.TextBox txtLoginFiltro;
        private System.Windows.Forms.Label lblAtivoFiltro;
        private System.Windows.Forms.ComboBox cmbAtivoFiltro;
        private System.Windows.Forms.Button btnPesquisar;
        private System.Windows.Forms.Button btnLimpar;
        private System.Windows.Forms.DataGridView dgvUsuarios;
        private System.Windows.Forms.Panel pnlPaginacao;
        private System.Windows.Forms.Button btnAnterior;
        private System.Windows.Forms.Label lblPagina;
        private System.Windows.Forms.Button btnProxima;
        private System.Windows.Forms.Panel pnlDetalhe;
        private System.Windows.Forms.GroupBox grpDetalhe;
        private System.Windows.Forms.Label lblNome;
        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.Label lblLogin;
        private System.Windows.Forms.TextBox txtLogin;
        private System.Windows.Forms.Label lblSenha;
        private System.Windows.Forms.TextBox txtSenha;
        private System.Windows.Forms.CheckBox chkAdmin;
        private System.Windows.Forms.CheckBox chkAtivo;
        private System.Windows.Forms.Button btnSalvar;
        private System.Windows.Forms.Button btnCancelarDetalhe;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNome;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLogin;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAdmin;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAtivo;
    }
}

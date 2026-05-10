using System;
using System.Windows.Forms;
using torinOS.Infra;

namespace torinOS.Forms
{
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            tsslUsuario.Text = $"Usuário: {SessionContext.NomeUsuario}";
        }

        private void TsmiClientes_Click(object sender, EventArgs e) =>
            AbrirFormulario<FrmClientes>();

        private void TsmiServicos_Click(object sender, EventArgs e) =>
            AbrirFormulario<FrmServicos>();

        private void TsmiUsuarios_Click(object sender, EventArgs e) =>
            AbrirFormulario<FrmUsuarios>();

        private void TsmiOrdensServico_Click(object sender, EventArgs e) =>
            AbrirFormulario<FrmPesquisaOS>();

        private void TsmiRelatorios_Click(object sender, EventArgs e) =>
            AbrirFormulario<FrmRelatorio>();

        private void TsmiSair_Click(object sender, EventArgs e)
        {
            SessionContext.Logout();
            Logger.Info("Logout");
            Application.Exit();
        }

        private void AbrirFormulario<T>() where T : Form, new()
        {
            foreach (Form f in Application.OpenForms)
            {
                if (f is T)
                {
                    f.BringToFront();
                    f.Focus();
                    return;
                }
            }
            new T().Show();
        }

        private void FrmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            TsmiSair_Click(null, null);
        }
    }
}

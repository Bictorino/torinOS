using System;
using System.Windows.Forms;
using torinOS.Exceptions;
using torinOS.Infra;
using torinOS.Services;

namespace torinOS.Forms
{
    public partial class FrmLogin : Form
    {
        private readonly UsuarioService _usuarioService = new UsuarioService();
        private readonly ErrorProvider _errorProvider;

        public FrmLogin()
        {
            InitializeComponent();
            _errorProvider = new ErrorProvider { BlinkStyle = ErrorBlinkStyle.NeverBlink };
        }

        private bool ValidarCampos()
        {
            _errorProvider.Clear();
            var ok = true;
            if (string.IsNullOrWhiteSpace(txtLogin.Text))
            { _errorProvider.SetError(txtLogin, "Informe o login."); ok = false; }
            if (string.IsNullOrWhiteSpace(txtSenha.Text))
            { _errorProvider.SetError(txtSenha, "Informe a senha."); ok = false; }
            return ok;
        }

        private async void BtnEntrar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;
            btnEntrar.Enabled = false;
            try
            {
                var usuario = await _usuarioService.AutenticarAsync(
                    txtLogin.Text.Trim(), txtSenha.Text);

                SessionContext.Login(usuario);
                Logger.Info($"Login: {usuario.Login}");

                var frmMain = new FrmMain();
                frmMain.Show();
                Hide();
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message, "Autenticação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSenha.Clear();
                txtLogin.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao conectar ao banco de dados. Verifique a string de conexão.",
                    "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Logger.Error("Erro no login", ex);
            }
            finally
            {
                btnEntrar.Enabled = true;
            }
        }

        private void BtnCancelar_Click(object sender, EventArgs e) => Application.Exit();

        private void TxtSenha_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) BtnEntrar_Click(sender, e);
        }

        private void FrmLogin_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (!SessionContext.IsLoggedIn)
                Application.Exit();
        }
    }
}

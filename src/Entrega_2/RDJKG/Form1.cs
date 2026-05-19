namespace RDJKG
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {

        }

        private void btnCriarConta_Click(object sender, EventArgs e)
        {
            frmCadastro cadastro = new frmCadastro();
            cadastro.Show();

            this.Hide();
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
        // Verifica se os campos possuem apenas números
    if (txtCNPJ.Text.All(char.IsDigit) &&
        txtSenha.Text.All(char.IsDigit) &&
        txtCNPJ.Text != "" &&
        txtSenha.Text != "")
            {
                FrmPacotes telaPacotes = new FrmPacotes();
                telaPacotes.Show();

                this.Hide();
            }
            else
            {
                MessageBox.Show(
                    "Usuário e senha devem conter apenas números!",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}

using View.FormControllers;

namespace View
{
    public partial class FrmLogin : Form
    {
        LoginController loginController;
        public string Username => txtUsername.Text;
        public string Password => txtPassword.Text;
        public FrmLogin()
        {
            InitializeComponent();
            loginController = new LoginController();
            txtUsername.Text = "tamtam";
            txtPassword.Text = "pass123";
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            loginController.Login(this);
        }
    }
}

using System.Windows.Forms;

namespace GuiForm.Modules.Login
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();

        }
        private void startLogin(object? sender, EventArgs args)
        {
            string username = txtUser.Text;
            string password = txtPass.Text;
            bool isValidAccount = username == "Merian" && password == "Gwapa";

            if (isValidAccount)
            {
                MessageBox.Show("WELCOME!");
            }
            else
            {
                MessageBox.Show("You are not who you think you are.");
            }
        }
        private void ShowPass(object? sender, EventArgs args)
        {
            bool isChecked = chkShowPass.Checked;
            txtPass.PasswordChar = isChecked ? '\0' : '*';
        }

    }
}
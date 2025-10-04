using System.Windows.Forms;

namespace GuiForm.Modules.Login
{
    partial class LoginForm
    {
        private TextBox txtUser;
        private TextBox txtPass;
        private Button btnLogin;
        private Label  lblUser;    
        private Label  lblPass;
        private CheckBox chkShowPass;

        private void InitializeComponent()
        {
            //Drawing canvas
            txtUser = new TextBox();
            txtPass = new TextBox();
            lblUser = new Label();
            lblPass = new Label();
            btnLogin = new Button();
            chkShowPass = new CheckBox();

            

            // label user
            lblUser.Text = "Username";
            lblUser.Location = new Point(20, 20);
       

            //txt user
            txtUser.Location = new Point(20,44);
            txtUser.Size= new Size(240, 20);
             

            // password
            lblPass.Text = "Password";
            lblPass.Location = new Point(20,70);

            // text pass
            txtPass.Location = new Point(20,94);
            txtPass.PasswordChar = '*';
            txtPass.Size= new Size(240, 20);
           // show pass
            chkShowPass.Location = new Point(270, 97);
            chkShowPass.Size = new Size(20, 20);
            chkShowPass.CheckedChanged += ShowPass;


            //buttton
            btnLogin.Text = "Login";
            btnLogin.Location = new Point(100, 125);
            btnLogin.Size = new Size(90, 30);
            // event
            btnLogin.Click += startLogin;
            
            this.ClientSize = new Size(300, 160);
            this.Text = "Login Form";
            this.Controls.Add(lblUser);
            this.Controls.Add(txtUser);
            this.Controls.Add(lblPass);
            this.Controls.Add(txtPass);
            this.Controls.Add(btnLogin);
            this.Controls.Add(chkShowPass);

        }



    }

}
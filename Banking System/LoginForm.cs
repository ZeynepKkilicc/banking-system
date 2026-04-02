using System;
using System.Drawing;
using System.Windows.Forms;

namespace BankingSystem
{
    public partial class LoginForm : Form
    {
        private Bank bank;

        public LoginForm()
        {
            bank = new Bank();
            InitializeComponent();
            BuildUI();
        }

        private void BuildUI()
        {
            this.Text = "Banking System – Login";
            this.Size = new Size(420, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(240, 244, 248);

            Panel headerPanel = new Panel();
            headerPanel.BackColor = Color.FromArgb(26, 86, 219);
            headerPanel.Size = new Size(420, 100);
            headerPanel.Location = new Point(0, 0);
            this.Controls.Add(headerPanel);

            Label lblBank = new Label();
            lblBank.Text = "BANKING SYSTEM";
            lblBank.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblBank.ForeColor = Color.White;
            lblBank.AutoSize = true;
            lblBank.Location = new Point(75, 20);
            headerPanel.Controls.Add(lblBank);

            Label lblSub = new Label();
            lblSub.Text = "Secure Banking Platform";
            lblSub.Font = new Font("Segoe UI", 9);
            lblSub.ForeColor = Color.FromArgb(180, 210, 255);
            lblSub.AutoSize = true;
            lblSub.Location = new Point(120, 65);
            headerPanel.Controls.Add(lblSub);

            Label lblTitle = new Label();
            lblTitle.Text = "Sign in to your account";
            lblTitle.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(30, 30, 80);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(95, 125);
            this.Controls.Add(lblTitle);

            Label lblEmail = new Label();
            lblEmail.Text = "Email Address";
            lblEmail.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblEmail.ForeColor = Color.FromArgb(80, 80, 120);
            lblEmail.Location = new Point(40, 175);
            lblEmail.AutoSize = true;
            this.Controls.Add(lblEmail);

            TextBox txtEmail = new TextBox();
            txtEmail.Name = "txtEmail";
            txtEmail.Font = new Font("Segoe UI", 11);
            txtEmail.Size = new Size(330, 35);
            txtEmail.Location = new Point(40, 195);
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Text = "john@mail.com";
            this.Controls.Add(txtEmail);

            Label lblPass = new Label();
            lblPass.Text = "Password";
            lblPass.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblPass.ForeColor = Color.FromArgb(80, 80, 120);
            lblPass.Location = new Point(40, 245);
            lblPass.AutoSize = true;
            this.Controls.Add(lblPass);

            TextBox txtPassword = new TextBox();
            txtPassword.Name = "txtPassword";
            txtPassword.Font = new Font("Segoe UI", 11);
            txtPassword.Size = new Size(330, 35);
            txtPassword.Location = new Point(40, 265);
            txtPassword.PasswordChar = '●';
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Text = "1234";
            this.Controls.Add(txtPassword);

            Label lblError = new Label();
            lblError.Name = "lblError";
            lblError.Font = new Font("Segoe UI", 9);
            lblError.ForeColor = Color.Red;
            lblError.Location = new Point(40, 310);
            lblError.Size = new Size(330, 20);
            this.Controls.Add(lblError);

            Button btnLogin = new Button();
            btnLogin.Text = "SIGN IN";
            btnLogin.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnLogin.Size = new Size(330, 45);
            btnLogin.Location = new Point(40, 335);
            btnLogin.BackColor = Color.FromArgb(26, 86, 219);
            btnLogin.ForeColor = Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.Click += (s, e) => DoLogin(txtEmail.Text, txtPassword.Text, lblError);
            this.Controls.Add(btnLogin);

            Button btnRegister = new Button();
            btnRegister.Text = "Don't have an account? Register";
            btnRegister.Font = new Font("Segoe UI", 9);
            btnRegister.Size = new Size(330, 35);
            btnRegister.Location = new Point(40, 390);
            btnRegister.BackColor = Color.Transparent;
            btnRegister.ForeColor = Color.FromArgb(26, 86, 219);
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.Cursor = Cursors.Hand;
            btnRegister.Click += (s, e) => new RegisterForm(bank).ShowDialog();
            this.Controls.Add(btnRegister);

            this.AcceptButton = btnLogin;
        }

        private void DoLogin(string email, string password, Label lblError)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            { lblError.Text = "Email and password cannot be empty!"; return; }

            if (bank.Login(email, password))
            {
                DashboardForm dashboard = new DashboardForm(bank);
                dashboard.Show();
                this.Hide();
                dashboard.FormClosed += (s, e) =>
                {
                    bank.Logout();
                    (this.Controls["txtEmail"] as TextBox).Text = "";
                    (this.Controls["txtPassword"] as TextBox).Text = "";
                    this.Show();
                };
            }
            else
            {
                lblError.Text = "Invalid email or password!";
            }
        }

        private void InitializeComponent() { this.SuspendLayout(); this.ResumeLayout(false); }
    }
}
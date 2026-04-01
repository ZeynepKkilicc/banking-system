using System;
using System.Drawing;
using System.Windows.Forms;

namespace BankingSystem
{
    public partial class LoginForm : Form
    {
        // Bank nesnesini tüm formlara aktaracağız
        private Bank bank;

        public LoginForm()
        {
            bank = new Bank(); // Tek bank nesnesi burada oluşuyor
            InitializeComponent();
            BuildUI();
        }

        // ─── ARAYÜZ TASARIMI (KOD İLE) ────────────────────────────────
        private void BuildUI()
        {
            // FORM AYARLARI
            this.Text = "🏦 Banking System – Giriş";
            this.Size = new Size(420, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(240, 244, 248);

            // ── BAŞLIK PANELİ ──────────────────────────────────────────
            Panel headerPanel = new Panel();
            headerPanel.BackColor = Color.FromArgb(26, 86, 219);
            headerPanel.Size = new Size(420, 100);
            headerPanel.Location = new Point(0, 0);
            this.Controls.Add(headerPanel);

            Label lblBank = new Label();
            lblBank.Text = "🏦 BANKING SYSTEM";
            lblBank.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblBank.ForeColor = Color.White;
            lblBank.AutoSize = true;
            lblBank.Location = new Point(70, 20);
            headerPanel.Controls.Add(lblBank);

            Label lblSub = new Label();
            lblSub.Text = "Güvenli Bankacılık Platformu";
            lblSub.Font = new Font("Segoe UI", 9);
            lblSub.ForeColor = Color.FromArgb(180, 210, 255);
            lblSub.AutoSize = true;
            lblSub.Location = new Point(105, 65);
            headerPanel.Controls.Add(lblSub);

            // ── GİRİŞ FORMU ────────────────────────────────────────────
            Label lblTitle = new Label();
            lblTitle.Text = "Hesabınıza Giriş Yapın";
            lblTitle.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(30, 30, 80);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(95, 125);
            this.Controls.Add(lblTitle);

            // E-posta
            Label lblEmail = new Label();
            lblEmail.Text = "E-posta Adresi";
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
            txtEmail.Text = "ali@mail.com"; // Test için
            this.Controls.Add(txtEmail);

            // Şifre
            Label lblPass = new Label();
            lblPass.Text = "Şifre";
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
            txtPassword.Text = "1234"; // Test için
            this.Controls.Add(txtPassword);

            // Hata etiketi
            Label lblError = new Label();
            lblError.Name = "lblError";
            lblError.Font = new Font("Segoe UI", 9);
            lblError.ForeColor = Color.Red;
            lblError.Location = new Point(40, 310);
            lblError.Size = new Size(330, 20);
            lblError.Text = "";
            this.Controls.Add(lblError);

            // GİRİŞ BUTONU
            Button btnLogin = new Button();
            btnLogin.Text = "GİRİŞ YAP";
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

            // KAYIT BUTONU
            Button btnRegister = new Button();
            btnRegister.Text = "Hesabınız yok mu? Kayıt Ol";
            btnRegister.Font = new Font("Segoe UI", 9);
            btnRegister.Size = new Size(330, 35);
            btnRegister.Location = new Point(40, 390);
            btnRegister.BackColor = Color.Transparent;
            btnRegister.ForeColor = Color.FromArgb(26, 86, 219);
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.Cursor = Cursors.Hand;
            btnRegister.Click += (s, e) => OpenRegister();
            this.Controls.Add(btnRegister);

            // ENTER tuşu ile giriş
            this.AcceptButton = btnLogin;
        }

        // ─── GİRİŞ MANTIĞI ────────────────────────────────────────────
        private void DoLogin(string email, string password, Label lblError)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                lblError.Text = "⚠ E-posta ve şifre boş olamaz!";
                return;
            }

            if (bank.Login(email, password))
            {
                // Başarılı giriş → Dashboard'u aç
                DashboardForm dashboard = new DashboardForm(bank);
                dashboard.Show();
                this.Hide(); // Login ekranını gizle (kapat değil)

                // Dashboard kapanınca login ekranını tekrar göster
                dashboard.FormClosed += (s, e) =>
                {
                    bank.Logout();
                    var emailBox = this.Controls["txtEmail"] as TextBox;
                    var passBox = this.Controls["txtPassword"] as TextBox;
                    if (emailBox != null) emailBox.Text = "";
                    if (passBox != null) passBox.Text = "";
                    this.Show();
                };
            }
            else
            {
                lblError.Text = "⚠ E-posta veya şifre hatalı!";
            }
        }

        private void OpenRegister()
        {
            RegisterForm reg = new RegisterForm(bank);
            reg.ShowDialog();
        }

        // InitializeComponent boş bırakılabilir — her şey BuildUI'da
        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ResumeLayout(false);
        }
    }
}

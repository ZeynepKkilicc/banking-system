using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace BankingSystem
{
    public partial class DashboardForm : Form
    {
        private Bank bank;

        public DashboardForm(Bank bank)
        {
            this.bank = bank;
            InitializeComponent();
            BuildUI();
        }

        private void BuildUI()
        {
            this.Controls.Clear();
            this.Text = $"🏦 Banking System – Hoş geldin, {bank.LoggedInCustomer.FullName}";
            this.Size = new Size(800, 580);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 244, 248);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            Panel header = new Panel();
            header.BackColor = Color.FromArgb(26, 86, 219);
            header.Size = new Size(800, 75);
            header.Location = new Point(0, 0);
            this.Controls.Add(header);

            Label lblTitle = new Label();
            lblTitle.Text = "🏦 BANKING SYSTEM";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(20, 22);
            header.Controls.Add(lblTitle);

            Label lblUser = new Label();
            lblUser.Text = $"👤 {bank.LoggedInCustomer.FullName}";
            lblUser.Font = new Font("Segoe UI", 10);
            lblUser.ForeColor = Color.FromArgb(180, 210, 255);
            lblUser.AutoSize = true;
            lblUser.Location = new Point(540, 10);
            header.Controls.Add(lblUser);

            Button btnLogout = new Button();
            btnLogout.Text = "Çıkış";
            btnLogout.Font = new Font("Segoe UI", 9);
            btnLogout.Size = new Size(80, 30);
            btnLogout.Location = new Point(690, 22);
            btnLogout.BackColor = Color.FromArgb(220, 53, 69);
            btnLogout.ForeColor = Color.White;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.Click += (s, e) => this.Close();
            header.Controls.Add(btnLogout);

            var accounts = bank.GetAccountsByCustomer(bank.LoggedInCustomer.CustomerID);
            decimal totalBalance = accounts.Sum(a => a.Balance);

            Panel balanceCard = new Panel();
            balanceCard.BackColor = Color.FromArgb(26, 86, 219);
            balanceCard.Size = new Size(740, 90);
            balanceCard.Location = new Point(30, 95);
            this.Controls.Add(balanceCard);

            Label lblBalTitle = new Label();
            lblBalTitle.Text = "Toplam Bakiye";
            lblBalTitle.Font = new Font("Segoe UI", 10);
            lblBalTitle.ForeColor = Color.FromArgb(180, 210, 255);
            lblBalTitle.AutoSize = true;
            lblBalTitle.Location = new Point(20, 12);
            balanceCard.Controls.Add(lblBalTitle);

            Label lblBalance = new Label();
            lblBalance.Text = $"₺ {totalBalance:N2}";
            lblBalance.Font = new Font("Segoe UI", 26, FontStyle.Bold);
            lblBalance.ForeColor = Color.White;
            lblBalance.AutoSize = true;
            lblBalance.Location = new Point(20, 35);
            balanceCard.Controls.Add(lblBalance);

            Label lblAccCount = new Label();
            lblAccCount.Text = $"📂 {accounts.Count} Hesap";
            lblAccCount.Font = new Font("Segoe UI", 10);
            lblAccCount.ForeColor = Color.FromArgb(200, 220, 255);
            lblAccCount.AutoSize = true;
            lblAccCount.Location = new Point(600, 35);
            balanceCard.Controls.Add(lblAccCount);

            Label lblMenu = new Label();
            lblMenu.Text = "İşlemler";
            lblMenu.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblMenu.ForeColor = Color.FromArgb(30, 30, 80);
            lblMenu.AutoSize = true;
            lblMenu.Location = new Point(30, 205);
            this.Controls.Add(lblMenu);

            string[] icons  = { "🏦", "➕", "💰", "💸", "🔄", "📋" };
            string[] titles = { "Hesaplarım", "Hesap Aç", "Para Yatır", "Para Çek", "Transfer", "İşlem Geçmişi" };
            Color[]  colors = {
                Color.FromArgb(26, 86, 219),
                Color.FromArgb(5, 150, 105),
                Color.FromArgb(217, 119, 6),
                Color.FromArgb(220, 53, 69),
                Color.FromArgb(124, 58, 237),
                Color.FromArgb(37, 99, 235)
            };
            Action[] actions = {
                () => OpenForm(new AccountListForm(bank)),
                () => OpenForm(new OpenAccountForm(bank)),
                () => OpenForm(new DepositForm(bank)),
                () => OpenForm(new WithdrawForm(bank)),
                () => OpenForm(new TransferForm(bank)),
                () => OpenForm(new TransactionHistoryForm(bank))
            };

            for (int i = 0; i < icons.Length; i++)
            {
                Panel card = CreateMenuCard(icons[i], titles[i], colors[i], actions[i]);
                card.Location = new Point(30 + (i % 3) * 250, 235 + (i / 3) * 130);
                this.Controls.Add(card);
            }
        }

        private Panel CreateMenuCard(string icon, string title, Color color, Action onClick)
        {
            Panel card = new Panel();
            card.Size = new Size(225, 105);
            card.BackColor = Color.White;
            card.Cursor = Cursors.Hand;

            Panel accent = new Panel();
            accent.BackColor = color;
            accent.Size = new Size(6, 105);
            accent.Location = new Point(0, 0);
            card.Controls.Add(accent);

            Label lblIcon = new Label();
            lblIcon.Text = icon;
            lblIcon.Font = new Font("Segoe UI", 22);
            lblIcon.AutoSize = true;
            lblIcon.Location = new Point(20, 18);
            card.Controls.Add(lblIcon);

            Label lblTitle = new Label();
            lblTitle.Text = title;
            lblTitle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(30, 30, 80);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(20, 65);
            card.Controls.Add(lblTitle);

            card.MouseEnter += (s, e) => card.BackColor = Color.FromArgb(245, 247, 255);
            card.MouseLeave += (s, e) => card.BackColor = Color.White;
            card.Click += (s, e) => onClick();
            foreach (Control c in card.Controls)
            {
                c.MouseEnter += (s, e) => card.BackColor = Color.FromArgb(245, 247, 255);
                c.MouseLeave += (s, e) => card.BackColor = Color.White;
                c.Click += (s, e) => onClick();
            }
            return card;
        }

        private void OpenForm(Form form)
        {
            form.ShowDialog(this);
            BuildUI(); // Bakiyeyi yenile
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ResumeLayout(false);
        }
    }
}

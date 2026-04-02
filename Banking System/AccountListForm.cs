using System;
using System.Drawing;
using System.Windows.Forms;

namespace BankingSystem
{
    public partial class AccountListForm : Form
    {
        private Bank bank;

        public AccountListForm(Bank bank)
        {
            this.bank = bank;
            InitializeComponent();
            BuildUI();
        }

        private void BuildUI()
        {
            this.Text = "🏦 Hesaplarım";
            this.Size = new Size(650, 480);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(240, 244, 248);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Header
            Panel header = new Panel();
            header.BackColor = Color.FromArgb(26, 86, 219);
            header.Size = new Size(650, 60);
            header.Location = new Point(0, 0);
            this.Controls.Add(header);

            Label lblH = new Label();
            lblH.Text = "🏦 Hesaplarım";
            lblH.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblH.ForeColor = Color.White;
            lblH.AutoSize = true;
            lblH.Location = new Point(20, 15);
            header.Controls.Add(lblH);

            // DataGridView
            DataGridView grid = new DataGridView();
            grid.Name = "grid";
            grid.Size = new Size(600, 310);
            grid.Location = new Point(25, 80);
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.RowHeadersVisible = false;
            grid.Font = new Font("Segoe UI", 10);
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(26, 86, 219);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            grid.EnableHeadersVisualStyles = false;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 247, 255);
            this.Controls.Add(grid);

            grid.Columns.Add("No", "Hesap No");
            grid.Columns.Add("Tur", "Tür");
            grid.Columns.Add("Bakiye", "Bakiye");
            grid.Columns.Add("Tarih", "Açılış Tarihi");
            grid.Columns["No"].Width = 130;
            grid.Columns["Tur"].Width = 100;
            grid.Columns["Bakiye"].Width = 150;
            grid.Columns["Tarih"].Width = 180;

            var accounts = bank.GetAccountsByCustomer(bank.LoggedInCustomer.CustomerID);
            foreach (var acc in accounts)
            {
                grid.Rows.Add(
                    acc.AccountNumber,
                    acc.Type == AccountType.Checking ? "Vadesiz" : "Tasarruf",
                    $"₺ {acc.Balance:N2}",
                    acc.OpenedDate.ToString("dd.MM.yyyy HH:mm")
                );
            }

            Label lblInfo = new Label();
            lblInfo.Text = $"Toplam {accounts.Count} hesap bulundu.";
            lblInfo.Font = new Font("Segoe UI", 9);
            lblInfo.ForeColor = Color.Gray;
            lblInfo.AutoSize = true;
            lblInfo.Location = new Point(25, 400);
            this.Controls.Add(lblInfo);

            Button btnClose = new Button();
            btnClose.Text = "Kapat";
            btnClose.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnClose.Size = new Size(120, 38);
            btnClose.Location = new Point(505, 393);
            btnClose.BackColor = Color.FromArgb(26, 86, 219);
            btnClose.ForeColor = Color.White;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Cursor = Cursors.Hand;
            btnClose.Click += (s, e) => this.Close();
            this.Controls.Add(btnClose);
        }

        private void InitializeComponent() { this.SuspendLayout(); this.ResumeLayout(false); }
    }
}

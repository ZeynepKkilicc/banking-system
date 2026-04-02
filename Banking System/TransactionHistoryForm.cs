using System;
using System.Drawing;
using System.Windows.Forms;

namespace BankingSystem
{
    public partial class TransactionHistoryForm : Form
    {
        private Bank bank;

        public TransactionHistoryForm(Bank bank)
        {
            this.bank = bank;
            InitializeComponent();
            BuildUI();
        }

        private void BuildUI()
        {
            this.Text = "📋 İşlem Geçmişi";
            this.Size = new Size(720, 520);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(240, 244, 248);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            Panel header = new Panel();
            header.BackColor = Color.FromArgb(37, 99, 235);
            header.Size = new Size(720, 60);
            header.Location = new Point(0, 0);
            this.Controls.Add(header);

            Label lblH = new Label();
            lblH.Text = "📋 İşlem Geçmişi";
            lblH.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblH.ForeColor = Color.White;
            lblH.AutoSize = true;
            lblH.Location = new Point(20, 15);
            header.Controls.Add(lblH);

            // Hesap filtresi
            Label lblHesap = new Label();
            lblHesap.Text = "Hesap:";
            lblHesap.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblHesap.ForeColor = Color.FromArgb(60, 60, 100);
            lblHesap.AutoSize = true;
            lblHesap.Location = new Point(25, 78);
            this.Controls.Add(lblHesap);

            ComboBox cmbHesap = new ComboBox();
            cmbHesap.Font = new Font("Segoe UI", 10);
            cmbHesap.Size = new Size(300, 32);
            cmbHesap.Location = new Point(80, 75);
            cmbHesap.DropDownStyle = ComboBoxStyle.DropDownList;
            var accounts = bank.GetAccountsByCustomer(bank.LoggedInCustomer.CustomerID);
            cmbHesap.Items.Add("Tüm Hesaplar");
            foreach (var acc in accounts)
                cmbHesap.Items.Add(acc.AccountNumber);
            cmbHesap.SelectedIndex = 0;
            this.Controls.Add(cmbHesap);

            // Grid
            DataGridView grid = new DataGridView();
            grid.Name = "grid";
            grid.Size = new Size(670, 340);
            grid.Location = new Point(25, 120);
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.RowHeadersVisible = false;
            grid.Font = new Font("Segoe UI", 9);
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(37, 99, 235);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            grid.EnableHeadersVisualStyles = false;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 247, 255);
            this.Controls.Add(grid);

            grid.Columns.Add("Tarih", "Tarih");
            grid.Columns.Add("Tur", "İşlem Türü");
            grid.Columns.Add("Tutar", "Tutar");
            grid.Columns.Add("Bakiye", "Sonraki Bakiye");
            grid.Columns.Add("Aciklama", "Açıklama");
            grid.Columns["Tarih"].Width = 130;
            grid.Columns["Tur"].Width = 110;
            grid.Columns["Tutar"].Width = 100;
            grid.Columns["Bakiye"].Width = 120;
            grid.Columns["Aciklama"].Width = 200;

            // Verileri yükle
            Action loadData = () =>
            {
                grid.Rows.Clear();
                System.Collections.Generic.List<Transaction> txns;
                if (cmbHesap.SelectedIndex == 0)
                    txns = bank.GetAllTransactions();
                else
                    txns = bank.GetTransactionsByAccount(accounts[cmbHesap.SelectedIndex - 1].AccountID);

                foreach (var t in txns)
                {
                    int rowIdx = grid.Rows.Add(
                        t.Date.ToString("dd.MM.yyyy HH:mm"),
                        t.TypeText,
                        $"₺ {t.Amount:N2}",
                        $"₺ {t.BalanceAfter:N2}",
                        t.Description
                    );
                    // Renk kodlaması
                    if (t.Type == TransactionType.Deposit)
                        grid.Rows[rowIdx].DefaultCellStyle.ForeColor = Color.FromArgb(5, 150, 105);
                    else if (t.Type == TransactionType.Withdrawal)
                        grid.Rows[rowIdx].DefaultCellStyle.ForeColor = Color.FromArgb(220, 53, 69);
                    else
                        grid.Rows[rowIdx].DefaultCellStyle.ForeColor = Color.FromArgb(124, 58, 237);
                }
            };

            loadData();
            cmbHesap.SelectedIndexChanged += (s, e) => loadData();

            Label lblCount = new Label();
            lblCount.Font = new Font("Segoe UI", 9);
            lblCount.ForeColor = Color.Gray;
            lblCount.AutoSize = true;
            lblCount.Location = new Point(25, 472);
            lblCount.Text = $"Toplam {grid.Rows.Count} işlem";
            this.Controls.Add(lblCount);

            Button btnKapat = new Button();
            btnKapat.Text = "Kapat";
            btnKapat.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnKapat.Size = new Size(120, 38);
            btnKapat.Location = new Point(575, 465);
            btnKapat.BackColor = Color.FromArgb(37, 99, 235);
            btnKapat.ForeColor = Color.White;
            btnKapat.FlatStyle = FlatStyle.Flat;
            btnKapat.FlatAppearance.BorderSize = 0;
            btnKapat.Cursor = Cursors.Hand;
            btnKapat.Click += (s, e) => this.Close();
            this.Controls.Add(btnKapat);
        }

        private void InitializeComponent() { this.SuspendLayout(); this.ResumeLayout(false); }
    }
}

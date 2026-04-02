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
            this.Text = "Transaction History";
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
            lblH.Text = "Transaction History";
            lblH.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblH.ForeColor = Color.White;
            lblH.AutoSize = true;
            lblH.Location = new Point(20, 15);
            header.Controls.Add(lblH);

            Label lblAcc = new Label();
            lblAcc.Text = "Account:";
            lblAcc.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblAcc.ForeColor = Color.FromArgb(60, 60, 100);
            lblAcc.AutoSize = true;
            lblAcc.Location = new Point(25, 78);
            this.Controls.Add(lblAcc);

            ComboBox cmbAcc = new ComboBox();
            cmbAcc.Font = new Font("Segoe UI", 10);
            cmbAcc.Size = new Size(300, 32);
            cmbAcc.Location = new Point(90, 75);
            cmbAcc.DropDownStyle = ComboBoxStyle.DropDownList;
            var accounts = bank.GetAccountsByCustomer(bank.LoggedInCustomer.CustomerID);
            cmbAcc.Items.Add("All Accounts");
            foreach (var acc in accounts)
                cmbAcc.Items.Add(acc.AccountNumber);
            cmbAcc.SelectedIndex = 0;
            this.Controls.Add(cmbAcc);

            DataGridView grid = new DataGridView();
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

            grid.Columns.Add("Date", "Date");
            grid.Columns.Add("Type", "Type");
            grid.Columns.Add("Amount", "Amount");
            grid.Columns.Add("Balance", "Balance After");
            grid.Columns.Add("Desc", "Description");
            grid.Columns["Date"].Width = 130;
            grid.Columns["Type"].Width = 100;
            grid.Columns["Amount"].Width = 100;
            grid.Columns["Balance"].Width = 110;
            grid.Columns["Desc"].Width = 210;

            Action loadData = () =>
            {
                grid.Rows.Clear();
                System.Collections.Generic.List<Transaction> txns;
                if (cmbAcc.SelectedIndex == 0)
                    txns = bank.GetAllTransactions();
                else
                    txns = bank.GetTransactionsByAccount(accounts[cmbAcc.SelectedIndex - 1].AccountID);

                foreach (var t in txns)
                {
                    int idx = grid.Rows.Add(
                        t.Date.ToString("MM/dd/yyyy HH:mm"),
                        t.TypeText,
                        $"$ {t.Amount:N2}",
                        $"$ {t.BalanceAfter:N2}",
                        t.Description
                    );
                    if (t.Type == TransactionType.Deposit)
                        grid.Rows[idx].DefaultCellStyle.ForeColor = Color.FromArgb(5, 150, 105);
                    else if (t.Type == TransactionType.Withdrawal)
                        grid.Rows[idx].DefaultCellStyle.ForeColor = Color.FromArgb(220, 53, 69);
                    else
                        grid.Rows[idx].DefaultCellStyle.ForeColor = Color.FromArgb(124, 58, 237);
                }
            };

            loadData();
            cmbAcc.SelectedIndexChanged += (s, e) => loadData();

            Button btnClose = new Button();
            btnClose.Text = "Close";
            btnClose.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnClose.Size = new Size(120, 38);
            btnClose.Location = new Point(575, 465);
            btnClose.BackColor = Color.FromArgb(37, 99, 235);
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
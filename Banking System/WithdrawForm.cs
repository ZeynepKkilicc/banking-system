using System;
using System.Drawing;
using System.Windows.Forms;

namespace BankingSystem
{
    public partial class WithdrawForm : Form
    {
        private Bank bank;

        public WithdrawForm(Bank bank)
        {
            this.bank = bank;
            InitializeComponent();
            BuildUI();
        }

        private void BuildUI()
        {
            this.Text = "Withdraw";
            this.Size = new Size(440, 420);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(240, 244, 248);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            Panel header = new Panel();
            header.BackColor = Color.FromArgb(220, 53, 69);
            header.Size = new Size(440, 60);
            header.Location = new Point(0, 0);
            this.Controls.Add(header);

            Label lblH = new Label();
            lblH.Text = "Withdraw Funds";
            lblH.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblH.ForeColor = Color.White;
            lblH.AutoSize = true;
            lblH.Location = new Point(20, 15);
            header.Controls.Add(lblH);

            Label lblAcc = new Label();
            lblAcc.Text = "Select Account";
            lblAcc.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblAcc.ForeColor = Color.FromArgb(60, 60, 100);
            lblAcc.AutoSize = true;
            lblAcc.Location = new Point(40, 85);
            this.Controls.Add(lblAcc);

            ComboBox cmbAcc = new ComboBox();
            cmbAcc.Font = new Font("Segoe UI", 10);
            cmbAcc.Size = new Size(355, 35);
            cmbAcc.Location = new Point(40, 107);
            cmbAcc.DropDownStyle = ComboBoxStyle.DropDownList;
            var accounts = bank.GetAccountsByCustomer(bank.LoggedInCustomer.CustomerID);
            foreach (var acc in accounts)
                cmbAcc.Items.Add($"{acc.AccountNumber} – ${acc.Balance:N2}");
            if (cmbAcc.Items.Count > 0) cmbAcc.SelectedIndex = 0;
            this.Controls.Add(cmbAcc);

            Label lblAmount = new Label();
            lblAmount.Text = "Amount ($)";
            lblAmount.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblAmount.ForeColor = Color.FromArgb(60, 60, 100);
            lblAmount.AutoSize = true;
            lblAmount.Location = new Point(40, 157);
            this.Controls.Add(lblAmount);

            TextBox txtAmount = new TextBox();
            txtAmount.Font = new Font("Segoe UI", 11);
            txtAmount.Size = new Size(355, 35);
            txtAmount.Location = new Point(40, 179);
            txtAmount.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(txtAmount);

            Label lblDesc = new Label();
            lblDesc.Text = "Description (optional)";
            lblDesc.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblDesc.ForeColor = Color.FromArgb(60, 60, 100);
            lblDesc.AutoSize = true;
            lblDesc.Location = new Point(40, 229);
            this.Controls.Add(lblDesc);

            TextBox txtDesc = new TextBox();
            txtDesc.Font = new Font("Segoe UI", 11);
            txtDesc.Size = new Size(355, 35);
            txtDesc.Location = new Point(40, 251);
            txtDesc.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(txtDesc);

            Label lblMsg = new Label();
            lblMsg.Font = new Font("Segoe UI", 9);
            lblMsg.Location = new Point(40, 300);
            lblMsg.Size = new Size(355, 22);
            this.Controls.Add(lblMsg);

            Button btnWithdraw = new Button();
            btnWithdraw.Text = "WITHDRAW";
            btnWithdraw.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnWithdraw.Size = new Size(355, 45);
            btnWithdraw.Location = new Point(40, 330);
            btnWithdraw.BackColor = Color.FromArgb(220, 53, 69);
            btnWithdraw.ForeColor = Color.White;
            btnWithdraw.FlatStyle = FlatStyle.Flat;
            btnWithdraw.FlatAppearance.BorderSize = 0;
            btnWithdraw.Cursor = Cursors.Hand;
            btnWithdraw.Click += (s, e) =>
            {
                if (cmbAcc.SelectedIndex < 0) { lblMsg.ForeColor = Color.Red; lblMsg.Text = "Please select an account!"; return; }
                decimal amount;
                if (!decimal.TryParse(txtAmount.Text, out amount) || amount <= 0)
                { lblMsg.ForeColor = Color.Red; lblMsg.Text = "Please enter a valid amount!"; return; }
                string msg;
                if (bank.Withdraw(accounts[cmbAcc.SelectedIndex].AccountID, amount, txtDesc.Text, out msg))
                { MessageBox.Show(msg, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information); this.Close(); }
                else { lblMsg.ForeColor = Color.Red; lblMsg.Text = msg; }
            };
            this.Controls.Add(btnWithdraw);
        }

        private void InitializeComponent() { this.SuspendLayout(); this.ResumeLayout(false); }
    }
}
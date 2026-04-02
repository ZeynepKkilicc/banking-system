using System;
using System.Drawing;
using System.Windows.Forms;

namespace BankingSystem
{
    public partial class TransferForm : Form
    {
        private Bank bank;

        public TransferForm(Bank bank)
        {
            this.bank = bank;
            InitializeComponent();
            BuildUI();
        }

        private void BuildUI()
        {
            this.Text = "Transfer";
            this.Size = new Size(440, 470);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(240, 244, 248);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            Panel header = new Panel();
            header.BackColor = Color.FromArgb(124, 58, 237);
            header.Size = new Size(440, 60);
            header.Location = new Point(0, 0);
            this.Controls.Add(header);

            Label lblH = new Label();
            lblH.Text = "Transfer Funds";
            lblH.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblH.ForeColor = Color.White;
            lblH.AutoSize = true;
            lblH.Location = new Point(20, 15);
            header.Controls.Add(lblH);

            var myAccounts = bank.GetAccountsByCustomer(bank.LoggedInCustomer.CustomerID);

            Label lblFrom = new Label();
            lblFrom.Text = "From Account";
            lblFrom.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblFrom.ForeColor = Color.FromArgb(60, 60, 100);
            lblFrom.AutoSize = true;
            lblFrom.Location = new Point(40, 82);
            this.Controls.Add(lblFrom);

            ComboBox cmbFrom = new ComboBox();
            cmbFrom.Font = new Font("Segoe UI", 10);
            cmbFrom.Size = new Size(355, 35);
            cmbFrom.Location = new Point(40, 104);
            cmbFrom.DropDownStyle = ComboBoxStyle.DropDownList;
            foreach (var acc in myAccounts)
                cmbFrom.Items.Add($"{acc.AccountNumber} – ${acc.Balance:N2}");
            if (cmbFrom.Items.Count > 0) cmbFrom.SelectedIndex = 0;
            this.Controls.Add(cmbFrom);

            Label lblTo = new Label();
            lblTo.Text = "To Account Number (e.g. ACC-10001)";
            lblTo.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblTo.ForeColor = Color.FromArgb(60, 60, 100);
            lblTo.AutoSize = true;
            lblTo.Location = new Point(40, 154);
            this.Controls.Add(lblTo);

            TextBox txtTo = new TextBox();
            txtTo.Font = new Font("Segoe UI", 11);
            txtTo.Size = new Size(355, 35);
            txtTo.Location = new Point(40, 176);
            txtTo.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(txtTo);

            Label lblAmount = new Label();
            lblAmount.Text = "Amount ($)";
            lblAmount.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblAmount.ForeColor = Color.FromArgb(60, 60, 100);
            lblAmount.AutoSize = true;
            lblAmount.Location = new Point(40, 226);
            this.Controls.Add(lblAmount);

            TextBox txtAmount = new TextBox();
            txtAmount.Font = new Font("Segoe UI", 11);
            txtAmount.Size = new Size(355, 35);
            txtAmount.Location = new Point(40, 248);
            txtAmount.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(txtAmount);

            Label lblDesc = new Label();
            lblDesc.Text = "Description (optional)";
            lblDesc.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblDesc.ForeColor = Color.FromArgb(60, 60, 100);
            lblDesc.AutoSize = true;
            lblDesc.Location = new Point(40, 298);
            this.Controls.Add(lblDesc);

            TextBox txtDesc = new TextBox();
            txtDesc.Font = new Font("Segoe UI", 11);
            txtDesc.Size = new Size(355, 35);
            txtDesc.Location = new Point(40, 320);
            txtDesc.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(txtDesc);

            Label lblMsg = new Label();
            lblMsg.Font = new Font("Segoe UI", 9);
            lblMsg.Location = new Point(40, 365);
            lblMsg.Size = new Size(355, 22);
            this.Controls.Add(lblMsg);

            Button btnTransfer = new Button();
            btnTransfer.Text = "TRANSFER";
            btnTransfer.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnTransfer.Size = new Size(355, 45);
            btnTransfer.Location = new Point(40, 393);
            btnTransfer.BackColor = Color.FromArgb(124, 58, 237);
            btnTransfer.ForeColor = Color.White;
            btnTransfer.FlatStyle = FlatStyle.Flat;
            btnTransfer.FlatAppearance.BorderSize = 0;
            btnTransfer.Cursor = Cursors.Hand;
            btnTransfer.Click += (s, e) =>
            {
                if (cmbFrom.SelectedIndex < 0) { lblMsg.ForeColor = Color.Red; lblMsg.Text = "Please select a source account!"; return; }
                var toAcc = bank.FindAccountByNumber(txtTo.Text.Trim());
                if (toAcc == null) { lblMsg.ForeColor = Color.Red; lblMsg.Text = "Target account not found!"; return; }
                decimal amount;
                if (!decimal.TryParse(txtAmount.Text, out amount) || amount <= 0)
                { lblMsg.ForeColor = Color.Red; lblMsg.Text = "Please enter a valid amount!"; return; }
                string msg;
                if (bank.Transfer(myAccounts[cmbFrom.SelectedIndex].AccountID, toAcc.AccountID, amount, txtDesc.Text, out msg))
                { MessageBox.Show(msg, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information); this.Close(); }
                else { lblMsg.ForeColor = Color.Red; lblMsg.Text = msg; }
            };
            this.Controls.Add(btnTransfer);
        }

        private void InitializeComponent() { this.SuspendLayout(); this.ResumeLayout(false); }
    }
}
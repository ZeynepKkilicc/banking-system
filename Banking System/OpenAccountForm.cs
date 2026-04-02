using System;
using System.Drawing;
using System.Windows.Forms;

namespace BankingSystem
{
    public partial class OpenAccountForm : Form
    {
        private Bank bank;

        public OpenAccountForm(Bank bank)
        {
            this.bank = bank;
            InitializeComponent();
            BuildUI();
        }

        private void BuildUI()
        {
            this.Text = "Open New Account";
            this.Size = new Size(440, 380);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(240, 244, 248);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            Panel header = new Panel();
            header.BackColor = Color.FromArgb(5, 150, 105);
            header.Size = new Size(440, 60);
            header.Location = new Point(0, 0);
            this.Controls.Add(header);

            Label lblH = new Label();
            lblH.Text = "Open New Account";
            lblH.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblH.ForeColor = Color.White;
            lblH.AutoSize = true;
            lblH.Location = new Point(20, 15);
            header.Controls.Add(lblH);

            Label lblType = new Label();
            lblType.Text = "Account Type";
            lblType.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblType.ForeColor = Color.FromArgb(60, 60, 100);
            lblType.AutoSize = true;
            lblType.Location = new Point(40, 90);
            this.Controls.Add(lblType);

            ComboBox cmbType = new ComboBox();
            cmbType.Font = new Font("Segoe UI", 11);
            cmbType.Size = new Size(355, 35);
            cmbType.Location = new Point(40, 112);
            cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbType.Items.Add("Checking Account");
            cmbType.Items.Add("Savings Account");
            cmbType.SelectedIndex = 0;
            this.Controls.Add(cmbType);

            Label lblBalance = new Label();
            lblBalance.Text = "Initial Deposit ($)";
            lblBalance.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblBalance.ForeColor = Color.FromArgb(60, 60, 100);
            lblBalance.AutoSize = true;
            lblBalance.Location = new Point(40, 162);
            this.Controls.Add(lblBalance);

            TextBox txtBalance = new TextBox();
            txtBalance.Font = new Font("Segoe UI", 11);
            txtBalance.Size = new Size(355, 35);
            txtBalance.Location = new Point(40, 184);
            txtBalance.BorderStyle = BorderStyle.FixedSingle;
            txtBalance.Text = "0";
            this.Controls.Add(txtBalance);

            Label lblMsg = new Label();
            lblMsg.Font = new Font("Segoe UI", 9);
            lblMsg.Location = new Point(40, 235);
            lblMsg.Size = new Size(355, 22);
            this.Controls.Add(lblMsg);

            Button btnOpen = new Button();
            btnOpen.Text = "OPEN ACCOUNT";
            btnOpen.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnOpen.Size = new Size(355, 45);
            btnOpen.Location = new Point(40, 265);
            btnOpen.BackColor = Color.FromArgb(5, 150, 105);
            btnOpen.ForeColor = Color.White;
            btnOpen.FlatStyle = FlatStyle.Flat;
            btnOpen.FlatAppearance.BorderSize = 0;
            btnOpen.Cursor = Cursors.Hand;
            btnOpen.Click += (s, e) =>
            {
                decimal amount;
                if (!decimal.TryParse(txtBalance.Text, out amount) || amount < 0)
                { lblMsg.ForeColor = Color.Red; lblMsg.Text = "Please enter a valid amount!"; return; }
                AccountType type = cmbType.SelectedIndex == 0 ? AccountType.Checking : AccountType.Savings;
                string msg;
                var acc = bank.OpenAccount(bank.LoggedInCustomer.CustomerID, type, amount, out msg);
                if (acc != null)
                { MessageBox.Show(msg, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information); this.Close(); }
                else
                { lblMsg.ForeColor = Color.Red; lblMsg.Text = msg; }
            };
            this.Controls.Add(btnOpen);
        }

        private void InitializeComponent() { this.SuspendLayout(); this.ResumeLayout(false); }
    }
}
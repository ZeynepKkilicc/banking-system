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
            this.Text = "➕ Yeni Hesap Aç";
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
            lblH.Text = "➕ Yeni Hesap Aç";
            lblH.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblH.ForeColor = Color.White;
            lblH.AutoSize = true;
            lblH.Location = new Point(20, 15);
            header.Controls.Add(lblH);

            // Hesap Türü
            Label lblTur = new Label();
            lblTur.Text = "Hesap Türü";
            lblTur.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblTur.ForeColor = Color.FromArgb(60, 60, 100);
            lblTur.AutoSize = true;
            lblTur.Location = new Point(40, 90);
            this.Controls.Add(lblTur);

            ComboBox cmbTur = new ComboBox();
            cmbTur.Name = "cmbTur";
            cmbTur.Font = new Font("Segoe UI", 11);
            cmbTur.Size = new Size(355, 35);
            cmbTur.Location = new Point(40, 112);
            cmbTur.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTur.Items.Add("Vadesiz (Checking)");
            cmbTur.Items.Add("Tasarruf (Savings)");
            cmbTur.SelectedIndex = 0;
            this.Controls.Add(cmbTur);

            // Açılış Bakiyesi
            Label lblBakiye = new Label();
            lblBakiye.Text = "Açılış Bakiyesi (₺)";
            lblBakiye.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblBakiye.ForeColor = Color.FromArgb(60, 60, 100);
            lblBakiye.AutoSize = true;
            lblBakiye.Location = new Point(40, 162);
            this.Controls.Add(lblBakiye);

            TextBox txtBakiye = new TextBox();
            txtBakiye.Name = "txtBakiye";
            txtBakiye.Font = new Font("Segoe UI", 11);
            txtBakiye.Size = new Size(355, 35);
            txtBakiye.Location = new Point(40, 184);
            txtBakiye.BorderStyle = BorderStyle.FixedSingle;
            txtBakiye.Text = "0";
            this.Controls.Add(txtBakiye);

            Label lblMsg = new Label();
            lblMsg.Name = "lblMsg";
            lblMsg.Font = new Font("Segoe UI", 9);
            lblMsg.Location = new Point(40, 235);
            lblMsg.Size = new Size(355, 22);
            this.Controls.Add(lblMsg);

            Button btnAc = new Button();
            btnAc.Text = "HESAP AÇ";
            btnAc.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnAc.Size = new Size(355, 45);
            btnAc.Location = new Point(40, 265);
            btnAc.BackColor = Color.FromArgb(5, 150, 105);
            btnAc.ForeColor = Color.White;
            btnAc.FlatStyle = FlatStyle.Flat;
            btnAc.FlatAppearance.BorderSize = 0;
            btnAc.Cursor = Cursors.Hand;
            btnAc.Click += (s, e) =>
            {
                decimal miktar = 0;
                if (!decimal.TryParse(txtBakiye.Text, out miktar) || miktar < 0)
                {
                    lblMsg.ForeColor = Color.Red;
                    lblMsg.Text = "⚠ Geçerli bir tutar girin!";
                    return;
                }
                AccountType tur = cmbTur.SelectedIndex == 0 ? AccountType.Checking : AccountType.Savings;
                string msg;
                var acc = bank.OpenAccount(bank.LoggedInCustomer.CustomerID, tur, miktar, out msg);
                if (acc != null)
                {
                    MessageBox.Show($"✅ {msg}", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    lblMsg.ForeColor = Color.Red;
                    lblMsg.Text = $"⚠ {msg}";
                }
            };
            this.Controls.Add(btnAc);
        }

        private void InitializeComponent() { this.SuspendLayout(); this.ResumeLayout(false); }
    }
}

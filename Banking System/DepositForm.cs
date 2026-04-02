using System;
using System.Drawing;
using System.Windows.Forms;

namespace BankingSystem
{
    public partial class DepositForm : Form
    {
        private Bank bank;

        public DepositForm(Bank bank)
        {
            this.bank = bank;
            InitializeComponent();
            BuildUI();
        }

        private void BuildUI()
        {
            this.Text = "💰 Para Yatır";
            this.Size = new Size(440, 420);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(240, 244, 248);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            Panel header = new Panel();
            header.BackColor = Color.FromArgb(217, 119, 6);
            header.Size = new Size(440, 60);
            header.Location = new Point(0, 0);
            this.Controls.Add(header);

            Label lblH = new Label();
            lblH.Text = "💰 Para Yatır";
            lblH.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblH.ForeColor = Color.White;
            lblH.AutoSize = true;
            lblH.Location = new Point(20, 15);
            header.Controls.Add(lblH);

            Label lblHesap = new Label();
            lblHesap.Text = "Hesap Seçin";
            lblHesap.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblHesap.ForeColor = Color.FromArgb(60, 60, 100);
            lblHesap.AutoSize = true;
            lblHesap.Location = new Point(40, 85);
            this.Controls.Add(lblHesap);

            ComboBox cmbHesap = new ComboBox();
            cmbHesap.Name = "cmbHesap";
            cmbHesap.Font = new Font("Segoe UI", 10);
            cmbHesap.Size = new Size(355, 35);
            cmbHesap.Location = new Point(40, 107);
            cmbHesap.DropDownStyle = ComboBoxStyle.DropDownList;
            var accounts = bank.GetAccountsByCustomer(bank.LoggedInCustomer.CustomerID);
            foreach (var acc in accounts)
                cmbHesap.Items.Add($"{acc.AccountNumber} – ₺{acc.Balance:N2}");
            if (cmbHesap.Items.Count > 0) cmbHesap.SelectedIndex = 0;
            this.Controls.Add(cmbHesap);

            Label lblTutar = new Label();
            lblTutar.Text = "Yatırılacak Tutar (₺)";
            lblTutar.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblTutar.ForeColor = Color.FromArgb(60, 60, 100);
            lblTutar.AutoSize = true;
            lblTutar.Location = new Point(40, 157);
            this.Controls.Add(lblTutar);

            TextBox txtTutar = new TextBox();
            txtTutar.Font = new Font("Segoe UI", 11);
            txtTutar.Size = new Size(355, 35);
            txtTutar.Location = new Point(40, 179);
            txtTutar.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(txtTutar);

            Label lblAciklama = new Label();
            lblAciklama.Text = "Açıklama (opsiyonel)";
            lblAciklama.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblAciklama.ForeColor = Color.FromArgb(60, 60, 100);
            lblAciklama.AutoSize = true;
            lblAciklama.Location = new Point(40, 229);
            this.Controls.Add(lblAciklama);

            TextBox txtAciklama = new TextBox();
            txtAciklama.Font = new Font("Segoe UI", 11);
            txtAciklama.Size = new Size(355, 35);
            txtAciklama.Location = new Point(40, 251);
            txtAciklama.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(txtAciklama);

            Label lblMsg = new Label();
            lblMsg.Font = new Font("Segoe UI", 9);
            lblMsg.Location = new Point(40, 300);
            lblMsg.Size = new Size(355, 22);
            this.Controls.Add(lblMsg);

            Button btnYatir = new Button();
            btnYatir.Text = "PARA YATIR";
            btnYatir.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnYatir.Size = new Size(355, 45);
            btnYatir.Location = new Point(40, 330);
            btnYatir.BackColor = Color.FromArgb(217, 119, 6);
            btnYatir.ForeColor = Color.White;
            btnYatir.FlatStyle = FlatStyle.Flat;
            btnYatir.FlatAppearance.BorderSize = 0;
            btnYatir.Cursor = Cursors.Hand;
            btnYatir.Click += (s, e) =>
            {
                if (cmbHesap.SelectedIndex < 0) { lblMsg.ForeColor = Color.Red; lblMsg.Text = "⚠ Hesap seçin!"; return; }
                decimal tutar;
                if (!decimal.TryParse(txtTutar.Text, out tutar) || tutar <= 0)
                {
                    lblMsg.ForeColor = Color.Red; lblMsg.Text = "⚠ Geçerli tutar girin!"; return;
                }
                string msg;
                bool ok = bank.Deposit(accounts[cmbHesap.SelectedIndex].AccountID, tutar, txtAciklama.Text, out msg);
                if (ok)
                {
                    MessageBox.Show($"✅ {msg}", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else { lblMsg.ForeColor = Color.Red; lblMsg.Text = $"⚠ {msg}"; }
            };
            this.Controls.Add(btnYatir);
        }

        private void InitializeComponent() { this.SuspendLayout(); this.ResumeLayout(false); }
    }
}

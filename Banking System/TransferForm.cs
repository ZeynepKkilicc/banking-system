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
            this.Text = "🔄 Transfer";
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
            lblH.Text = "🔄 Hesaplar Arası Transfer";
            lblH.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            lblH.ForeColor = Color.White;
            lblH.AutoSize = true;
            lblH.Location = new Point(20, 15);
            header.Controls.Add(lblH);

            var myAccounts = bank.GetAccountsByCustomer(bank.LoggedInCustomer.CustomerID);
            var allAccounts = bank.GetAllAccounts();

            // Gönderen
            Label lblFrom = new Label();
            lblFrom.Text = "Gönderen Hesap";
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
                cmbFrom.Items.Add($"{acc.AccountNumber} – ₺{acc.Balance:N2}");
            if (cmbFrom.Items.Count > 0) cmbFrom.SelectedIndex = 0;
            this.Controls.Add(cmbFrom);

            // Alıcı hesap numarası
            Label lblTo = new Label();
            lblTo.Text = "Alıcı Hesap Numarası (örn: TRK-10001)";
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

            // Tutar
            Label lblTutar = new Label();
            lblTutar.Text = "Transfer Tutarı (₺)";
            lblTutar.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblTutar.ForeColor = Color.FromArgb(60, 60, 100);
            lblTutar.AutoSize = true;
            lblTutar.Location = new Point(40, 226);
            this.Controls.Add(lblTutar);

            TextBox txtTutar = new TextBox();
            txtTutar.Font = new Font("Segoe UI", 11);
            txtTutar.Size = new Size(355, 35);
            txtTutar.Location = new Point(40, 248);
            txtTutar.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(txtTutar);

            // Açıklama
            Label lblAciklama = new Label();
            lblAciklama.Text = "Açıklama (opsiyonel)";
            lblAciklama.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblAciklama.ForeColor = Color.FromArgb(60, 60, 100);
            lblAciklama.AutoSize = true;
            lblAciklama.Location = new Point(40, 298);
            this.Controls.Add(lblAciklama);

            TextBox txtAciklama = new TextBox();
            txtAciklama.Font = new Font("Segoe UI", 11);
            txtAciklama.Size = new Size(355, 35);
            txtAciklama.Location = new Point(40, 320);
            txtAciklama.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(txtAciklama);

            Label lblMsg = new Label();
            lblMsg.Font = new Font("Segoe UI", 9);
            lblMsg.Location = new Point(40, 365);
            lblMsg.Size = new Size(355, 22);
            this.Controls.Add(lblMsg);

            Button btnTransfer = new Button();
            btnTransfer.Text = "TRANSFER YAP";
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
                if (cmbFrom.SelectedIndex < 0) { lblMsg.ForeColor = Color.Red; lblMsg.Text = "⚠ Gönderen hesap seçin!"; return; }
                var toAcc = bank.FindAccountByNumber(txtTo.Text.Trim());
                if (toAcc == null) { lblMsg.ForeColor = Color.Red; lblMsg.Text = "⚠ Alıcı hesap bulunamadı!"; return; }
                decimal tutar;
                if (!decimal.TryParse(txtTutar.Text, out tutar) || tutar <= 0)
                {
                    lblMsg.ForeColor = Color.Red; lblMsg.Text = "⚠ Geçerli tutar girin!"; return;
                }
                string msg;
                bool ok = bank.Transfer(myAccounts[cmbFrom.SelectedIndex].AccountID, toAcc.AccountID, tutar, txtAciklama.Text, out msg);
                if (ok)
                {
                    MessageBox.Show($"✅ {msg}", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else { lblMsg.ForeColor = Color.Red; lblMsg.Text = $"⚠ {msg}"; }
            };
            this.Controls.Add(btnTransfer);
        }

        private void InitializeComponent() { this.SuspendLayout(); this.ResumeLayout(false); }
    }
}

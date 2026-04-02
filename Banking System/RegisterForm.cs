using System;
using System.Drawing;
using System.Windows.Forms;

namespace BankingSystem
{
    public partial class RegisterForm : Form
    {
        private Bank bank;

        public RegisterForm(Bank bank)
        {
            this.bank = bank;
            InitializeComponent();
            BuildUI();
        }

        private void BuildUI()
        {
            this.Text = "Banking System – Register";
            this.Size = new Size(420, 530);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(240, 244, 248);

            Panel header = new Panel();
            header.BackColor = Color.FromArgb(5, 150, 105);
            header.Size = new Size(420, 70);
            header.Location = new Point(0, 0);
            this.Controls.Add(header);

            Label lblTitle = new Label();
            lblTitle.Text = "Create New Account";
            lblTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(100, 20);
            header.Controls.Add(lblTitle);

            string[] labels = { "Full Name", "Email", "Phone", "Password" };
            TextBox[] boxes = new TextBox[4];
            for (int i = 0; i < labels.Length; i++)
            {
                Label lbl = new Label();
                lbl.Text = labels[i];
                lbl.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                lbl.ForeColor = Color.FromArgb(80, 80, 120);
                lbl.AutoSize = true;
                lbl.Location = new Point(40, 90 + i * 75);
                this.Controls.Add(lbl);

                boxes[i] = new TextBox();
                boxes[i].Font = new Font("Segoe UI", 11);
                boxes[i].Size = new Size(330, 35);
                boxes[i].Location = new Point(40, 110 + i * 75);
                boxes[i].BorderStyle = BorderStyle.FixedSingle;
                if (i == 3) boxes[i].PasswordChar = '●';
                this.Controls.Add(boxes[i]);
            }

            Label lblMsg = new Label();
            lblMsg.Font = new Font("Segoe UI", 9);
            lblMsg.Location = new Point(40, 405);
            lblMsg.Size = new Size(330, 20);
            this.Controls.Add(lblMsg);

            Button btnReg = new Button();
            btnReg.Text = "REGISTER";
            btnReg.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnReg.Size = new Size(330, 45);
            btnReg.Location = new Point(40, 430);
            btnReg.BackColor = Color.FromArgb(5, 150, 105);
            btnReg.ForeColor = Color.White;
            btnReg.FlatStyle = FlatStyle.Flat;
            btnReg.FlatAppearance.BorderSize = 0;
            btnReg.Cursor = Cursors.Hand;
            btnReg.Click += (s, e) =>
            {
                string msg;
                bool ok = bank.RegisterCustomer(boxes[0].Text, boxes[1].Text, boxes[2].Text, boxes[3].Text, out msg);
                lblMsg.ForeColor = ok ? Color.Green : Color.Red;
                lblMsg.Text = msg;
                if (ok) { MessageBox.Show("Registration successful! You can now log in.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information); this.Close(); }
            };
            this.Controls.Add(btnReg);
        }

        private void InitializeComponent() { this.SuspendLayout(); this.ResumeLayout(false); }
    }
}
using BankingBusiness;
using System;

using System.Drawing;

using System.Windows.Forms;

namespace BANK_WITH_C_
{
    public partial class frmTransactionCenter : Form
    {
        public frmTransactionCenter()
        {
            InitializeComponent();
            ApplyTransactionCenterDesign();
            Load += frmTransactionCenter_Load;
        }

        private void btnDeposit_Click(object sender, EventArgs e)
        {
            FrmDeposit frmManageUsers = new FrmDeposit();
            frmManageUsers.ShowDialog();
        }

        private void btnWithdraw_Click(object sender, EventArgs e)
        {
            frmWithdraw frmManageUsers = new frmWithdraw();
            frmManageUsers.ShowDialog();
        }

        private void btnTransfer_Click(object sender, EventArgs e)
        {
            frmTransfer frmManageUsers = new frmTransfer();
            frmManageUsers.ShowDialog();
        }


        private readonly Color backgroundColor =
            Color.FromArgb(5, 22, 43);

        private readonly Color panelColor =
            Color.FromArgb(6, 27, 52);

        private readonly Color buttonColor =
            Color.FromArgb(6, 31, 59);

        private readonly Color neonBlue =
            Color.FromArgb(0, 195, 255);

        private readonly Color whiteText =
            Color.FromArgb(235, 245, 255);

        private void ApplyTransactionCenterDesign()
        {
            BackColor = backgroundColor;
            ForeColor = whiteText;

            // Do not modify the panels.
            StyleTransactionButton(
                btnDeposit,
                Color.FromArgb(0, 230, 160),
                Color.FromArgb(4, 48, 43));

            StyleTransactionButton(
                btnWithdraw,
                Color.FromArgb(255, 65, 95),
                Color.FromArgb(55, 15, 31));

            StyleTransactionButton(
                btnTransfer,
                Color.FromArgb(0, 195, 255),
                Color.FromArgb(6, 31, 59));
            StyleSecondaryButton(btnExit);
        }


        private void StyleTransactionButton(
      Button button,
      Color accentColor,
      Color normalBackColor)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.UseVisualStyleBackColor = false;

            button.BackColor = normalBackColor;
            button.ForeColor = whiteText;

            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.BorderColor = accentColor;

            button.FlatAppearance.MouseOverBackColor =
                ControlPaint.Light(normalBackColor, 0.15f);

            button.FlatAppearance.MouseDownBackColor =
                ControlPaint.Dark(normalBackColor, 0.15f);


            button.Cursor = Cursors.Hand;
        }

        private void frmTransactionCenter_Load(object sender, EventArgs e)
        {
            // Permission check removed - allow all
        }
        private readonly Color fieldColor = Color.FromArgb(4, 17, 35);
       
        private void StyleSecondaryButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = neonBlue;
            btn.BackColor = fieldColor;
            btn.ForeColor = whiteText;
            btn.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;

            btn.MouseEnter += (s, e) =>
            {
                btn.BackColor = Color.FromArgb(10, 45, 80);
                btn.FlatAppearance.BorderColor = Color.FromArgb(100, 240, 255);
            };

            btn.MouseLeave += (s, e) =>
            {
                btn.BackColor = fieldColor;
                btn.FlatAppearance.BorderColor = neonBlue;
            };
        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }

}

using System;
using System.Windows.Forms;

namespace DrinkOrder
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            cboSugar.SelectedIndex = 2;
            cboIce.SelectedIndex = 2;
        }

        private void OrderChanged(object sender, EventArgs e)
        {
            // 更換選項後，舊總價不再適用。
            lblTotal.Text = "總價：待計算";
            rdoMedium.Enabled = !rdoJin.Checked;
            if (rdoJin.Checked) rdoLarge.Checked = true;

            rdoLarge.Text = "大杯 +10 元";
            if (rdoBlack.Checked || rdoGreen.Checked) rdoLarge.Text = "大杯 +5 元";
            if (rdoJin.Checked) rdoLarge.Text = "大杯 40 元";
            if (!rdoJin.Checked && !rdoBlack.Checked && !rdoGreen.Checked &&
                !rdoCheese.Checked && !rdoLatte.Checked && !rdoPassion.Checked)
                rdoLarge.Text = "大杯";

            // 停用前清空舊選項，避免換飲料後仍保留加料。
            bool doubleQ = rdoJin.Checked || rdoPassion.Checked;
            if (doubleQ)
            {
                chkPearl.Checked = false;
                chkCoconut.Checked = false;
                chkPudding.Checked = false;
            }
            grpTopping.Enabled = !doubleQ;
            grpTopping.Text = doubleQ ? "雙Q 不可加料" : "加料（可複選）";
        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            // 每次按下計算，從零開始計價。
            int total = 0;
            if (rdoJin.Checked) total = 40;
            if (rdoCheese.Checked) total = 55;
            if (rdoLatte.Checked) total = 50;
            if (rdoPassion.Checked) total = 45;
            if (rdoBlack.Checked || rdoGreen.Checked) total = 30;

            if (total == 0)
            {
                lblTotal.Text = "請先選擇飲料";
                return;
            }
            if (!rdoMedium.Checked && !rdoLarge.Checked)
            {
                lblTotal.Text = "請先選擇杯型";
                return;
            }

            // 金萱雙Q 的價格已含大杯。
            if (rdoLarge.Checked && !rdoJin.Checked)
            {
                if (rdoBlack.Checked || rdoGreen.Checked) total += 5;
                else total += 10;
            }

            // 三種料可以同時選，所以各自判斷。
            if (!rdoJin.Checked && !rdoPassion.Checked)
            {
                if (chkPearl.Checked) total += 10;
                if (chkCoconut.Checked) total += 10;
                if (chkPudding.Checked) total += 15;
            }
            lblTotal.Text = "總價：" + total + " 元";
        }

        private void btnRecommend_Click(object sender, EventArgs e)
        {
            rdoBlack.Checked = true;
            rdoMedium.Checked = true;
            chkPearl.Checked = true;
            chkCoconut.Checked = false;
            chkPudding.Checked = false;
            btnCalc.PerformClick();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            rdoJin.Checked = false;
            rdoCheese.Checked = false;
            rdoLatte.Checked = false;
            rdoPassion.Checked = false;
            rdoBlack.Checked = false;
            rdoGreen.Checked = false;
            rdoMedium.Checked = false;
            rdoLarge.Checked = false;
            chkPearl.Checked = false;
            chkCoconut.Checked = false;
            chkPudding.Checked = false;
            cboSugar.SelectedIndex = 2;
            cboIce.SelectedIndex = 2;
            lblTotal.Text = "總價：0 元";
        }
    }
}

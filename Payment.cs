using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace my_kiosk
{
    public partial class Payment : Form
    {
        string[] payMethod = { "신용카드", "무통장입금", "포인트" };
        string[] payInfo1 = { "일시불", "3개월 할부", "6개월 할부" };
        string[] payInfo2 = { "K은행", "N은행", "S은행" };
        string[] payInfo3 = { "N포인트", "해피포인트", "주유포인트" };

        int method = 0;
        int info = 0;
        int totalPrice = 0;
        string strMethod = "";     //결제정보 저장하는 문자열1
        string strInfo = "";     //결제정보 저장하는 문자열2
        string strOrder = ""; //주문상품정보 저장하는 문자열


        public Payment()
        {
            InitializeComponent();
        }
        public Payment(int totalPrice, string strOrder)
        {
            InitializeComponent();
            this.totalPrice = totalPrice;
            lb_totalPayment.Text = totalPrice.ToString("N0");
            this.strOrder = strOrder;
        }




        private void btn_payWcard_Click(object sender, EventArgs e)
        {
            if (method == 1)
            {
                method = 0;
                btn_payWdeposit.BackColor = Color.Linen;
                btn_payWpoint.BackColor = Color.Linen;
            }
            else
            {
                method = 1;
                btn_payInfo1.Text = payInfo1[0];
                btn_payInfo2.Text = payInfo1[1];
                btn_payInfo3.Text = payInfo1[2];
                btn_payWdeposit.BackColor = Color.White;
                btn_payWpoint.BackColor = Color.White;
            }
        }

        private void btn_payWdeposit_Click(object sender, EventArgs e)
        {
            if (method == 2)
            {
                method = 0;
                btn_payWcard.BackColor = Color.Linen;
                btn_payWpoint.BackColor = Color.Linen;
            }
            else
            {
                method = 2;
                btn_payInfo1.Text = payInfo2[0];
                btn_payInfo2.Text = payInfo2[1];
                btn_payInfo3.Text = payInfo2[2];

                btn_payWcard.BackColor = Color.White;
                btn_payWpoint.BackColor = Color.White;
            }
        }

        private void btn_payWpoint_Click(object sender, EventArgs e)
        {
            if (method == 3)
            {
                method = 0;
                btn_payWcard.BackColor = Color.Linen;
                btn_payWdeposit.BackColor = Color.Linen;
            }
            else
            {
                method = 3;
                btn_payInfo1.Text = payInfo3[0];
                btn_payInfo2.Text = payInfo3[1];
                btn_payInfo3.Text = payInfo3[2];

                btn_payWcard.BackColor = Color.White;
                btn_payWdeposit.BackColor = Color.White;
            }
        }

        private void btn_payInfo1_Click(object sender, EventArgs e)
        {
            if (info == 1)
            {
                info = 0;
                btn_payInfo2.BackColor = Color.Linen;
                btn_payInfo3.BackColor = Color.Linen;
            }
            else
            {
                info = 1;
                btn_payInfo2.BackColor = Color.White;
                btn_payInfo3.BackColor = Color.White;
            }
        }

        private void btn_payInfo2_Click(object sender, EventArgs e)
        {
            if (info == 2)
            {
                info = 0;
                btn_payInfo1.BackColor = Color.Linen;
                btn_payInfo3.BackColor = Color.Linen;
            }
            else
            {
                info = 2;
                btn_payInfo1.BackColor = Color.White;
                btn_payInfo3.BackColor = Color.White;
            }
        }

        private void btn_payInfo3_Click(object sender, EventArgs e)
        {
            if (info == 3)
            {
                info = 0;
                btn_payInfo2.BackColor = Color.Linen;
                btn_payInfo3.BackColor = Color.Linen;
            }
            else
            {
                info = 3;
                btn_payInfo1.BackColor = Color.White;
                btn_payInfo2.BackColor = Color.White;
            }
        }


        private void btn_pay_Click(object sender, EventArgs e)
        {
            if (method == 0 || info == 0)
            {
                MessageBox.Show("결제방법 및 정보를 다시 확인해 주세요");
                return;
            }
            strMethod = payMethod[method - 1];
            switch (method)
            {
                case 1:
                    strInfo = payInfo1[info - 1]; break;
                case 2:
                    strInfo = payInfo2[info - 1]; break;
                case 3:
                    strInfo = payInfo3[info - 1]; break;
            }
            
            ConfirmReceipt confirm = new ConfirmReceipt(totalPrice, strMethod, strInfo, strOrder);
            confirm.Show();
            Close();

        }
        private void btn_cancel_Click(object sender, EventArgs e)
        {
            strMethod = "";
            strInfo = "";
            Close();
        }
    }
}

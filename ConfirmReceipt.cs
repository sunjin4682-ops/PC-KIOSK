using Microsoft.VisualBasic;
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
    public partial class ConfirmReceipt : Form
    {
        int totalPrice = 0;
        string strMethod = "";
        string strInfo = "";
        string strOrder = "";

        public ConfirmReceipt()
        {
            InitializeComponent();
        }
        public ConfirmReceipt(int totalPrice, string strMethod, string strInfo, string strOrder)
        {
            InitializeComponent();
            this.totalPrice = totalPrice;
            this.strMethod = strMethod;
            this.strInfo = strInfo;
            lb_payResult.Text = strMethod + "(으)로 " + strInfo + "\n결제방법을 선택하셨습니다.";
            this.strOrder = strOrder;
        }

        private void btn_receipt_yes_Click(object sender, EventArgs e)
        {
            Receipt receipt = new Receipt(totalPrice, strMethod, strInfo, strOrder);
            receipt.Show();

            Close();
        }

        private void btn_receipt_no_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void lb_payResult_Click(object sender, EventArgs e)
        {

        }
    }
}

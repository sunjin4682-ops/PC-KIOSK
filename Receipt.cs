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
    public partial class Receipt : Form
    {
        int totalPrice = 0;
        string strMethod = "";
        string strInfo = "";
        string strOrder = "";
        DateTime nowDateTime;  //DateTime구조체로 변수선언

        public Receipt()
        {
            InitializeComponent();
        }
        public Receipt(int totalPrice, string strMethod, string strInfo, string strOrder)
        {
            InitializeComponent();
            this.totalPrice = totalPrice;
            this.strMethod = strMethod;
            this.strInfo = strInfo;
            this.strOrder = strOrder;

            nowDateTime = DateTime.Now;
            lb_datetime.Text = nowDateTime.ToString();
            lb_payDatetime.Text = nowDateTime.ToString();

            lb_purchaseInfo.Text = strOrder;
            lb_payMethod.Text = strMethod;
            lb_payInfo.Text = strInfo;

            lb_totalPrice.Text = totalPrice.ToString("N0");
            lb_priceBefore.Text = (totalPrice - totalPrice / 10).ToString("N0");
            lb_priceTax.Text = (totalPrice / 10).ToString("N0");

        }
    }
}

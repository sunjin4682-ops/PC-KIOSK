namespace my_kiosk
{
    partial class Receipt
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            lb_datetime = new Label();
            label4 = new Label();
            label3 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            label8 = new Label();
            lb_payMethod = new Label();
            lb_payInfo = new Label();
            lb_payDatetime = new Label();
            lb_totalPrice = new Label();
            label12 = new Label();
            lb_priceBefore = new Label();
            label14 = new Label();
            lb_priceTax = new Label();
            lb_purchaseInfo = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("맑은 고딕", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(100, 45);
            label1.Name = "label1";
            label1.Size = new Size(97, 25);
            label1.TabIndex = 0;
            label1.Text = "영  수  증";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(28, 99);
            label2.Name = "label2";
            label2.Size = new Size(274, 60);
            label2.TabIndex = 0;
            label2.Text = "상  호: 모블컴퓨터(천안역점)\r\n사업자번호: 111-01-0011   대표자:김선진\r\n주  소: 천안시 동남구 대흥로 화일빌딩 3층 301호\r\n전화번호:02-0101-0101";
            // 
            // lb_datetime
            // 
            lb_datetime.AutoSize = true;
            lb_datetime.Location = new Point(28, 174);
            lb_datetime.Name = "lb_datetime";
            lb_datetime.Size = new Size(12, 15);
            lb_datetime.TabIndex = 0;
            lb_datetime.Text = "-";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(28, 198);
            label4.Name = "label4";
            label4.Size = new Size(271, 15);
            label4.TabIndex = 0;
            label4.Text = "=================================";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label3.Location = new Point(31, 349);
            label3.Name = "label3";
            label3.Size = new Size(74, 21);
            label3.TabIndex = 0;
            label3.Text = "판매금액";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(28, 399);
            label5.Name = "label5";
            label5.Size = new Size(267, 15);
            label5.TabIndex = 0;
            label5.Text = "----------------------------------------------------";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(28, 489);
            label6.Name = "label6";
            label6.Size = new Size(210, 30);
            label6.TabIndex = 0;
            label6.Text = "모블컴퓨터를 찾아주셔서 감사합니다!\r\n좋은 하루 되세요~~~ ^ ^";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(28, 334);
            label7.Name = "label7";
            label7.Size = new Size(267, 15);
            label7.TabIndex = 0;
            label7.Text = "----------------------------------------------------";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(31, 419);
            label9.Name = "label9";
            label9.Size = new Size(66, 15);
            label9.TabIndex = 1;
            label9.Text = "결제수단  :";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(31, 434);
            label10.Name = "label10";
            label10.Size = new Size(66, 15);
            label10.TabIndex = 1;
            label10.Text = "결제정보  :";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(31, 449);
            label11.Name = "label11";
            label11.Size = new Size(66, 15);
            label11.TabIndex = 1;
            label11.Text = "승인일시  :";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(28, 464);
            label8.Name = "label8";
            label8.Size = new Size(267, 15);
            label8.TabIndex = 0;
            label8.Text = "----------------------------------------------------";
            // 
            // lb_payMethod
            // 
            lb_payMethod.AutoSize = true;
            lb_payMethod.Location = new Point(103, 419);
            lb_payMethod.Name = "lb_payMethod";
            lb_payMethod.Size = new Size(12, 15);
            lb_payMethod.TabIndex = 1;
            lb_payMethod.Text = "-";
            // 
            // lb_payInfo
            // 
            lb_payInfo.AutoSize = true;
            lb_payInfo.Location = new Point(103, 434);
            lb_payInfo.Name = "lb_payInfo";
            lb_payInfo.Size = new Size(12, 15);
            lb_payInfo.TabIndex = 1;
            lb_payInfo.Text = "-";
            // 
            // lb_payDatetime
            // 
            lb_payDatetime.AutoSize = true;
            lb_payDatetime.Location = new Point(103, 449);
            lb_payDatetime.Name = "lb_payDatetime";
            lb_payDatetime.Size = new Size(12, 15);
            lb_payDatetime.TabIndex = 1;
            lb_payDatetime.Text = "-";
            // 
            // lb_totalPrice
            // 
            lb_totalPrice.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point);
            lb_totalPrice.Location = new Point(143, 349);
            lb_totalPrice.Name = "lb_totalPrice";
            lb_totalPrice.Size = new Size(150, 21);
            lb_totalPrice.TabIndex = 0;
            lb_totalPrice.Text = "-";
            lb_totalPrice.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(95, 370);
            label12.Name = "label12";
            label12.Size = new Size(79, 15);
            label12.TabIndex = 1;
            label12.Text = "과세상품금액";
            // 
            // lb_priceBefore
            // 
            lb_priceBefore.Location = new Point(191, 370);
            lb_priceBefore.Name = "lb_priceBefore";
            lb_priceBefore.Size = new Size(102, 15);
            lb_priceBefore.TabIndex = 1;
            lb_priceBefore.Text = "-";
            lb_priceBefore.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(77, 385);
            label14.Name = "label14";
            label14.Size = new Size(97, 15);
            label14.TabIndex = 1;
            label14.Text = "부가세(VAT)금액";
            // 
            // lb_priceTax
            // 
            lb_priceTax.Location = new Point(191, 385);
            lb_priceTax.Name = "lb_priceTax";
            lb_priceTax.Size = new Size(102, 15);
            lb_priceTax.TabIndex = 1;
            lb_priceTax.Text = "-";
            lb_priceTax.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lb_purchaseInfo
            // 
            lb_purchaseInfo.AutoSize = true;
            lb_purchaseInfo.Location = new Point(28, 227);
            lb_purchaseInfo.Name = "lb_purchaseInfo";
            lb_purchaseInfo.Size = new Size(12, 15);
            lb_purchaseInfo.TabIndex = 0;
            lb_purchaseInfo.Text = "-";
            // 
            // Receipt
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLight;
            ClientSize = new Size(348, 543);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(lb_payDatetime);
            Controls.Add(lb_payInfo);
            Controls.Add(lb_priceTax);
            Controls.Add(lb_priceBefore);
            Controls.Add(lb_payMethod);
            Controls.Add(label14);
            Controls.Add(label12);
            Controls.Add(label9);
            Controls.Add(label7);
            Controls.Add(label8);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(lb_purchaseInfo);
            Controls.Add(lb_datetime);
            Controls.Add(label6);
            Controls.Add(label2);
            Controls.Add(lb_totalPrice);
            Controls.Add(label3);
            Controls.Add(label1);
            Name = "Receipt";
            Text = "Receipt";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label lb_datetime;
        private Label label4;
        private Label label3;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label9;
        private Label label10;
        private Label label11;
        private Label label8;
        private Label lb_payMethod;
        private Label lb_payInfo;
        private Label lb_payDatetime;
        private Label lb_totalPrice;
        private Label label12;
        private Label lb_priceBefore;
        private Label label14;
        private Label lb_priceTax;
        private Label lb_purchaseInfo;
    }
}
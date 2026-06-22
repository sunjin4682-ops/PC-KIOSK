namespace my_kiosk
{
    partial class Payment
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
            btn_pay = new Button();
            btn_cancel = new Button();
            label3 = new Label();
            lb_totalPayment = new Label();
            label5 = new Label();
            btn_payWcard = new Button();
            btn_payWdeposit = new Button();
            btn_payInfo2 = new Button();
            btn_payWpoint = new Button();
            btn_payInfo3 = new Button();
            btn_payInfo1 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(26, 9);
            label1.Name = "label1";
            label1.Size = new Size(74, 21);
            label1.TabIndex = 0;
            label1.Text = "결제방법";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label2.Location = new Point(182, 9);
            label2.Name = "label2";
            label2.Size = new Size(74, 21);
            label2.TabIndex = 0;
            label2.Text = "결제정보";
            // 
            // btn_pay
            // 
            btn_pay.BackColor = Color.Linen;
            btn_pay.FlatStyle = FlatStyle.Flat;
            btn_pay.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btn_pay.Location = new Point(353, 34);
            btn_pay.Name = "btn_pay";
            btn_pay.Size = new Size(144, 42);
            btn_pay.TabIndex = 3;
            btn_pay.Text = "결제";
            btn_pay.UseVisualStyleBackColor = false;
            btn_pay.Click += btn_pay_Click;
            // 
            // btn_cancel
            // 
            btn_cancel.BackColor = Color.Linen;
            btn_cancel.FlatStyle = FlatStyle.Flat;
            btn_cancel.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btn_cancel.Location = new Point(353, 82);
            btn_cancel.Name = "btn_cancel";
            btn_cancel.Size = new Size(144, 42);
            btn_cancel.TabIndex = 3;
            btn_cancel.Text = "취소";
            btn_cancel.UseVisualStyleBackColor = false;
            btn_cancel.Click += btn_cancel_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("맑은 고딕", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(353, 134);
            label3.Name = "label3";
            label3.Size = new Size(64, 21);
            label3.TabIndex = 4;
            label3.Text = "총 금액";
            // 
            // lb_totalPayment
            // 
            lb_totalPayment.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lb_totalPayment.Font = new Font("맑은 고딕", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lb_totalPayment.Location = new Point(343, 155);
            lb_totalPayment.Name = "lb_totalPayment";
            lb_totalPayment.Size = new Size(118, 21);
            lb_totalPayment.TabIndex = 4;
            lb_totalPayment.Text = "-";
            lb_totalPayment.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("맑은 고딕", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(471, 155);
            label5.Name = "label5";
            label5.Size = new Size(26, 21);
            label5.TabIndex = 4;
            label5.Text = "원";
            // 
            // btn_payWcard
            // 
            btn_payWcard.BackColor = Color.Linen;
            btn_payWcard.FlatStyle = FlatStyle.Popup;
            btn_payWcard.Location = new Point(26, 34);
            btn_payWcard.Name = "btn_payWcard";
            btn_payWcard.Size = new Size(114, 42);
            btn_payWcard.TabIndex = 5;
            btn_payWcard.Text = "신용카드";
            btn_payWcard.UseVisualStyleBackColor = false;
            btn_payWcard.Click += btn_payWcard_Click;
            // 
            // btn_payWdeposit
            // 
            btn_payWdeposit.BackColor = Color.Linen;
            btn_payWdeposit.FlatStyle = FlatStyle.Popup;
            btn_payWdeposit.Location = new Point(26, 82);
            btn_payWdeposit.Name = "btn_payWdeposit";
            btn_payWdeposit.Size = new Size(114, 42);
            btn_payWdeposit.TabIndex = 5;
            btn_payWdeposit.Text = "무통장입금";
            btn_payWdeposit.UseVisualStyleBackColor = false;
            btn_payWdeposit.Click += btn_payWdeposit_Click;
            // 
            // btn_payInfo2
            // 
            btn_payInfo2.BackColor = Color.Linen;
            btn_payInfo2.FlatStyle = FlatStyle.Popup;
            btn_payInfo2.Location = new Point(182, 82);
            btn_payInfo2.Name = "btn_payInfo2";
            btn_payInfo2.Size = new Size(114, 42);
            btn_payInfo2.TabIndex = 5;
            btn_payInfo2.Text = "3개월 할부";
            btn_payInfo2.UseVisualStyleBackColor = false;
            btn_payInfo2.Click += btn_payInfo2_Click;
            // 
            // btn_payWpoint
            // 
            btn_payWpoint.BackColor = Color.Linen;
            btn_payWpoint.FlatStyle = FlatStyle.Popup;
            btn_payWpoint.Location = new Point(26, 130);
            btn_payWpoint.Name = "btn_payWpoint";
            btn_payWpoint.Size = new Size(114, 42);
            btn_payWpoint.TabIndex = 5;
            btn_payWpoint.Text = "포인트";
            btn_payWpoint.UseVisualStyleBackColor = false;
            btn_payWpoint.Click += btn_payWpoint_Click;
            // 
            // btn_payInfo3
            // 
            btn_payInfo3.BackColor = Color.Linen;
            btn_payInfo3.FlatStyle = FlatStyle.Popup;
            btn_payInfo3.Location = new Point(182, 130);
            btn_payInfo3.Name = "btn_payInfo3";
            btn_payInfo3.Size = new Size(114, 42);
            btn_payInfo3.TabIndex = 5;
            btn_payInfo3.Text = "6개월 할부";
            btn_payInfo3.UseVisualStyleBackColor = false;
            btn_payInfo3.Click += btn_payInfo3_Click;
            // 
            // btn_payInfo1
            // 
            btn_payInfo1.BackColor = Color.Linen;
            btn_payInfo1.FlatStyle = FlatStyle.Popup;
            btn_payInfo1.Location = new Point(182, 34);
            btn_payInfo1.Name = "btn_payInfo1";
            btn_payInfo1.Size = new Size(114, 42);
            btn_payInfo1.TabIndex = 5;
            btn_payInfo1.Text = "일시불";
            btn_payInfo1.UseVisualStyleBackColor = false;
            btn_payInfo1.Click += btn_payInfo1_Click;
            // 
            // Payment
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Ivory;
            ClientSize = new Size(509, 185);
            Controls.Add(btn_payInfo3);
            Controls.Add(btn_payWpoint);
            Controls.Add(btn_payInfo1);
            Controls.Add(btn_payInfo2);
            Controls.Add(btn_payWdeposit);
            Controls.Add(btn_payWcard);
            Controls.Add(label5);
            Controls.Add(lb_totalPayment);
            Controls.Add(label3);
            Controls.Add(btn_cancel);
            Controls.Add(btn_pay);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Payment";
            Text = "payment";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Button btn_pay;
        private Button btn_cancel;
        private Label label3;
        private Label lb_totalPayment;
        private Label label5;
        private Button btn_payWcard;
        private Button btn_payWdeposit;
        private Button btn_payInfo2;
        private Button btn_payWpoint;
        private Button btn_payInfo3;
        private Button btn_payInfo1;
    }
}
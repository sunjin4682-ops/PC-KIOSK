namespace my_kiosk
{
    partial class ConfirmReceipt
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
            components = new System.ComponentModel.Container();
            timer1 = new System.Windows.Forms.Timer(components);
            btn_receipt_yes = new Button();
            label1 = new Label();
            btn_receipt_no = new Button();
            lb_payResult = new Label();
            SuspendLayout();
            // 
            // btn_receipt_yes
            // 
            btn_receipt_yes.Font = new Font("맑은 고딕", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            btn_receipt_yes.Location = new Point(70, 194);
            btn_receipt_yes.Name = "btn_receipt_yes";
            btn_receipt_yes.Size = new Size(125, 56);
            btn_receipt_yes.TabIndex = 0;
            btn_receipt_yes.Text = "예";
            btn_receipt_yes.UseVisualStyleBackColor = true;
            btn_receipt_yes.Click += btn_receipt_yes_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("맑은 고딕", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(106, 134);
            label1.Name = "label1";
            label1.Size = new Size(237, 25);
            label1.TabIndex = 1;
            label1.Text = "영수증을 받으시겠습니까?";
            // 
            // btn_receipt_no
            // 
            btn_receipt_no.Font = new Font("맑은 고딕", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            btn_receipt_no.Location = new Point(253, 194);
            btn_receipt_no.Name = "btn_receipt_no";
            btn_receipt_no.Size = new Size(125, 56);
            btn_receipt_no.TabIndex = 0;
            btn_receipt_no.Text = "아니오";
            btn_receipt_no.UseVisualStyleBackColor = true;
            btn_receipt_no.Click += btn_receipt_no_Click;
            // 
            // lb_payResult
            // 
            lb_payResult.Font = new Font("맑은 고딕", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            lb_payResult.Location = new Point(95, 37);
            lb_payResult.Name = "lb_payResult";
            lb_payResult.Size = new Size(257, 70);
            lb_payResult.TabIndex = 1;
            lb_payResult.Text = "-";
            lb_payResult.TextAlign = ContentAlignment.TopCenter;
            lb_payResult.Click += lb_payResult_Click;
            // 
            // ConfirmReceipt
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(456, 337);
            Controls.Add(lb_payResult);
            Controls.Add(label1);
            Controls.Add(btn_receipt_no);
            Controls.Add(btn_receipt_yes);
            Name = "ConfirmReceipt";
            Text = "ConfirmReceipt";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Timer timer1;
        private Button btn_receipt_yes;
        private Label label1;
        private Button btn_receipt_no;
        private Label lb_payResult;
    }
}
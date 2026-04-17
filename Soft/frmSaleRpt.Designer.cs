namespace Soft
{
    partial class frmSaleRpt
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
            this.cborpt = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtDtFrom = new System.Windows.Forms.DateTimePicker();
            this.txtDtTo = new System.Windows.Forms.DateTimePicker();
            this.cmdPrint = new System.Windows.Forms.Button();
            this.cmdExit = new System.Windows.Forms.Button();
            this.cboparty = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cboItem = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // cborpt
            // 
            this.cborpt.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cborpt.FormattingEnabled = true;
            this.cborpt.Items.AddRange(new object[] {
            "Sale Register",
            "Purchase Register",
            "Challan Register",
            "Challan Register Party & Product Wise "});
            this.cborpt.Location = new System.Drawing.Point(125, 33);
            this.cborpt.Margin = new System.Windows.Forms.Padding(4);
            this.cborpt.Name = "cborpt";
            this.cborpt.Size = new System.Drawing.Size(356, 26);
            this.cborpt.TabIndex = 0;
            this.cborpt.Text = "Sale Register";
            this.cborpt.SelectedIndexChanged += new System.EventHandler(this.cborpt_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(16, 37);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(113, 17);
            this.label2.TabIndex = 30;
            this.label2.Text = "Report Type  :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(124, 199);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(27, 17);
            this.label1.TabIndex = 226;
            this.label1.Text = "To";
            // 
            // txtDtFrom
            // 
            this.txtDtFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.txtDtFrom.Location = new System.Drawing.Point(125, 171);
            this.txtDtFrom.Margin = new System.Windows.Forms.Padding(4);
            this.txtDtFrom.Name = "txtDtFrom";
            this.txtDtFrom.Size = new System.Drawing.Size(113, 22);
            this.txtDtFrom.TabIndex = 1;
            // 
            // txtDtTo
            // 
            this.txtDtTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.txtDtTo.Location = new System.Drawing.Point(125, 219);
            this.txtDtTo.Margin = new System.Windows.Forms.Padding(4);
            this.txtDtTo.Name = "txtDtTo";
            this.txtDtTo.Size = new System.Drawing.Size(113, 22);
            this.txtDtTo.TabIndex = 2;
            // 
            // cmdPrint
            // 
            this.cmdPrint.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.cmdPrint.Location = new System.Drawing.Point(125, 273);
            this.cmdPrint.Margin = new System.Windows.Forms.Padding(4);
            this.cmdPrint.Name = "cmdPrint";
            this.cmdPrint.Size = new System.Drawing.Size(112, 53);
            this.cmdPrint.TabIndex = 3;
            this.cmdPrint.Text = "&Print";
            this.cmdPrint.UseVisualStyleBackColor = false;
            this.cmdPrint.Click += new System.EventHandler(this.cmdPrint_Click);
            // 
            // cmdExit
            // 
            this.cmdExit.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.cmdExit.Location = new System.Drawing.Point(245, 273);
            this.cmdExit.Margin = new System.Windows.Forms.Padding(4);
            this.cmdExit.Name = "cmdExit";
            this.cmdExit.Size = new System.Drawing.Size(107, 53);
            this.cmdExit.TabIndex = 4;
            this.cmdExit.Text = "&Exit";
            this.cmdExit.UseVisualStyleBackColor = false;
            this.cmdExit.Click += new System.EventHandler(this.cmdExit_Click);
            // 
            // cboparty
            // 
            this.cboparty.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboparty.FormattingEnabled = true;
            this.cboparty.Location = new System.Drawing.Point(125, 74);
            this.cboparty.Margin = new System.Windows.Forms.Padding(4);
            this.cboparty.Name = "cboparty";
            this.cboparty.Size = new System.Drawing.Size(356, 26);
            this.cboparty.TabIndex = 227;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(17, 76);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(102, 17);
            this.label3.TabIndex = 228;
            this.label3.Text = "Party Name  ";
            // 
            // cboItem
            // 
            this.cboItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboItem.FormattingEnabled = true;
            this.cboItem.Location = new System.Drawing.Point(125, 114);
            this.cboItem.Margin = new System.Windows.Forms.Padding(4);
            this.cboItem.Name = "cboItem";
            this.cboItem.Size = new System.Drawing.Size(356, 26);
            this.cboItem.TabIndex = 229;
            this.cboItem.Visible = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(18, 116);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(94, 17);
            this.label4.TabIndex = 230;
            this.label4.Text = "Item Name  ";
            this.label4.Visible = false;
            // 
            // frmSaleRpt
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(520, 373);
            this.Controls.Add(this.cboItem);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.cboparty);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cmdPrint);
            this.Controls.Add(this.cmdExit);
            this.Controls.Add(this.txtDtTo);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtDtFrom);
            this.Controls.Add(this.cborpt);
            this.Controls.Add(this.label2);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "frmSaleRpt";
            this.Text = "Report List";
            this.Load += new System.EventHandler(this.frmSaleRpt_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cborpt;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker txtDtFrom;
        private System.Windows.Forms.DateTimePicker txtDtTo;
        private System.Windows.Forms.Button cmdPrint;
        private System.Windows.Forms.Button cmdExit;
        private System.Windows.Forms.ComboBox cboparty;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cboItem;
        private System.Windows.Forms.Label label4;
    }
}
namespace Soft
{
    partial class frmFilter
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmFilter));
            this.dgv = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.cboEnq = new System.Windows.Forms.ComboBox();
            this.cboQty = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.cbocustmer = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.cboStatus = new System.Windows.Forms.ComboBox();
            this.cboApp = new System.Windows.Forms.ComboBox();
            this.cmdView = new System.Windows.Forms.Button();
            this.Date_from = new System.Windows.Forms.MaskedTextBox();
            this.to_date = new System.Windows.Forms.MaskedTextBox();
            this.cmdExport = new System.Windows.Forms.Button();
            this.cboState = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.cboCountry = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.cbofirm = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.cboProuct = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.cboRecThrough = new System.Windows.Forms.ComboBox();
            this.label12 = new System.Windows.Forms.Label();
            this.cmdExit = new System.Windows.Forms.Button();
            this.cboMonth = new System.Windows.Forms.ComboBox();
            this.label13 = new System.Windows.Forms.Label();
            this.cmdOrderList = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label14 = new System.Windows.Forms.Label();
            this.cmdEmailSetting = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.checksearch = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgv
            // 
            this.dgv.BackgroundColor = System.Drawing.Color.Honeydew;
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv.Location = new System.Drawing.Point(2, 209);
            this.dgv.Name = "dgv";
            this.dgv.Size = new System.Drawing.Size(1050, 354);
            this.dgv.TabIndex = 0;
            this.dgv.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellContentClick);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(164, 14);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(66, 13);
            this.label2.TabIndex = 28;
            this.label2.Text = "Requary  :";
            // 
            // cboEnq
            // 
            this.cboEnq.FormattingEnabled = true;
            this.cboEnq.Items.AddRange(new object[] {
            "7-10 DAYS",
            "FORTNIGHTLY",
            "MONTHLY",
            "BIMONTHLY",
            "QUATERLY",
            "FOUR-MONTHS",
            "SIX-MONTHS",
            "YEARLY",
            "-"});
            this.cboEnq.Location = new System.Drawing.Point(235, 11);
            this.cboEnq.Name = "cboEnq";
            this.cboEnq.Size = new System.Drawing.Size(202, 21);
            this.cboEnq.TabIndex = 29;
            // 
            // cboQty
            // 
            this.cboQty.FormattingEnabled = true;
            this.cboQty.Items.AddRange(new object[] {
            "50-500 KG",
            "500-2 TONS",
            "2.1 TO 5 TONS",
            "5.1 - 9 TONS",
            "FULL TRUCK"});
            this.cboQty.Location = new System.Drawing.Point(235, 37);
            this.cboQty.Name = "cboQty";
            this.cboQty.Size = new System.Drawing.Size(202, 21);
            this.cboQty.TabIndex = 31;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(164, 37);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(66, 13);
            this.label1.TabIndex = 30;
            this.label1.Text = "Quantity  :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(6, 58);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(46, 13);
            this.label3.TabIndex = 33;
            this.label3.Text = "From  :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(6, 83);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(30, 13);
            this.label4.TabIndex = 35;
            this.label4.Text = "to  :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(446, 39);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(78, 13);
            this.label5.TabIndex = 38;
            this.label5.Text = "Application :";
            // 
            // cbocustmer
            // 
            this.cbocustmer.FormattingEnabled = true;
            this.cbocustmer.Location = new System.Drawing.Point(535, 11);
            this.cbocustmer.Name = "cbocustmer";
            this.cbocustmer.Size = new System.Drawing.Size(226, 21);
            this.cbocustmer.TabIndex = 37;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(446, 14);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(71, 13);
            this.label6.TabIndex = 36;
            this.label6.Text = "Customer  :";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(446, 92);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(92, 13);
            this.label7.TabIndex = 40;
            this.label7.Text = "Current Status:";
            // 
            // cboStatus
            // 
            this.cboStatus.BackColor = System.Drawing.Color.White;
            this.cboStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboStatus.FormattingEnabled = true;
            this.cboStatus.Items.AddRange(new object[] {
            "OFFER",
            "FOLLOW UP",
            "TRIAL",
            "MATURED",
            "CANCEL"});
            this.cboStatus.Location = new System.Drawing.Point(536, 89);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Size = new System.Drawing.Size(226, 21);
            this.cboStatus.TabIndex = 41;
            // 
            // cboApp
            // 
            this.cboApp.FormattingEnabled = true;
            this.cboApp.Location = new System.Drawing.Point(535, 37);
            this.cboApp.Name = "cboApp";
            this.cboApp.Size = new System.Drawing.Size(226, 21);
            this.cboApp.TabIndex = 42;
            // 
            // cmdView
            // 
            this.cmdView.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdView.Location = new System.Drawing.Point(792, 77);
            this.cmdView.Name = "cmdView";
            this.cmdView.Size = new System.Drawing.Size(122, 29);
            this.cmdView.TabIndex = 43;
            this.cmdView.Text = "&Data View";
            this.cmdView.UseVisualStyleBackColor = true;
            this.cmdView.Click += new System.EventHandler(this.cmdView_Click);
            // 
            // Date_from
            // 
            this.Date_from.Location = new System.Drawing.Point(53, 55);
            this.Date_from.Mask = "00/00/0000";
            this.Date_from.Name = "Date_from";
            this.Date_from.Size = new System.Drawing.Size(78, 20);
            this.Date_from.TabIndex = 44;
            this.Date_from.ValidatingType = typeof(System.DateTime);
            this.Date_from.Leave += new System.EventHandler(this.Date_from_Leave);
            // 
            // to_date
            // 
            this.to_date.Location = new System.Drawing.Point(53, 81);
            this.to_date.Mask = "00/00/0000";
            this.to_date.Name = "to_date";
            this.to_date.Size = new System.Drawing.Size(78, 20);
            this.to_date.TabIndex = 45;
            this.to_date.ValidatingType = typeof(System.DateTime);
            this.to_date.Leave += new System.EventHandler(this.to_date_Leave);
            // 
            // cmdExport
            // 
            this.cmdExport.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdExport.Location = new System.Drawing.Point(920, 77);
            this.cmdExport.Name = "cmdExport";
            this.cmdExport.Size = new System.Drawing.Size(121, 28);
            this.cmdExport.TabIndex = 46;
            this.cmdExport.Text = "&Export To Excel";
            this.cmdExport.UseVisualStyleBackColor = true;
            this.cmdExport.Click += new System.EventHandler(this.cmdExport_Click);
            // 
            // cboState
            // 
            this.cboState.FormattingEnabled = true;
            this.cboState.Location = new System.Drawing.Point(235, 63);
            this.cboState.Name = "cboState";
            this.cboState.Size = new System.Drawing.Size(202, 21);
            this.cboState.TabIndex = 48;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(164, 62);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(49, 13);
            this.label8.TabIndex = 47;
            this.label8.Text = "State  :";
            // 
            // cboCountry
            // 
            this.cboCountry.FormattingEnabled = true;
            this.cboCountry.Location = new System.Drawing.Point(235, 89);
            this.cboCountry.Name = "cboCountry";
            this.cboCountry.Size = new System.Drawing.Size(202, 21);
            this.cboCountry.TabIndex = 50;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(164, 89);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(62, 13);
            this.label9.TabIndex = 49;
            this.label9.Text = "Country  :";
            // 
            // cbofirm
            // 
            this.cbofirm.FormattingEnabled = true;
            this.cbofirm.Location = new System.Drawing.Point(535, 63);
            this.cbofirm.Name = "cbofirm";
            this.cbofirm.Size = new System.Drawing.Size(226, 21);
            this.cbofirm.TabIndex = 52;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(446, 66);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(42, 13);
            this.label11.TabIndex = 51;
            this.label11.Text = "Firm  :";
            // 
            // cboProuct
            // 
            this.cboProuct.FormattingEnabled = true;
            this.cboProuct.Location = new System.Drawing.Point(839, 10);
            this.cboProuct.Name = "cboProuct";
            this.cboProuct.Size = new System.Drawing.Size(230, 21);
            this.cboProuct.TabIndex = 54;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(769, 13);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(67, 13);
            this.label10.TabIndex = 53;
            this.label10.Text = "Product   :";
            // 
            // cboRecThrough
            // 
            this.cboRecThrough.FormattingEnabled = true;
            this.cboRecThrough.Location = new System.Drawing.Point(858, 34);
            this.cboRecThrough.Name = "cboRecThrough";
            this.cboRecThrough.Size = new System.Drawing.Size(209, 21);
            this.cboRecThrough.TabIndex = 55;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(771, 39);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(87, 13);
            this.label12.TabIndex = 56;
            this.label12.Text = "Received By :";
            // 
            // cmdExit
            // 
            this.cmdExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdExit.Location = new System.Drawing.Point(920, 172);
            this.cmdExit.Name = "cmdExit";
            this.cmdExit.Size = new System.Drawing.Size(121, 31);
            this.cmdExit.TabIndex = 57;
            this.cmdExit.Text = "E&xit";
            this.cmdExit.UseVisualStyleBackColor = true;
            this.cmdExit.Click += new System.EventHandler(this.cmdExit_Click);
            // 
            // cboMonth
            // 
            this.cboMonth.BackColor = System.Drawing.Color.White;
            this.cboMonth.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboMonth.FormattingEnabled = true;
            this.cboMonth.Items.AddRange(new object[] {
            "January",
            "February",
            "March",
            "April",
            "May",
            "June",
            "July",
            "Augest",
            "September",
            "October",
            "November",
            "December"});
            this.cboMonth.Location = new System.Drawing.Point(112, 18);
            this.cboMonth.Name = "cboMonth";
            this.cboMonth.Size = new System.Drawing.Size(142, 21);
            this.cboMonth.TabIndex = 59;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(24, 21);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(82, 13);
            this.label13.TabIndex = 58;
            this.label13.Text = "Month Name:";
            // 
            // cmdOrderList
            // 
            this.cmdOrderList.BackColor = System.Drawing.Color.White;
            this.cmdOrderList.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdOrderList.Location = new System.Drawing.Point(262, 15);
            this.cmdOrderList.Name = "cmdOrderList";
            this.cmdOrderList.Size = new System.Drawing.Size(240, 23);
            this.cmdOrderList.TabIndex = 60;
            this.cmdOrderList.Text = "&Print Customer Requary List";
            this.cmdOrderList.UseVisualStyleBackColor = false;
            this.cmdOrderList.Click += new System.EventHandler(this.cmdOrderList_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.cmdOrderList);
            this.panel1.Controls.Add(this.label13);
            this.panel1.Controls.Add(this.cboMonth);
            this.panel1.Location = new System.Drawing.Point(2, 140);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(776, 63);
            this.panel1.TabIndex = 61;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(-1, 124);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(1117, 13);
            this.label14.TabIndex = 62;
            this.label14.Text = resources.GetString("label14.Text");
            // 
            // cmdEmailSetting
            // 
            this.cmdEmailSetting.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdEmailSetting.Location = new System.Drawing.Point(784, 140);
            this.cmdEmailSetting.Name = "cmdEmailSetting";
            this.cmdEmailSetting.Size = new System.Drawing.Size(122, 29);
            this.cmdEmailSetting.TabIndex = 63;
            this.cmdEmailSetting.Text = "&Compose Mail";
            this.cmdEmailSetting.UseVisualStyleBackColor = true;
            this.cmdEmailSetting.Click += new System.EventHandler(this.cmdEmailSetting_Click);
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.Location = new System.Drawing.Point(784, 174);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(122, 29);
            this.button2.TabIndex = 64;
            this.button2.Text = "&Send Mail";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // checksearch
            // 
            this.checksearch.AutoSize = true;
            this.checksearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checksearch.Location = new System.Drawing.Point(9, 15);
            this.checksearch.Name = "checksearch";
            this.checksearch.Size = new System.Drawing.Size(145, 17);
            this.checksearch.TabIndex = 65;
            this.checksearch.Text = "Customer Data Filter ";
            this.checksearch.UseVisualStyleBackColor = true;
            // 
            // frmFilter
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.ClientSize = new System.Drawing.Size(1028, 565);
            this.Controls.Add(this.checksearch);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.cmdEmailSetting);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.cmdExit);
            this.Controls.Add(this.cboRecThrough);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.cboProuct);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.cbofirm);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.cboCountry);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.cboState);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.cmdExport);
            this.Controls.Add(this.to_date);
            this.Controls.Add(this.Date_from);
            this.Controls.Add(this.cmdView);
            this.Controls.Add(this.cboApp);
            this.Controls.Add(this.cboStatus);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.cbocustmer);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cboQty);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cboEnq);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dgv);
            this.MaximizeBox = false;
            this.Name = "frmFilter";
            this.Text = "Data Filtering";
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cboEnq;
        private System.Windows.Forms.ComboBox cboQty;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cbocustmer;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cboStatus;
        private System.Windows.Forms.ComboBox cboApp;
        private System.Windows.Forms.Button cmdView;
        private System.Windows.Forms.MaskedTextBox Date_from;
        private System.Windows.Forms.MaskedTextBox to_date;
        private System.Windows.Forms.Button cmdExport;
        private System.Windows.Forms.ComboBox cboState;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cboCountry;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox cbofirm;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox cboProuct;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox cboRecThrough;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Button cmdExit;
        private System.Windows.Forms.ComboBox cboMonth;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Button cmdOrderList;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Button cmdEmailSetting;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.CheckBox checksearch;
    }
}
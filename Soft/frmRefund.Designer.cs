namespace Soft
{
    partial class frmRefund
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.txtpan = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.txtGST_billto = new System.Windows.Forms.TextBox();
            this.txtStateCode_billto = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.txtState_billto = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtAddress_billto = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.txtpName = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtVDate = new System.Windows.Forms.DateTimePicker();
            this.label5 = new System.Windows.Forms.Label();
            this.txtInvNo = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtRNo = new System.Windows.Forms.TextBox();
            this.cboReverseCh = new System.Windows.Forms.ComboBox();
            this.label28 = new System.Windows.Forms.Label();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.label32 = new System.Windows.Forms.Label();
            this.label30 = new System.Windows.Forms.Label();
            this.txtTotalValue = new System.Windows.Forms.TextBox();
            this.txtroundoff = new System.Windows.Forms.TextBox();
            this.check_IGST = new System.Windows.Forms.CheckBox();
            this.label24 = new System.Windows.Forms.Label();
            this.label25 = new System.Windows.Forms.Label();
            this.txtTaxAmt_GST = new System.Windows.Forms.TextBox();
            this.label26 = new System.Windows.Forms.Label();
            this.txtTAmt_AfterTax = new System.Windows.Forms.TextBox();
            this.label23 = new System.Windows.Forms.Label();
            this.txtAmt_SGST = new System.Windows.Forms.TextBox();
            this.txtAmt_IGST = new System.Windows.Forms.TextBox();
            this.label21 = new System.Windows.Forms.Label();
            this.txtTAmt_BeforTax = new System.Windows.Forms.TextBox();
            this.label22 = new System.Windows.Forms.Label();
            this.txtAmt_CGST = new System.Windows.Forms.TextBox();
            this.cmdDelete = new System.Windows.Forms.Button();
            this.cmdPrint = new System.Windows.Forms.Button();
            this.cmdExit = new System.Windows.Forms.Button();
            this.cmdRef = new System.Windows.Forms.Button();
            this.cmdSave = new System.Windows.Forms.Button();
            this.txtwords = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();
            // 
            // txtpan
            // 
            this.txtpan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtpan.Location = new System.Drawing.Point(259, 106);
            this.txtpan.MaxLength = 50;
            this.txtpan.Name = "txtpan";
            this.txtpan.Size = new System.Drawing.Size(137, 20);
            this.txtpan.TabIndex = 5;
            this.txtpan.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtpan_KeyDown);
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(5, 108);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(53, 13);
            this.label15.TabIndex = 292;
            this.label15.Text = "GSTIN :";
            // 
            // txtGST_billto
            // 
            this.txtGST_billto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGST_billto.Location = new System.Drawing.Point(98, 107);
            this.txtGST_billto.MaxLength = 50;
            this.txtGST_billto.Name = "txtGST_billto";
            this.txtGST_billto.Size = new System.Drawing.Size(156, 20);
            this.txtGST_billto.TabIndex = 4;
            this.txtGST_billto.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtGST_billto_KeyDown);
            // 
            // txtStateCode_billto
            // 
            this.txtStateCode_billto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtStateCode_billto.Location = new System.Drawing.Point(334, 132);
            this.txtStateCode_billto.MaxLength = 50;
            this.txtStateCode_billto.Name = "txtStateCode_billto";
            this.txtStateCode_billto.Size = new System.Drawing.Size(62, 20);
            this.txtStateCode_billto.TabIndex = 7;
            this.txtStateCode_billto.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtStateCode_billto_KeyDown);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(254, 134);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(78, 13);
            this.label13.TabIndex = 291;
            this.label13.Text = "State Code :";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(5, 130);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(45, 13);
            this.label14.TabIndex = 290;
            this.label14.Text = "State :";
            // 
            // txtState_billto
            // 
            this.txtState_billto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtState_billto.Location = new System.Drawing.Point(98, 132);
            this.txtState_billto.MaxLength = 50;
            this.txtState_billto.Name = "txtState_billto";
            this.txtState_billto.Size = new System.Drawing.Size(156, 20);
            this.txtState_billto.TabIndex = 6;
            this.txtState_billto.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtState_billto_KeyDown);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(5, 84);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(60, 13);
            this.label11.TabIndex = 289;
            this.label11.Text = "Address :";
            // 
            // txtAddress_billto
            // 
            this.txtAddress_billto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAddress_billto.Location = new System.Drawing.Point(98, 82);
            this.txtAddress_billto.MaxLength = 50;
            this.txtAddress_billto.Name = "txtAddress_billto";
            this.txtAddress_billto.Size = new System.Drawing.Size(299, 20);
            this.txtAddress_billto.TabIndex = 3;
            this.txtAddress_billto.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtAddress_billto_KeyDown);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(5, 60);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(51, 13);
            this.label12.TabIndex = 288;
            this.label12.Text = "Name  :";
            // 
            // txtpName
            // 
            this.txtpName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtpName.Location = new System.Drawing.Point(98, 58);
            this.txtpName.MaxLength = 50;
            this.txtpName.Name = "txtpName";
            this.txtpName.Size = new System.Drawing.Size(299, 20);
            this.txtpName.TabIndex = 2;
            this.txtpName.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtpName_KeyDown);
            this.txtpName.Leave += new System.EventHandler(this.txtpName_Leave);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.PeachPuff;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(9, -1);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(441, 20);
            this.label9.TabIndex = 298;
            this.label9.Text = "                              Details of Receiver                          ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(185, 32);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(46, 13);
            this.label2.TabIndex = 301;
            this.label2.Text = "Date  :";
            // 
            // txtVDate
            // 
            this.txtVDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.txtVDate.Location = new System.Drawing.Point(297, 28);
            this.txtVDate.Name = "txtVDate";
            this.txtVDate.Size = new System.Drawing.Size(85, 20);
            this.txtVDate.TabIndex = 1;
            this.txtVDate.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtVDate_KeyDown);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(6, 29);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(82, 13);
            this.label5.TabIndex = 300;
            this.label5.Text = "Voucher No :";
            // 
            // txtInvNo
            // 
            this.txtInvNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtInvNo.Location = new System.Drawing.Point(97, 28);
            this.txtInvNo.MaxLength = 50;
            this.txtInvNo.Name = "txtInvNo";
            this.txtInvNo.Size = new System.Drawing.Size(84, 20);
            this.txtInvNo.TabIndex = 0;
            this.txtInvNo.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtInvNo_KeyDown);
            this.txtInvNo.Leave += new System.EventHandler(this.txtInvNo_Leave);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(438, 80);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(125, 13);
            this.label1.TabIndex = 303;
            this.label1.Text = "Against Receipt No :";
            this.label1.Visible = false;
            // 
            // txtRNo
            // 
            this.txtRNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRNo.Location = new System.Drawing.Point(568, 77);
            this.txtRNo.MaxLength = 50;
            this.txtRNo.Name = "txtRNo";
            this.txtRNo.Size = new System.Drawing.Size(66, 20);
            this.txtRNo.TabIndex = 9;
            this.txtRNo.Visible = false;
            this.txtRNo.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtRNo_KeyDown);
            // 
            // cboReverseCh
            // 
            this.cboReverseCh.FormattingEnabled = true;
            this.cboReverseCh.Items.AddRange(new object[] {
            "No",
            "Yes"});
            this.cboReverseCh.Location = new System.Drawing.Point(550, 50);
            this.cboReverseCh.Name = "cboReverseCh";
            this.cboReverseCh.Size = new System.Drawing.Size(84, 21);
            this.cboReverseCh.TabIndex = 8;
            this.cboReverseCh.Text = "No";
            this.cboReverseCh.Visible = false;
            this.cboReverseCh.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cboReverseCh_KeyDown);
            // 
            // label28
            // 
            this.label28.AutoSize = true;
            this.label28.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label28.Location = new System.Drawing.Point(438, 53);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(110, 13);
            this.label28.TabIndex = 305;
            this.label28.Text = "Reverse Charge  :";
            this.label28.Visible = false;
            // 
            // dgv
            // 
            this.dgv.BackgroundColor = System.Drawing.Color.Honeydew;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv.DefaultCellStyle = dataGridViewCellStyle4;
            this.dgv.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnKeystroke;
            this.dgv.Location = new System.Drawing.Point(6, 174);
            this.dgv.Name = "dgv";
            this.dgv.Size = new System.Drawing.Size(880, 235);
            this.dgv.TabIndex = 10;
            this.dgv.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellEndEdit);
            this.dgv.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgv_KeyDown);
            // 
            // label32
            // 
            this.label32.AutoSize = true;
            this.label32.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label32.Location = new System.Drawing.Point(616, 556);
            this.label32.Name = "label32";
            this.label32.Size = new System.Drawing.Size(71, 13);
            this.label32.TabIndex = 326;
            this.label32.Text = "Round off :";
            // 
            // label30
            // 
            this.label30.AutoSize = true;
            this.label30.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label30.Location = new System.Drawing.Point(614, 525);
            this.label30.Name = "label30";
            this.label30.Size = new System.Drawing.Size(80, 13);
            this.label30.TabIndex = 324;
            this.label30.Text = "Total Value :";
            // 
            // txtTotalValue
            // 
            this.txtTotalValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTotalValue.Location = new System.Drawing.Point(766, 527);
            this.txtTotalValue.MaxLength = 50;
            this.txtTotalValue.Name = "txtTotalValue";
            this.txtTotalValue.Size = new System.Drawing.Size(88, 20);
            this.txtTotalValue.TabIndex = 322;
            this.txtTotalValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtroundoff
            // 
            this.txtroundoff.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtroundoff.Location = new System.Drawing.Point(766, 554);
            this.txtroundoff.MaxLength = 50;
            this.txtroundoff.Name = "txtroundoff";
            this.txtroundoff.Size = new System.Drawing.Size(88, 20);
            this.txtroundoff.TabIndex = 325;
            this.txtroundoff.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // check_IGST
            // 
            this.check_IGST.AutoSize = true;
            this.check_IGST.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.check_IGST.Location = new System.Drawing.Point(653, 479);
            this.check_IGST.Name = "check_IGST";
            this.check_IGST.Size = new System.Drawing.Size(55, 17);
            this.check_IGST.TabIndex = 320;
            this.check_IGST.Text = "IGST";
            this.check_IGST.UseVisualStyleBackColor = true;
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label24.Location = new System.Drawing.Point(615, 481);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(41, 13);
            this.label24.TabIndex = 319;
            this.label24.Text = "Add : ";
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label25.Location = new System.Drawing.Point(614, 502);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(111, 13);
            this.label25.TabIndex = 318;
            this.label25.Text = "Tax Amount : GST";
            // 
            // txtTaxAmt_GST
            // 
            this.txtTaxAmt_GST.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTaxAmt_GST.Location = new System.Drawing.Point(766, 505);
            this.txtTaxAmt_GST.MaxLength = 50;
            this.txtTaxAmt_GST.Name = "txtTaxAmt_GST";
            this.txtTaxAmt_GST.Size = new System.Drawing.Size(88, 20);
            this.txtTaxAmt_GST.TabIndex = 317;
            this.txtTaxAmt_GST.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label26.Location = new System.Drawing.Point(614, 577);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(150, 13);
            this.label26.TabIndex = 316;
            this.label26.Text = "Total Amount After Tax  :";
            // 
            // txtTAmt_AfterTax
            // 
            this.txtTAmt_AfterTax.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTAmt_AfterTax.Location = new System.Drawing.Point(766, 575);
            this.txtTAmt_AfterTax.MaxLength = 50;
            this.txtTAmt_AfterTax.Name = "txtTAmt_AfterTax";
            this.txtTAmt_AfterTax.Size = new System.Drawing.Size(88, 20);
            this.txtTAmt_AfterTax.TabIndex = 315;
            this.txtTAmt_AfterTax.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label23.Location = new System.Drawing.Point(615, 458);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(74, 13);
            this.label23.TabIndex = 314;
            this.label23.Text = "Add : SGST";
            // 
            // txtAmt_SGST
            // 
            this.txtAmt_SGST.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAmt_SGST.Location = new System.Drawing.Point(766, 461);
            this.txtAmt_SGST.MaxLength = 50;
            this.txtAmt_SGST.Name = "txtAmt_SGST";
            this.txtAmt_SGST.Size = new System.Drawing.Size(89, 20);
            this.txtAmt_SGST.TabIndex = 313;
            this.txtAmt_SGST.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtAmt_IGST
            // 
            this.txtAmt_IGST.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAmt_IGST.Location = new System.Drawing.Point(766, 483);
            this.txtAmt_IGST.MaxLength = 50;
            this.txtAmt_IGST.Name = "txtAmt_IGST";
            this.txtAmt_IGST.Size = new System.Drawing.Size(88, 20);
            this.txtAmt_IGST.TabIndex = 312;
            this.txtAmt_IGST.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label21.Location = new System.Drawing.Point(615, 417);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(148, 13);
            this.label21.TabIndex = 311;
            this.label21.Text = "Total Amount Before Tax";
            // 
            // txtTAmt_BeforTax
            // 
            this.txtTAmt_BeforTax.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTAmt_BeforTax.Location = new System.Drawing.Point(766, 417);
            this.txtTAmt_BeforTax.MaxLength = 50;
            this.txtTAmt_BeforTax.Name = "txtTAmt_BeforTax";
            this.txtTAmt_BeforTax.Size = new System.Drawing.Size(90, 20);
            this.txtTAmt_BeforTax.TabIndex = 310;
            this.txtTAmt_BeforTax.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label22.Location = new System.Drawing.Point(615, 438);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(74, 13);
            this.label22.TabIndex = 309;
            this.label22.Text = "Add : CGST";
            // 
            // txtAmt_CGST
            // 
            this.txtAmt_CGST.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAmt_CGST.Location = new System.Drawing.Point(766, 439);
            this.txtAmt_CGST.MaxLength = 50;
            this.txtAmt_CGST.Name = "txtAmt_CGST";
            this.txtAmt_CGST.Size = new System.Drawing.Size(90, 20);
            this.txtAmt_CGST.TabIndex = 308;
            this.txtAmt_CGST.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // cmdDelete
            // 
            this.cmdDelete.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.cmdDelete.Location = new System.Drawing.Point(358, 545);
            this.cmdDelete.Name = "cmdDelete";
            this.cmdDelete.Size = new System.Drawing.Size(82, 43);
            this.cmdDelete.TabIndex = 14;
            this.cmdDelete.Text = "&Delete";
            this.cmdDelete.UseVisualStyleBackColor = false;
            this.cmdDelete.Visible = false;
            // 
            // cmdPrint
            // 
            this.cmdPrint.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.cmdPrint.Location = new System.Drawing.Point(186, 545);
            this.cmdPrint.Name = "cmdPrint";
            this.cmdPrint.Size = new System.Drawing.Size(82, 43);
            this.cmdPrint.TabIndex = 13;
            this.cmdPrint.Text = "&Print";
            this.cmdPrint.UseVisualStyleBackColor = false;
            this.cmdPrint.Click += new System.EventHandler(this.cmdPrint_Click);
            // 
            // cmdExit
            // 
            this.cmdExit.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.cmdExit.Location = new System.Drawing.Point(272, 545);
            this.cmdExit.Name = "cmdExit";
            this.cmdExit.Size = new System.Drawing.Size(82, 43);
            this.cmdExit.TabIndex = 16;
            this.cmdExit.Text = "&Exit";
            this.cmdExit.UseVisualStyleBackColor = false;
            this.cmdExit.Click += new System.EventHandler(this.cmdExit_Click);
            // 
            // cmdRef
            // 
            this.cmdRef.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.cmdRef.Location = new System.Drawing.Point(14, 545);
            this.cmdRef.Name = "cmdRef";
            this.cmdRef.Size = new System.Drawing.Size(82, 43);
            this.cmdRef.TabIndex = 15;
            this.cmdRef.Text = "&Refresh";
            this.cmdRef.UseVisualStyleBackColor = false;
            this.cmdRef.Click += new System.EventHandler(this.cmdRef_Click);
            // 
            // cmdSave
            // 
            this.cmdSave.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.cmdSave.Location = new System.Drawing.Point(100, 545);
            this.cmdSave.Name = "cmdSave";
            this.cmdSave.Size = new System.Drawing.Size(82, 43);
            this.cmdSave.TabIndex = 12;
            this.cmdSave.Text = "&Save";
            this.cmdSave.UseVisualStyleBackColor = false;
            this.cmdSave.Click += new System.EventHandler(this.cmdSave_Click);
            // 
            // txtwords
            // 
            this.txtwords.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtwords.Font = new System.Drawing.Font("Arial Narrow", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtwords.Location = new System.Drawing.Point(14, 474);
            this.txtwords.MaxLength = 50;
            this.txtwords.Name = "txtwords";
            this.txtwords.Size = new System.Drawing.Size(595, 18);
            this.txtwords.TabIndex = 327;
            // 
            // frmRefund
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(901, 628);
            this.Controls.Add(this.txtwords);
            this.Controls.Add(this.cmdDelete);
            this.Controls.Add(this.cmdPrint);
            this.Controls.Add(this.cmdExit);
            this.Controls.Add(this.cmdRef);
            this.Controls.Add(this.cmdSave);
            this.Controls.Add(this.label32);
            this.Controls.Add(this.label30);
            this.Controls.Add(this.txtTotalValue);
            this.Controls.Add(this.txtroundoff);
            this.Controls.Add(this.check_IGST);
            this.Controls.Add(this.label24);
            this.Controls.Add(this.label25);
            this.Controls.Add(this.txtTaxAmt_GST);
            this.Controls.Add(this.label26);
            this.Controls.Add(this.txtTAmt_AfterTax);
            this.Controls.Add(this.label23);
            this.Controls.Add(this.txtAmt_SGST);
            this.Controls.Add(this.txtAmt_IGST);
            this.Controls.Add(this.label21);
            this.Controls.Add(this.txtTAmt_BeforTax);
            this.Controls.Add(this.label22);
            this.Controls.Add(this.txtAmt_CGST);
            this.Controls.Add(this.dgv);
            this.Controls.Add(this.cboReverseCh);
            this.Controls.Add(this.label28);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtRNo);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtVDate);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtInvNo);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.txtpan);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.txtGST_billto);
            this.Controls.Add(this.txtStateCode_billto);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.txtState_billto);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.txtAddress_billto);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.txtpName);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MaximizeBox = false;
            this.Name = "frmRefund";
            this.Text = "Refund Voucher";
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtpan;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox txtGST_billto;
        private System.Windows.Forms.TextBox txtStateCode_billto;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtState_billto;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtAddress_billto;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtpName;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker txtVDate;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtInvNo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtRNo;
        private System.Windows.Forms.ComboBox cboReverseCh;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.Label label32;
        private System.Windows.Forms.Label label30;
        private System.Windows.Forms.TextBox txtTotalValue;
        private System.Windows.Forms.TextBox txtroundoff;
        private System.Windows.Forms.CheckBox check_IGST;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.TextBox txtTaxAmt_GST;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.TextBox txtTAmt_AfterTax;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.TextBox txtAmt_SGST;
        private System.Windows.Forms.TextBox txtAmt_IGST;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.TextBox txtTAmt_BeforTax;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.TextBox txtAmt_CGST;
        private System.Windows.Forms.Button cmdDelete;
        private System.Windows.Forms.Button cmdPrint;
        private System.Windows.Forms.Button cmdExit;
        private System.Windows.Forms.Button cmdRef;
        private System.Windows.Forms.Button cmdSave;
        private System.Windows.Forms.TextBox txtwords;
    }
}
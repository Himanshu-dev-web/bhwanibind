namespace Soft
{
    partial class frmPurchase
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPurchase));
            this.TAX1 = new System.Windows.Forms.CheckBox();
            this.TAX2 = new System.Windows.Forms.CheckBox();
            this.txtRate3 = new System.Windows.Forms.TextBox();
            this.txtRate1 = new System.Windows.Forms.TextBox();
            this.txtRate2 = new System.Windows.Forms.TextBox();
            this.txtTAXName1 = new System.Windows.Forms.TextBox();
            this.txtTAXName2 = new System.Windows.Forms.TextBox();
            this.txtTAXName3 = new System.Windows.Forms.TextBox();
            this.txttotal = new System.Windows.Forms.TextBox();
            this.txtAddress4_billto = new System.Windows.Forms.TextBox();
            this.txtAddress3_billto = new System.Windows.Forms.TextBox();
            this.txtAddress2_billto = new System.Windows.Forms.TextBox();
            this.txtrem = new System.Windows.Forms.TextBox();
            this.label34 = new System.Windows.Forms.Label();
            this.checkPV1 = new System.Windows.Forms.CheckBox();
            this.label32 = new System.Windows.Forms.Label();
            this.txtcartage = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.txtpan = new System.Windows.Forms.TextBox();
            this.label30 = new System.Windows.Forms.Label();
            this.txtTotalValue = new System.Windows.Forms.TextBox();
            this.label29 = new System.Windows.Forms.Label();
            this.txtroundoff = new System.Windows.Forms.TextBox();
            this.txtwords = new System.Windows.Forms.TextBox();
            this.cboinvtype = new System.Windows.Forms.ComboBox();
            this.label28 = new System.Windows.Forms.Label();
            this.lblBillDt = new System.Windows.Forms.Label();
            this.TAX3 = new System.Windows.Forms.CheckBox();
            this.cmdDelete = new System.Windows.Forms.Button();
            this.cmdPrint = new System.Windows.Forms.Button();
            this.cmdExit = new System.Windows.Forms.Button();
            this.cmdRef = new System.Windows.Forms.Button();
            this.cmdSave = new System.Windows.Forms.Button();
            this.label25 = new System.Windows.Forms.Label();
            this.txtTaxAmt_GST = new System.Windows.Forms.TextBox();
            this.label26 = new System.Windows.Forms.Label();
            this.txtTAmt_AfterTax = new System.Windows.Forms.TextBox();
            this.txtAmt_SGST = new System.Windows.Forms.TextBox();
            this.txtAmt_IGST = new System.Windows.Forms.TextBox();
            this.label21 = new System.Windows.Forms.Label();
            this.txtTAmt_BeforTax = new System.Windows.Forms.TextBox();
            this.txtAmt_CGST = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.txtGST_billto = new System.Windows.Forms.TextBox();
            this.txtStateCode_billto = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.txtState_billto = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtAddress_billto = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.txtName_billto = new System.Windows.Forms.TextBox();
            this.txtStateCode = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtCity = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtState = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtInvDate = new System.Windows.Forms.DateTimePicker();
            this.label5 = new System.Windows.Forms.Label();
            this.txtInvNo = new System.Windows.Forms.TextBox();
            this.cmdAttchedFile = new System.Windows.Forms.Button();
            this.txtpath = new System.Windows.Forms.TextBox();
            this.partyReorderList1 = new Soft.PartyReorderList();
            this.txtFilePath = new System.Windows.Forms.TextBox();
            this.cmdSearch = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.partyReorderList1)).BeginInit();
            this.SuspendLayout();
            // 
            // TAX1
            // 
            this.TAX1.AutoSize = true;
            this.TAX1.Checked = true;
            this.TAX1.CheckState = System.Windows.Forms.CheckState.Checked;
            this.TAX1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TAX1.Location = new System.Drawing.Point(224, 218);
            this.TAX1.Margin = new System.Windows.Forms.Padding(4);
            this.TAX1.Name = "TAX1";
            this.TAX1.Size = new System.Drawing.Size(18, 17);
            this.TAX1.TabIndex = 417;
            this.TAX1.UseVisualStyleBackColor = true;
            this.TAX1.CheckedChanged += new System.EventHandler(this.TAX1_CheckedChanged);
            // 
            // TAX2
            // 
            this.TAX2.AutoSize = true;
            this.TAX2.Checked = true;
            this.TAX2.CheckState = System.Windows.Forms.CheckState.Checked;
            this.TAX2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TAX2.Location = new System.Drawing.Point(224, 245);
            this.TAX2.Margin = new System.Windows.Forms.Padding(4);
            this.TAX2.Name = "TAX2";
            this.TAX2.Size = new System.Drawing.Size(18, 17);
            this.TAX2.TabIndex = 416;
            this.TAX2.UseVisualStyleBackColor = true;
            this.TAX2.CheckedChanged += new System.EventHandler(this.TAX2_CheckedChanged);
            // 
            // txtRate3
            // 
            this.txtRate3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRate3.Location = new System.Drawing.Point(357, 271);
            this.txtRate3.Margin = new System.Windows.Forms.Padding(4);
            this.txtRate3.MaxLength = 50;
            this.txtRate3.Name = "txtRate3";
            this.txtRate3.Size = new System.Drawing.Size(45, 22);
            this.txtRate3.TabIndex = 415;
            this.txtRate3.TextChanged += new System.EventHandler(this.txtRate3_TextChanged);
            // 
            // txtRate1
            // 
            this.txtRate1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRate1.Location = new System.Drawing.Point(357, 214);
            this.txtRate1.Margin = new System.Windows.Forms.Padding(4);
            this.txtRate1.MaxLength = 50;
            this.txtRate1.Name = "txtRate1";
            this.txtRate1.Size = new System.Drawing.Size(45, 22);
            this.txtRate1.TabIndex = 414;
            this.txtRate1.TextChanged += new System.EventHandler(this.txtRate1_TextChanged);
            // 
            // txtRate2
            // 
            this.txtRate2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRate2.Location = new System.Drawing.Point(357, 243);
            this.txtRate2.Margin = new System.Windows.Forms.Padding(4);
            this.txtRate2.MaxLength = 50;
            this.txtRate2.Name = "txtRate2";
            this.txtRate2.Size = new System.Drawing.Size(45, 22);
            this.txtRate2.TabIndex = 413;
            this.txtRate2.TextChanged += new System.EventHandler(this.txtRate2_TextChanged);
            // 
            // txtTAXName1
            // 
            this.txtTAXName1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTAXName1.Location = new System.Drawing.Point(248, 214);
            this.txtTAXName1.Margin = new System.Windows.Forms.Padding(4);
            this.txtTAXName1.MaxLength = 50;
            this.txtTAXName1.Name = "txtTAXName1";
            this.txtTAXName1.Size = new System.Drawing.Size(101, 22);
            this.txtTAXName1.TabIndex = 412;
            // 
            // txtTAXName2
            // 
            this.txtTAXName2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTAXName2.Location = new System.Drawing.Point(248, 241);
            this.txtTAXName2.Margin = new System.Windows.Forms.Padding(4);
            this.txtTAXName2.MaxLength = 50;
            this.txtTAXName2.Name = "txtTAXName2";
            this.txtTAXName2.Size = new System.Drawing.Size(101, 22);
            this.txtTAXName2.TabIndex = 411;
            // 
            // txtTAXName3
            // 
            this.txtTAXName3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTAXName3.Location = new System.Drawing.Point(248, 268);
            this.txtTAXName3.Margin = new System.Windows.Forms.Padding(4);
            this.txtTAXName3.MaxLength = 50;
            this.txtTAXName3.Name = "txtTAXName3";
            this.txtTAXName3.Size = new System.Drawing.Size(101, 22);
            this.txtTAXName3.TabIndex = 410;
            // 
            // txttotal
            // 
            this.txttotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txttotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txttotal.Location = new System.Drawing.Point(426, 187);
            this.txttotal.Margin = new System.Windows.Forms.Padding(4);
            this.txttotal.MaxLength = 50;
            this.txttotal.Name = "txttotal";
            this.txttotal.Size = new System.Drawing.Size(119, 24);
            this.txttotal.TabIndex = 408;
            this.txttotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txttotal.TextChanged += new System.EventHandler(this.txttotal_TextChanged);
            // 
            // txtAddress4_billto
            // 
            this.txtAddress4_billto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAddress4_billto.Enabled = false;
            this.txtAddress4_billto.Location = new System.Drawing.Point(511, 576);
            this.txtAddress4_billto.Margin = new System.Windows.Forms.Padding(4);
            this.txtAddress4_billto.MaxLength = 50;
            this.txtAddress4_billto.Name = "txtAddress4_billto";
            this.txtAddress4_billto.Size = new System.Drawing.Size(156, 22);
            this.txtAddress4_billto.TabIndex = 405;
            this.txtAddress4_billto.Visible = false;
            // 
            // txtAddress3_billto
            // 
            this.txtAddress3_billto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAddress3_billto.Enabled = false;
            this.txtAddress3_billto.Location = new System.Drawing.Point(420, 633);
            this.txtAddress3_billto.Margin = new System.Windows.Forms.Padding(4);
            this.txtAddress3_billto.MaxLength = 50;
            this.txtAddress3_billto.Name = "txtAddress3_billto";
            this.txtAddress3_billto.Size = new System.Drawing.Size(156, 22);
            this.txtAddress3_billto.TabIndex = 401;
            this.txtAddress3_billto.Visible = false;
            // 
            // txtAddress2_billto
            // 
            this.txtAddress2_billto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAddress2_billto.Enabled = false;
            this.txtAddress2_billto.Location = new System.Drawing.Point(498, 601);
            this.txtAddress2_billto.Margin = new System.Windows.Forms.Padding(4);
            this.txtAddress2_billto.MaxLength = 50;
            this.txtAddress2_billto.Name = "txtAddress2_billto";
            this.txtAddress2_billto.Size = new System.Drawing.Size(78, 22);
            this.txtAddress2_billto.TabIndex = 400;
            this.txtAddress2_billto.Visible = false;
            // 
            // txtrem
            // 
            this.txtrem.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtrem.Location = new System.Drawing.Point(128, 133);
            this.txtrem.Margin = new System.Windows.Forms.Padding(4);
            this.txtrem.MaxLength = 50;
            this.txtrem.Name = "txtrem";
            this.txtrem.Size = new System.Drawing.Size(159, 22);
            this.txtrem.TabIndex = 2;
            this.txtrem.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtrem_KeyDown);
            // 
            // label34
            // 
            this.label34.AutoSize = true;
            this.label34.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label34.Location = new System.Drawing.Point(212, 596);
            this.label34.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label34.Name = "label34";
            this.label34.Size = new System.Drawing.Size(81, 17);
            this.label34.TabIndex = 395;
            this.label34.Text = "Remarks :";
            this.label34.Visible = false;
            // 
            // checkPV1
            // 
            this.checkPV1.AutoSize = true;
            this.checkPV1.Checked = true;
            this.checkPV1.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkPV1.Location = new System.Drawing.Point(1488, 247);
            this.checkPV1.Margin = new System.Windows.Forms.Padding(4);
            this.checkPV1.Name = "checkPV1";
            this.checkPV1.Size = new System.Drawing.Size(92, 21);
            this.checkPV1.TabIndex = 394;
            this.checkPV1.Text = "Print View";
            this.checkPV1.UseVisualStyleBackColor = true;
            this.checkPV1.Visible = false;
            // 
            // label32
            // 
            this.label32.AutoSize = true;
            this.label32.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label32.Location = new System.Drawing.Point(229, 352);
            this.label32.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label32.Name = "label32";
            this.label32.Size = new System.Drawing.Size(89, 17);
            this.label32.TabIndex = 392;
            this.label32.Text = "Round off :";
            // 
            // txtcartage
            // 
            this.txtcartage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtcartage.Location = new System.Drawing.Point(466, 602);
            this.txtcartage.Margin = new System.Windows.Forms.Padding(4);
            this.txtcartage.MaxLength = 50;
            this.txtcartage.Name = "txtcartage";
            this.txtcartage.Size = new System.Drawing.Size(24, 22);
            this.txtcartage.TabIndex = 386;
            this.txtcartage.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtcartage.Visible = false;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.button1.Location = new System.Drawing.Point(372, 622);
            this.button1.Margin = new System.Windows.Forms.Padding(4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(17, 33);
            this.button1.TabIndex = 391;
            this.button1.Text = "&All Invoice Type Print";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Visible = false;
            // 
            // txtpan
            // 
            this.txtpan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtpan.Enabled = false;
            this.txtpan.Location = new System.Drawing.Point(1516, 160);
            this.txtpan.Margin = new System.Windows.Forms.Padding(4);
            this.txtpan.MaxLength = 50;
            this.txtpan.Name = "txtpan";
            this.txtpan.Size = new System.Drawing.Size(10, 22);
            this.txtpan.TabIndex = 388;
            // 
            // label30
            // 
            this.label30.AutoSize = true;
            this.label30.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label30.Location = new System.Drawing.Point(226, 325);
            this.label30.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label30.Name = "label30";
            this.label30.Size = new System.Drawing.Size(101, 17);
            this.label30.TabIndex = 387;
            this.label30.Text = "Total Value :";
            // 
            // txtTotalValue
            // 
            this.txtTotalValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTotalValue.Location = new System.Drawing.Point(429, 324);
            this.txtTotalValue.Margin = new System.Windows.Forms.Padding(4);
            this.txtTotalValue.MaxLength = 50;
            this.txtTotalValue.Name = "txtTotalValue";
            this.txtTotalValue.Size = new System.Drawing.Size(117, 22);
            this.txtTotalValue.TabIndex = 385;
            this.txtTotalValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label29
            // 
            this.label29.AutoSize = true;
            this.label29.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label29.Location = new System.Drawing.Point(327, 602);
            this.label29.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label29.Name = "label29";
            this.label29.Size = new System.Drawing.Size(131, 17);
            this.label29.TabIndex = 384;
            this.label29.Text = "Freight Cartage :";
            this.label29.Visible = false;
            // 
            // txtroundoff
            // 
            this.txtroundoff.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtroundoff.Location = new System.Drawing.Point(429, 350);
            this.txtroundoff.Margin = new System.Windows.Forms.Padding(4);
            this.txtroundoff.MaxLength = 50;
            this.txtroundoff.Name = "txtroundoff";
            this.txtroundoff.Size = new System.Drawing.Size(117, 22);
            this.txtroundoff.TabIndex = 389;
            this.txtroundoff.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtwords
            // 
            this.txtwords.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtwords.Font = new System.Drawing.Font("Arial Narrow", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtwords.Location = new System.Drawing.Point(315, 572);
            this.txtwords.Margin = new System.Windows.Forms.Padding(4);
            this.txtwords.MaxLength = 50;
            this.txtwords.Name = "txtwords";
            this.txtwords.Size = new System.Drawing.Size(164, 22);
            this.txtwords.TabIndex = 383;
            this.txtwords.Visible = false;
            // 
            // cboinvtype
            // 
            this.cboinvtype.FormattingEnabled = true;
            this.cboinvtype.Items.AddRange(new object[] {
            "Original for Receipient",
            "Duplicate for Supplier/Transporter",
            "Triplicate for Supplier"});
            this.cboinvtype.Location = new System.Drawing.Point(324, 626);
            this.cboinvtype.Margin = new System.Windows.Forms.Padding(4);
            this.cboinvtype.Name = "cboinvtype";
            this.cboinvtype.Size = new System.Drawing.Size(10, 24);
            this.cboinvtype.TabIndex = 382;
            this.cboinvtype.Text = "Original for Receipient";
            this.cboinvtype.Visible = false;
            // 
            // label28
            // 
            this.label28.AutoSize = true;
            this.label28.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label28.Location = new System.Drawing.Point(212, 629);
            this.label28.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(115, 17);
            this.label28.TabIndex = 381;
            this.label28.Text = "Invoice Type  :";
            this.label28.Visible = false;
            // 
            // lblBillDt
            // 
            this.lblBillDt.AutoSize = true;
            this.lblBillDt.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBillDt.Location = new System.Drawing.Point(304, 55);
            this.lblBillDt.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBillDt.Name = "lblBillDt";
            this.lblBillDt.Size = new System.Drawing.Size(0, 17);
            this.lblBillDt.TabIndex = 378;
            this.lblBillDt.Visible = false;
            // 
            // TAX3
            // 
            this.TAX3.AutoSize = true;
            this.TAX3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TAX3.Location = new System.Drawing.Point(224, 271);
            this.TAX3.Margin = new System.Windows.Forms.Padding(4);
            this.TAX3.Name = "TAX3";
            this.TAX3.Size = new System.Drawing.Size(18, 17);
            this.TAX3.TabIndex = 377;
            this.TAX3.UseVisualStyleBackColor = true;
            this.TAX3.CheckedChanged += new System.EventHandler(this.TAX3_CheckedChanged);
            // 
            // cmdDelete
            // 
            this.cmdDelete.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.cmdDelete.Location = new System.Drawing.Point(360, 455);
            this.cmdDelete.Margin = new System.Windows.Forms.Padding(4);
            this.cmdDelete.Name = "cmdDelete";
            this.cmdDelete.Size = new System.Drawing.Size(111, 53);
            this.cmdDelete.TabIndex = 376;
            this.cmdDelete.Text = "&Delete";
            this.cmdDelete.UseVisualStyleBackColor = false;
            this.cmdDelete.Click += new System.EventHandler(this.cmdDelete_Click);
            // 
            // cmdPrint
            // 
            this.cmdPrint.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.cmdPrint.Location = new System.Drawing.Point(244, 455);
            this.cmdPrint.Margin = new System.Windows.Forms.Padding(4);
            this.cmdPrint.Name = "cmdPrint";
            this.cmdPrint.Size = new System.Drawing.Size(112, 53);
            this.cmdPrint.TabIndex = 373;
            this.cmdPrint.Text = "&View Bill";
            this.cmdPrint.UseVisualStyleBackColor = false;
            this.cmdPrint.Click += new System.EventHandler(this.cmdPrint_Click);
            // 
            // cmdExit
            // 
            this.cmdExit.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.cmdExit.Location = new System.Drawing.Point(474, 456);
            this.cmdExit.Margin = new System.Windows.Forms.Padding(4);
            this.cmdExit.Name = "cmdExit";
            this.cmdExit.Size = new System.Drawing.Size(107, 53);
            this.cmdExit.TabIndex = 375;
            this.cmdExit.Text = "&Exit";
            this.cmdExit.UseVisualStyleBackColor = false;
            this.cmdExit.Click += new System.EventHandler(this.cmdExit_Click_1);
            // 
            // cmdRef
            // 
            this.cmdRef.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.cmdRef.Location = new System.Drawing.Point(9, 455);
            this.cmdRef.Margin = new System.Windows.Forms.Padding(4);
            this.cmdRef.Name = "cmdRef";
            this.cmdRef.Size = new System.Drawing.Size(115, 53);
            this.cmdRef.TabIndex = 374;
            this.cmdRef.Text = "&Refresh";
            this.cmdRef.UseVisualStyleBackColor = false;
            this.cmdRef.Click += new System.EventHandler(this.cmdRef_Click);
            // 
            // cmdSave
            // 
            this.cmdSave.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.cmdSave.Location = new System.Drawing.Point(128, 455);
            this.cmdSave.Margin = new System.Windows.Forms.Padding(4);
            this.cmdSave.Name = "cmdSave";
            this.cmdSave.Size = new System.Drawing.Size(113, 53);
            this.cmdSave.TabIndex = 372;
            this.cmdSave.Text = "&Save";
            this.cmdSave.UseVisualStyleBackColor = false;
            this.cmdSave.Click += new System.EventHandler(this.cmdSave_Click);
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label25.Location = new System.Drawing.Point(226, 302);
            this.label25.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(140, 17);
            this.label25.TabIndex = 360;
            this.label25.Text = "Tax Amount : GST";
            // 
            // txtTaxAmt_GST
            // 
            this.txtTaxAmt_GST.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTaxAmt_GST.Location = new System.Drawing.Point(429, 298);
            this.txtTaxAmt_GST.Margin = new System.Windows.Forms.Padding(4);
            this.txtTaxAmt_GST.MaxLength = 50;
            this.txtTaxAmt_GST.Name = "txtTaxAmt_GST";
            this.txtTaxAmt_GST.Size = new System.Drawing.Size(117, 22);
            this.txtTaxAmt_GST.TabIndex = 359;
            this.txtTaxAmt_GST.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label26.Location = new System.Drawing.Point(225, 379);
            this.label26.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(190, 17);
            this.label26.TabIndex = 358;
            this.label26.Text = "Total Amount After Tax  :";
            // 
            // txtTAmt_AfterTax
            // 
            this.txtTAmt_AfterTax.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTAmt_AfterTax.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTAmt_AfterTax.Location = new System.Drawing.Point(429, 376);
            this.txtTAmt_AfterTax.Margin = new System.Windows.Forms.Padding(4);
            this.txtTAmt_AfterTax.MaxLength = 50;
            this.txtTAmt_AfterTax.Name = "txtTAmt_AfterTax";
            this.txtTAmt_AfterTax.Size = new System.Drawing.Size(117, 24);
            this.txtTAmt_AfterTax.TabIndex = 357;
            this.txtTAmt_AfterTax.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtAmt_SGST
            // 
            this.txtAmt_SGST.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAmt_SGST.Location = new System.Drawing.Point(428, 246);
            this.txtAmt_SGST.Margin = new System.Windows.Forms.Padding(4);
            this.txtAmt_SGST.MaxLength = 50;
            this.txtAmt_SGST.Name = "txtAmt_SGST";
            this.txtAmt_SGST.Size = new System.Drawing.Size(118, 22);
            this.txtAmt_SGST.TabIndex = 356;
            this.txtAmt_SGST.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtAmt_IGST
            // 
            this.txtAmt_IGST.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAmt_IGST.Location = new System.Drawing.Point(429, 272);
            this.txtAmt_IGST.Margin = new System.Windows.Forms.Padding(4);
            this.txtAmt_IGST.MaxLength = 50;
            this.txtAmt_IGST.Name = "txtAmt_IGST";
            this.txtAmt_IGST.Size = new System.Drawing.Size(117, 22);
            this.txtAmt_IGST.TabIndex = 355;
            this.txtAmt_IGST.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label21.Location = new System.Drawing.Point(227, 189);
            this.label21.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(188, 17);
            this.label21.TabIndex = 354;
            this.label21.Text = "Total Amount Before Tax";
            // 
            // txtTAmt_BeforTax
            // 
            this.txtTAmt_BeforTax.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTAmt_BeforTax.Location = new System.Drawing.Point(553, 187);
            this.txtTAmt_BeforTax.Margin = new System.Windows.Forms.Padding(4);
            this.txtTAmt_BeforTax.MaxLength = 50;
            this.txtTAmt_BeforTax.Name = "txtTAmt_BeforTax";
            this.txtTAmt_BeforTax.Size = new System.Drawing.Size(46, 22);
            this.txtTAmt_BeforTax.TabIndex = 353;
            this.txtTAmt_BeforTax.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtTAmt_BeforTax.Visible = false;
            // 
            // txtAmt_CGST
            // 
            this.txtAmt_CGST.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAmt_CGST.Location = new System.Drawing.Point(426, 219);
            this.txtAmt_CGST.Margin = new System.Windows.Forms.Padding(4);
            this.txtAmt_CGST.MaxLength = 50;
            this.txtAmt_CGST.Name = "txtAmt_CGST";
            this.txtAmt_CGST.Size = new System.Drawing.Size(119, 22);
            this.txtAmt_CGST.TabIndex = 352;
            this.txtAmt_CGST.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(51, 598);
            this.label15.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(65, 17);
            this.label15.TabIndex = 345;
            this.label15.Text = "GSTIN :";
            this.label15.Visible = false;
            // 
            // txtGST_billto
            // 
            this.txtGST_billto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGST_billto.Enabled = false;
            this.txtGST_billto.Location = new System.Drawing.Point(180, 594);
            this.txtGST_billto.Margin = new System.Windows.Forms.Padding(4);
            this.txtGST_billto.MaxLength = 50;
            this.txtGST_billto.Name = "txtGST_billto";
            this.txtGST_billto.Size = new System.Drawing.Size(10, 22);
            this.txtGST_billto.TabIndex = 362;
            this.txtGST_billto.Visible = false;
            // 
            // txtStateCode_billto
            // 
            this.txtStateCode_billto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtStateCode_billto.Enabled = false;
            this.txtStateCode_billto.Location = new System.Drawing.Point(1612, 184);
            this.txtStateCode_billto.Margin = new System.Windows.Forms.Padding(4);
            this.txtStateCode_billto.MaxLength = 50;
            this.txtStateCode_billto.Name = "txtStateCode_billto";
            this.txtStateCode_billto.Size = new System.Drawing.Size(10, 22);
            this.txtStateCode_billto.TabIndex = 364;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(1508, 187);
            this.label13.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(98, 17);
            this.label13.TabIndex = 344;
            this.label13.Text = "State Code :";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(51, 621);
            this.label14.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(56, 17);
            this.label14.TabIndex = 343;
            this.label14.Text = "State :";
            this.label14.Visible = false;
            // 
            // txtState_billto
            // 
            this.txtState_billto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtState_billto.Location = new System.Drawing.Point(420, 133);
            this.txtState_billto.Margin = new System.Windows.Forms.Padding(4);
            this.txtState_billto.MaxLength = 30;
            this.txtState_billto.Name = "txtState_billto";
            this.txtState_billto.Size = new System.Drawing.Size(126, 22);
            this.txtState_billto.TabIndex = 3;
            this.txtState_billto.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtState_billto_KeyDown);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(22, 568);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(77, 17);
            this.label11.TabIndex = 342;
            this.label11.Text = "Address :";
            this.label11.Visible = false;
            // 
            // txtAddress_billto
            // 
            this.txtAddress_billto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAddress_billto.Location = new System.Drawing.Point(151, 561);
            this.txtAddress_billto.Margin = new System.Windows.Forms.Padding(4);
            this.txtAddress_billto.MaxLength = 50;
            this.txtAddress_billto.Name = "txtAddress_billto";
            this.txtAddress_billto.Size = new System.Drawing.Size(156, 22);
            this.txtAddress_billto.TabIndex = 361;
            this.txtAddress_billto.Visible = false;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(5, 162);
            this.label12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(64, 17);
            this.label12.TabIndex = 341;
            this.label12.Text = "Name  :";
            // 
            // txtName_billto
            // 
            this.txtName_billto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtName_billto.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtName_billto.Location = new System.Drawing.Point(129, 159);
            this.txtName_billto.Margin = new System.Windows.Forms.Padding(4);
            this.txtName_billto.MaxLength = 50;
            this.txtName_billto.Name = "txtName_billto";
            this.txtName_billto.Size = new System.Drawing.Size(417, 24);
            this.txtName_billto.TabIndex = 331;
            this.txtName_billto.TextChanged += new System.EventHandler(this.txtName_billto_TextChanged);
            this.txtName_billto.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtName_billto_KeyDown);
            // 
            // txtStateCode
            // 
            this.txtStateCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtStateCode.Enabled = false;
            this.txtStateCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtStateCode.Location = new System.Drawing.Point(420, 102);
            this.txtStateCode.Margin = new System.Windows.Forms.Padding(4);
            this.txtStateCode.MaxLength = 50;
            this.txtStateCode.Name = "txtStateCode";
            this.txtStateCode.Size = new System.Drawing.Size(125, 24);
            this.txtStateCode.TabIndex = 369;
            this.txtStateCode.Text = "09";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(305, 102);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(98, 17);
            this.label3.TabIndex = 336;
            this.label3.Text = "State Code :";
            // 
            // txtCity
            // 
            this.txtCity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCity.Location = new System.Drawing.Point(96, 102);
            this.txtCity.Margin = new System.Windows.Forms.Padding(4);
            this.txtCity.MaxLength = 50;
            this.txtCity.Name = "txtCity";
            this.txtCity.Size = new System.Drawing.Size(31, 22);
            this.txtCity.TabIndex = 370;
            this.txtCity.Visible = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(5, 105);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 17);
            this.label1.TabIndex = 335;
            this.label1.Text = "State :";
            // 
            // txtState
            // 
            this.txtState.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtState.Enabled = false;
            this.txtState.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtState.Location = new System.Drawing.Point(129, 102);
            this.txtState.Margin = new System.Windows.Forms.Padding(4);
            this.txtState.MaxLength = 50;
            this.txtState.Name = "txtState";
            this.txtState.Size = new System.Drawing.Size(174, 24);
            this.txtState.TabIndex = 326;
            this.txtState.Text = "UTTAR PRADESH";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(5, 73);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(113, 17);
            this.label2.TabIndex = 334;
            this.label2.Text = "Invoice Date  :";
            // 
            // txtInvDate
            // 
            this.txtInvDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtInvDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.txtInvDate.Location = new System.Drawing.Point(129, 71);
            this.txtInvDate.Margin = new System.Windows.Forms.Padding(4);
            this.txtInvDate.Name = "txtInvDate";
            this.txtInvDate.Size = new System.Drawing.Size(113, 24);
            this.txtInvDate.TabIndex = 1;
            this.txtInvDate.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtInvDate_KeyDown);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(5, 35);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(64, 17);
            this.label5.TabIndex = 333;
            this.label5.Text = "Sr. No :";
            // 
            // txtInvNo
            // 
            this.txtInvNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtInvNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtInvNo.Location = new System.Drawing.Point(129, 32);
            this.txtInvNo.Margin = new System.Windows.Forms.Padding(4);
            this.txtInvNo.MaxLength = 50;
            this.txtInvNo.Name = "txtInvNo";
            this.txtInvNo.Size = new System.Drawing.Size(109, 24);
            this.txtInvNo.TabIndex = 0;
            this.txtInvNo.TextChanged += new System.EventHandler(this.txtInvNo_TextChanged);
            this.txtInvNo.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtInvNo_KeyDown_1);
            // 
            // cmdAttchedFile
            // 
            this.cmdAttchedFile.Location = new System.Drawing.Point(709, 461);
            this.cmdAttchedFile.Name = "cmdAttchedFile";
            this.cmdAttchedFile.Size = new System.Drawing.Size(173, 40);
            this.cmdAttchedFile.TabIndex = 418;
            this.cmdAttchedFile.Text = "Attached Bill";
            this.cmdAttchedFile.UseVisualStyleBackColor = true;
            this.cmdAttchedFile.Click += new System.EventHandler(this.cmdAttchedFile_Click);
            // 
            // txtpath
            // 
            this.txtpath.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtpath.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtpath.Location = new System.Drawing.Point(889, 469);
            this.txtpath.Margin = new System.Windows.Forms.Padding(4);
            this.txtpath.MaxLength = 50;
            this.txtpath.Name = "txtpath";
            this.txtpath.Size = new System.Drawing.Size(354, 24);
            this.txtpath.TabIndex = 419;
            // 
            // partyReorderList1
            // 
            this.partyReorderList1.DataSetName = "PartyReorderList";
            this.partyReorderList1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // txtFilePath
            // 
            this.txtFilePath.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFilePath.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFilePath.Location = new System.Drawing.Point(13, 423);
            this.txtFilePath.Margin = new System.Windows.Forms.Padding(4);
            this.txtFilePath.MaxLength = 50;
            this.txtFilePath.Name = "txtFilePath";
            this.txtFilePath.Size = new System.Drawing.Size(533, 24);
            this.txtFilePath.TabIndex = 420;
            this.txtFilePath.Visible = false;
            // 
            // cmdSearch
            // 
            this.cmdSearch.BackColor = System.Drawing.Color.White;
            this.cmdSearch.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdSearch.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdSearch.ForeColor = System.Drawing.Color.Black;
            this.cmdSearch.Image = ((System.Drawing.Image)(resources.GetObject("cmdSearch.Image")));
            this.cmdSearch.Location = new System.Drawing.Point(251, 20);
            this.cmdSearch.Name = "cmdSearch";
            this.cmdSearch.Size = new System.Drawing.Size(98, 52);
            this.cmdSearch.TabIndex = 431;
            this.cmdSearch.Text = "S&earch";
            this.cmdSearch.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.cmdSearch.UseVisualStyleBackColor = false;
            this.cmdSearch.Click += new System.EventHandler(this.cmdSearch_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(5, 133);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(65, 17);
            this.label4.TabIndex = 432;
            this.label4.Text = "Bill No :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(304, 135);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(92, 17);
            this.label6.TabIndex = 433;
            this.label6.Text = "HSN Code :";
            // 
            // frmPurchase
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1466, 813);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.cmdSearch);
            this.Controls.Add(this.txtFilePath);
            this.Controls.Add(this.txtpath);
            this.Controls.Add(this.cmdAttchedFile);
            this.Controls.Add(this.TAX1);
            this.Controls.Add(this.TAX2);
            this.Controls.Add(this.txtRate3);
            this.Controls.Add(this.txtRate1);
            this.Controls.Add(this.txtRate2);
            this.Controls.Add(this.txtTAXName1);
            this.Controls.Add(this.txtTAXName2);
            this.Controls.Add(this.txtTAXName3);
            this.Controls.Add(this.txttotal);
            this.Controls.Add(this.txtAddress4_billto);
            this.Controls.Add(this.txtAddress3_billto);
            this.Controls.Add(this.txtAddress2_billto);
            this.Controls.Add(this.txtrem);
            this.Controls.Add(this.label34);
            this.Controls.Add(this.checkPV1);
            this.Controls.Add(this.label32);
            this.Controls.Add(this.txtcartage);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.txtpan);
            this.Controls.Add(this.label30);
            this.Controls.Add(this.txtTotalValue);
            this.Controls.Add(this.label29);
            this.Controls.Add(this.txtroundoff);
            this.Controls.Add(this.txtwords);
            this.Controls.Add(this.cboinvtype);
            this.Controls.Add(this.label28);
            this.Controls.Add(this.lblBillDt);
            this.Controls.Add(this.TAX3);
            this.Controls.Add(this.cmdDelete);
            this.Controls.Add(this.cmdPrint);
            this.Controls.Add(this.cmdExit);
            this.Controls.Add(this.cmdRef);
            this.Controls.Add(this.cmdSave);
            this.Controls.Add(this.label25);
            this.Controls.Add(this.txtTaxAmt_GST);
            this.Controls.Add(this.label26);
            this.Controls.Add(this.txtTAmt_AfterTax);
            this.Controls.Add(this.txtAmt_SGST);
            this.Controls.Add(this.txtAmt_IGST);
            this.Controls.Add(this.label21);
            this.Controls.Add(this.txtTAmt_BeforTax);
            this.Controls.Add(this.txtAmt_CGST);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.txtGST_billto);
            this.Controls.Add(this.txtStateCode_billto);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.txtState_billto);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.txtAddress_billto);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.txtName_billto);
            this.Controls.Add(this.txtStateCode);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtCity);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtState);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtInvDate);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtInvNo);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "frmPurchase";
            this.Text = "Purchase Form";
            ((System.ComponentModel.ISupportInitialize)(this.partyReorderList1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.CheckBox TAX1;
        private System.Windows.Forms.CheckBox TAX2;
        private System.Windows.Forms.TextBox txtRate3;
        private System.Windows.Forms.TextBox txtRate1;
        private System.Windows.Forms.TextBox txtRate2;
        private System.Windows.Forms.TextBox txtTAXName1;
        private System.Windows.Forms.TextBox txtTAXName2;
        private System.Windows.Forms.TextBox txtTAXName3;
        private System.Windows.Forms.TextBox txttotal;
        private System.Windows.Forms.TextBox txtAddress4_billto;
        private System.Windows.Forms.TextBox txtAddress3_billto;
        private System.Windows.Forms.TextBox txtAddress2_billto;
        private System.Windows.Forms.TextBox txtrem;
        private System.Windows.Forms.Label label34;
        private System.Windows.Forms.CheckBox checkPV1;
        private System.Windows.Forms.Label label32;
        private System.Windows.Forms.TextBox txtcartage;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox txtpan;
        private System.Windows.Forms.Label label30;
        private System.Windows.Forms.TextBox txtTotalValue;
        private System.Windows.Forms.Label label29;
        private System.Windows.Forms.TextBox txtroundoff;
        private System.Windows.Forms.TextBox txtwords;
        private System.Windows.Forms.ComboBox cboinvtype;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.Label lblBillDt;
        private System.Windows.Forms.CheckBox TAX3;
        private System.Windows.Forms.Button cmdDelete;
        private System.Windows.Forms.Button cmdPrint;
        private System.Windows.Forms.Button cmdExit;
        private System.Windows.Forms.Button cmdRef;
        private System.Windows.Forms.Button cmdSave;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.TextBox txtTaxAmt_GST;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.TextBox txtTAmt_AfterTax;
        private System.Windows.Forms.TextBox txtAmt_SGST;
        private System.Windows.Forms.TextBox txtAmt_IGST;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.TextBox txtTAmt_BeforTax;
        private System.Windows.Forms.TextBox txtAmt_CGST;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox txtGST_billto;
        private System.Windows.Forms.TextBox txtStateCode_billto;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtState_billto;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtAddress_billto;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtName_billto;
        private System.Windows.Forms.TextBox txtStateCode;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtCity;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtState;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker txtInvDate;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtInvNo;
        private System.Windows.Forms.Button cmdAttchedFile;
        private System.Windows.Forms.TextBox txtpath;
        private PartyReorderList partyReorderList1;
        private System.Windows.Forms.TextBox txtFilePath;
        private System.Windows.Forms.Button cmdSearch;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label6;
    }
}
namespace Soft
{
    partial class frmChallan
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
            this.txtpan = new System.Windows.Forms.TextBox();
            this.label30 = new System.Windows.Forms.Label();
            this.txtTotalValue = new System.Windows.Forms.TextBox();
            this.label29 = new System.Windows.Forms.Label();
            this.txtroundoff = new System.Windows.Forms.TextBox();
            this.txtwords = new System.Windows.Forms.TextBox();
            this.cboinvtype = new System.Windows.Forms.ComboBox();
            this.label28 = new System.Windows.Forms.Label();
            this.txtQty = new System.Windows.Forms.TextBox();
            this.label27 = new System.Windows.Forms.Label();
            this.lblBillDt = new System.Windows.Forms.Label();
            this.check_IGST = new System.Windows.Forms.CheckBox();
            this.cmdDelete = new System.Windows.Forms.Button();
            this.cmdPrint = new System.Windows.Forms.Button();
            this.cmdExit = new System.Windows.Forms.Button();
            this.cmdRef = new System.Windows.Forms.Button();
            this.cmdSave = new System.Windows.Forms.Button();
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
            this.dgv = new System.Windows.Forms.DataGridView();
            this.label16 = new System.Windows.Forms.Label();
            this.txtGST_Shippto = new System.Windows.Forms.TextBox();
            this.txtStateCode_shippto = new System.Windows.Forms.TextBox();
            this.label17 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.txtState_shippto = new System.Windows.Forms.TextBox();
            this.label19 = new System.Windows.Forms.Label();
            this.txtAddress_Shippto = new System.Windows.Forms.TextBox();
            this.label20 = new System.Windows.Forms.Label();
            this.txtName_Shippto = new System.Windows.Forms.TextBox();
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
            this.label10 = new System.Windows.Forms.Label();
            this.txtDateSupply = new System.Windows.Forms.MaskedTextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtPlaceofSupply = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtVehicle = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtTransMode = new System.Windows.Forms.TextBox();
            this.txtStateCode = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtCity = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtState = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtInvDate = new System.Windows.Forms.DateTimePicker();
            this.label5 = new System.Windows.Forms.Label();
            this.txtInvNo = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();
            // 
            // txtpan
            // 
            this.txtpan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtpan.Location = new System.Drawing.Point(261, 182);
            this.txtpan.MaxLength = 50;
            this.txtpan.Name = "txtpan";
            this.txtpan.Size = new System.Drawing.Size(139, 20);
            this.txtpan.TabIndex = 356;
            // 
            // label30
            // 
            this.label30.AutoSize = true;
            this.label30.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label30.Location = new System.Drawing.Point(737, 542);
            this.label30.Name = "label30";
            this.label30.Size = new System.Drawing.Size(80, 13);
            this.label30.TabIndex = 355;
            this.label30.Text = "Total Value :";
            this.label30.Visible = false;
            // 
            // txtTotalValue
            // 
            this.txtTotalValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTotalValue.Location = new System.Drawing.Point(889, 541);
            this.txtTotalValue.MaxLength = 50;
            this.txtTotalValue.Name = "txtTotalValue";
            this.txtTotalValue.Size = new System.Drawing.Size(88, 20);
            this.txtTotalValue.TabIndex = 354;
            this.txtTotalValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtTotalValue.Visible = false;
            // 
            // label29
            // 
            this.label29.AutoSize = true;
            this.label29.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label29.Location = new System.Drawing.Point(737, 564);
            this.label29.Name = "label29";
            this.label29.Size = new System.Drawing.Size(71, 13);
            this.label29.TabIndex = 353;
            this.label29.Text = "Round off :";
            this.label29.Visible = false;
            // 
            // txtroundoff
            // 
            this.txtroundoff.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtroundoff.Location = new System.Drawing.Point(889, 563);
            this.txtroundoff.MaxLength = 50;
            this.txtroundoff.Name = "txtroundoff";
            this.txtroundoff.Size = new System.Drawing.Size(88, 20);
            this.txtroundoff.TabIndex = 332;
            this.txtroundoff.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtroundoff.Visible = false;
            // 
            // txtwords
            // 
            this.txtwords.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtwords.Font = new System.Drawing.Font("Arial Narrow", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtwords.Location = new System.Drawing.Point(16, 507);
            this.txtwords.MaxLength = 50;
            this.txtwords.Name = "txtwords";
            this.txtwords.Size = new System.Drawing.Size(716, 18);
            this.txtwords.TabIndex = 352;
            // 
            // cboinvtype
            // 
            this.cboinvtype.FormattingEnabled = true;
            this.cboinvtype.Items.AddRange(new object[] {
            "Original for Receipient",
            "Duplicate for Supplier/Transporter",
            "Triplicate for Supplier"});
            this.cboinvtype.Location = new System.Drawing.Point(97, 466);
            this.cboinvtype.Name = "cboinvtype";
            this.cboinvtype.Size = new System.Drawing.Size(145, 21);
            this.cboinvtype.TabIndex = 351;
            // 
            // label28
            // 
            this.label28.AutoSize = true;
            this.label28.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label28.Location = new System.Drawing.Point(13, 469);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(93, 13);
            this.label28.TabIndex = 350;
            this.label28.Text = "Invoice Type  :";
            // 
            // txtQty
            // 
            this.txtQty.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtQty.Location = new System.Drawing.Point(286, 421);
            this.txtQty.MaxLength = 50;
            this.txtQty.Name = "txtQty";
            this.txtQty.Size = new System.Drawing.Size(62, 20);
            this.txtQty.TabIndex = 349;
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label27.Location = new System.Drawing.Point(243, 423);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(35, 13);
            this.label27.TabIndex = 348;
            this.label27.Text = "Wt. :";
            // 
            // lblBillDt
            // 
            this.lblBillDt.AutoSize = true;
            this.lblBillDt.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBillDt.Location = new System.Drawing.Point(216, 2);
            this.lblBillDt.Name = "lblBillDt";
            this.lblBillDt.Size = new System.Drawing.Size(0, 13);
            this.lblBillDt.TabIndex = 347;
            this.lblBillDt.Visible = false;
            // 
            // check_IGST
            // 
            this.check_IGST.AutoSize = true;
            this.check_IGST.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.check_IGST.Location = new System.Drawing.Point(776, 493);
            this.check_IGST.Name = "check_IGST";
            this.check_IGST.Size = new System.Drawing.Size(55, 17);
            this.check_IGST.TabIndex = 346;
            this.check_IGST.Text = "IGST";
            this.check_IGST.UseVisualStyleBackColor = true;
            this.check_IGST.Visible = false;
            // 
            // cmdDelete
            // 
            this.cmdDelete.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.cmdDelete.Location = new System.Drawing.Point(273, 558);
            this.cmdDelete.Name = "cmdDelete";
            this.cmdDelete.Size = new System.Drawing.Size(83, 43);
            this.cmdDelete.TabIndex = 11;
            this.cmdDelete.Text = "&Delete";
            this.cmdDelete.UseVisualStyleBackColor = false;
            this.cmdDelete.Click += new System.EventHandler(this.cmdDelete_Click);
            // 
            // cmdPrint
            // 
            this.cmdPrint.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.cmdPrint.Location = new System.Drawing.Point(188, 557);
            this.cmdPrint.Name = "cmdPrint";
            this.cmdPrint.Size = new System.Drawing.Size(84, 43);
            this.cmdPrint.TabIndex = 10;
            this.cmdPrint.Text = "&Print";
            this.cmdPrint.UseVisualStyleBackColor = false;
            this.cmdPrint.Click += new System.EventHandler(this.cmdPrint_Click);
            // 
            // cmdExit
            // 
            this.cmdExit.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.cmdExit.Location = new System.Drawing.Point(358, 557);
            this.cmdExit.Name = "cmdExit";
            this.cmdExit.Size = new System.Drawing.Size(80, 43);
            this.cmdExit.TabIndex = 13;
            this.cmdExit.Text = "&Exit";
            this.cmdExit.UseVisualStyleBackColor = false;
            this.cmdExit.Click += new System.EventHandler(this.cmdExit_Click);
            // 
            // cmdRef
            // 
            this.cmdRef.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.cmdRef.Location = new System.Drawing.Point(12, 557);
            this.cmdRef.Name = "cmdRef";
            this.cmdRef.Size = new System.Drawing.Size(86, 43);
            this.cmdRef.TabIndex = 12;
            this.cmdRef.Text = "&Refresh";
            this.cmdRef.UseVisualStyleBackColor = false;
            this.cmdRef.Click += new System.EventHandler(this.cmdRef_Click);
            // 
            // cmdSave
            // 
            this.cmdSave.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.cmdSave.Location = new System.Drawing.Point(101, 557);
            this.cmdSave.Name = "cmdSave";
            this.cmdSave.Size = new System.Drawing.Size(85, 43);
            this.cmdSave.TabIndex = 9;
            this.cmdSave.Text = "&Save";
            this.cmdSave.UseVisualStyleBackColor = false;
            this.cmdSave.Click += new System.EventHandler(this.cmdSave_Click);
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label24.Location = new System.Drawing.Point(738, 492);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(41, 13);
            this.label24.TabIndex = 334;
            this.label24.Text = "Add : ";
            this.label24.Visible = false;
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label25.Location = new System.Drawing.Point(737, 518);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(111, 13);
            this.label25.TabIndex = 333;
            this.label25.Text = "Tax Amount : GST";
            this.label25.Visible = false;
            // 
            // txtTaxAmt_GST
            // 
            this.txtTaxAmt_GST.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTaxAmt_GST.Location = new System.Drawing.Point(889, 518);
            this.txtTaxAmt_GST.MaxLength = 50;
            this.txtTaxAmt_GST.Name = "txtTaxAmt_GST";
            this.txtTaxAmt_GST.Size = new System.Drawing.Size(88, 20);
            this.txtTaxAmt_GST.TabIndex = 331;
            this.txtTaxAmt_GST.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtTaxAmt_GST.Visible = false;
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label26.Location = new System.Drawing.Point(737, 588);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(150, 13);
            this.label26.TabIndex = 330;
            this.label26.Text = "Total Amount After Tax  :";
            this.label26.Visible = false;
            // 
            // txtTAmt_AfterTax
            // 
            this.txtTAmt_AfterTax.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTAmt_AfterTax.Location = new System.Drawing.Point(889, 586);
            this.txtTAmt_AfterTax.MaxLength = 50;
            this.txtTAmt_AfterTax.Name = "txtTAmt_AfterTax";
            this.txtTAmt_AfterTax.Size = new System.Drawing.Size(88, 20);
            this.txtTAmt_AfterTax.TabIndex = 329;
            this.txtTAmt_AfterTax.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtTAmt_AfterTax.Visible = false;
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label23.Location = new System.Drawing.Point(738, 470);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(74, 13);
            this.label23.TabIndex = 328;
            this.label23.Text = "Add : SGST";
            this.label23.Visible = false;
            // 
            // txtAmt_SGST
            // 
            this.txtAmt_SGST.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAmt_SGST.Location = new System.Drawing.Point(889, 470);
            this.txtAmt_SGST.MaxLength = 50;
            this.txtAmt_SGST.Name = "txtAmt_SGST";
            this.txtAmt_SGST.Size = new System.Drawing.Size(89, 20);
            this.txtAmt_SGST.TabIndex = 327;
            this.txtAmt_SGST.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtAmt_SGST.Visible = false;
            // 
            // txtAmt_IGST
            // 
            this.txtAmt_IGST.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAmt_IGST.Location = new System.Drawing.Point(889, 494);
            this.txtAmt_IGST.MaxLength = 50;
            this.txtAmt_IGST.Name = "txtAmt_IGST";
            this.txtAmt_IGST.Size = new System.Drawing.Size(88, 20);
            this.txtAmt_IGST.TabIndex = 326;
            this.txtAmt_IGST.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtAmt_IGST.Visible = false;
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label21.Location = new System.Drawing.Point(354, 423);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(148, 13);
            this.label21.TabIndex = 325;
            this.label21.Text = "Total Amount Before Tax";
            // 
            // txtTAmt_BeforTax
            // 
            this.txtTAmt_BeforTax.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTAmt_BeforTax.Location = new System.Drawing.Point(505, 423);
            this.txtTAmt_BeforTax.MaxLength = 50;
            this.txtTAmt_BeforTax.Name = "txtTAmt_BeforTax";
            this.txtTAmt_BeforTax.Size = new System.Drawing.Size(90, 20);
            this.txtTAmt_BeforTax.TabIndex = 324;
            this.txtTAmt_BeforTax.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label22.Location = new System.Drawing.Point(738, 447);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(74, 13);
            this.label22.TabIndex = 323;
            this.label22.Text = "Add : CGST";
            this.label22.Visible = false;
            // 
            // txtAmt_CGST
            // 
            this.txtAmt_CGST.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAmt_CGST.Location = new System.Drawing.Point(889, 447);
            this.txtAmt_CGST.MaxLength = 50;
            this.txtAmt_CGST.Name = "txtAmt_CGST";
            this.txtAmt_CGST.Size = new System.Drawing.Size(90, 20);
            this.txtAmt_CGST.TabIndex = 322;
            this.txtAmt_CGST.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtAmt_CGST.Visible = false;
            // 
            // dgv
            // 
            this.dgv.BackgroundColor = System.Drawing.Color.Honeydew;
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnKeystroke;
            this.dgv.Location = new System.Drawing.Point(7, 232);
            this.dgv.Name = "dgv";
            this.dgv.Size = new System.Drawing.Size(985, 185);
            this.dgv.TabIndex = 8;
            this.dgv.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellContentClick);
            this.dgv.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellEndEdit);
            this.dgv.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgv_KeyDown);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(452, 182);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(53, 13);
            this.label16.TabIndex = 321;
            this.label16.Text = "GSTIN :";
            this.label16.Visible = false;
            // 
            // txtGST_Shippto
            // 
            this.txtGST_Shippto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGST_Shippto.Location = new System.Drawing.Point(542, 181);
            this.txtGST_Shippto.MaxLength = 50;
            this.txtGST_Shippto.Name = "txtGST_Shippto";
            this.txtGST_Shippto.Size = new System.Drawing.Size(156, 20);
            this.txtGST_Shippto.TabIndex = 340;
            this.txtGST_Shippto.Visible = false;
            // 
            // txtStateCode_shippto
            // 
            this.txtStateCode_shippto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtStateCode_shippto.Location = new System.Drawing.Point(776, 206);
            this.txtStateCode_shippto.MaxLength = 50;
            this.txtStateCode_shippto.Name = "txtStateCode_shippto";
            this.txtStateCode_shippto.Size = new System.Drawing.Size(62, 20);
            this.txtStateCode_shippto.TabIndex = 342;
            this.txtStateCode_shippto.Visible = false;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(698, 208);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(78, 13);
            this.label17.TabIndex = 320;
            this.label17.Text = "State Code :";
            this.label17.Visible = false;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.Location = new System.Drawing.Point(452, 204);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(45, 13);
            this.label18.TabIndex = 319;
            this.label18.Text = "State :";
            this.label18.Visible = false;
            // 
            // txtState_shippto
            // 
            this.txtState_shippto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtState_shippto.Location = new System.Drawing.Point(542, 206);
            this.txtState_shippto.MaxLength = 50;
            this.txtState_shippto.Name = "txtState_shippto";
            this.txtState_shippto.Size = new System.Drawing.Size(156, 20);
            this.txtState_shippto.TabIndex = 341;
            this.txtState_shippto.Visible = false;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.Location = new System.Drawing.Point(451, 158);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(60, 13);
            this.label19.TabIndex = 318;
            this.label19.Text = "Address :";
            this.label19.Visible = false;
            // 
            // txtAddress_Shippto
            // 
            this.txtAddress_Shippto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAddress_Shippto.Location = new System.Drawing.Point(542, 156);
            this.txtAddress_Shippto.MaxLength = 50;
            this.txtAddress_Shippto.Name = "txtAddress_Shippto";
            this.txtAddress_Shippto.Size = new System.Drawing.Size(299, 20);
            this.txtAddress_Shippto.TabIndex = 339;
            this.txtAddress_Shippto.Visible = false;
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.Location = new System.Drawing.Point(451, 134);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(51, 13);
            this.label20.TabIndex = 317;
            this.label20.Text = "Name  :";
            this.label20.Visible = false;
            // 
            // txtName_Shippto
            // 
            this.txtName_Shippto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtName_Shippto.Location = new System.Drawing.Point(542, 132);
            this.txtName_Shippto.MaxLength = 50;
            this.txtName_Shippto.Name = "txtName_Shippto";
            this.txtName_Shippto.Size = new System.Drawing.Size(299, 20);
            this.txtName_Shippto.TabIndex = 78;
            this.txtName_Shippto.Visible = false;
            this.txtName_Shippto.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtName_Shippto_KeyDown);
            this.txtName_Shippto.Leave += new System.EventHandler(this.txtName_Shippto_Leave);
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(4, 186);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(53, 13);
            this.label15.TabIndex = 316;
            this.label15.Text = "GSTIN :";
            // 
            // txtGST_billto
            // 
            this.txtGST_billto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGST_billto.Location = new System.Drawing.Point(101, 181);
            this.txtGST_billto.MaxLength = 50;
            this.txtGST_billto.Name = "txtGST_billto";
            this.txtGST_billto.Size = new System.Drawing.Size(156, 20);
            this.txtGST_billto.TabIndex = 336;
            // 
            // txtStateCode_billto
            // 
            this.txtStateCode_billto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtStateCode_billto.Location = new System.Drawing.Point(335, 206);
            this.txtStateCode_billto.MaxLength = 50;
            this.txtStateCode_billto.Name = "txtStateCode_billto";
            this.txtStateCode_billto.Size = new System.Drawing.Size(62, 20);
            this.txtStateCode_billto.TabIndex = 338;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(257, 208);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(78, 13);
            this.label13.TabIndex = 315;
            this.label13.Text = "State Code :";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(4, 208);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(45, 13);
            this.label14.TabIndex = 314;
            this.label14.Text = "State :";
            // 
            // txtState_billto
            // 
            this.txtState_billto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtState_billto.Location = new System.Drawing.Point(101, 206);
            this.txtState_billto.MaxLength = 50;
            this.txtState_billto.Name = "txtState_billto";
            this.txtState_billto.Size = new System.Drawing.Size(156, 20);
            this.txtState_billto.TabIndex = 337;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(4, 162);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(60, 13);
            this.label11.TabIndex = 313;
            this.label11.Text = "Address :";
            // 
            // txtAddress_billto
            // 
            this.txtAddress_billto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAddress_billto.Location = new System.Drawing.Point(101, 156);
            this.txtAddress_billto.MaxLength = 50;
            this.txtAddress_billto.Name = "txtAddress_billto";
            this.txtAddress_billto.Size = new System.Drawing.Size(299, 20);
            this.txtAddress_billto.TabIndex = 335;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(4, 138);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(51, 13);
            this.label12.TabIndex = 312;
            this.label12.Text = "Name  :";
            // 
            // txtName_billto
            // 
            this.txtName_billto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtName_billto.Location = new System.Drawing.Point(101, 132);
            this.txtName_billto.MaxLength = 50;
            this.txtName_billto.Name = "txtName_billto";
            this.txtName_billto.Size = new System.Drawing.Size(299, 20);
            this.txtName_billto.TabIndex = 6;
            this.txtName_billto.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtName_billto_KeyDown);
            this.txtName_billto.Leave += new System.EventHandler(this.txtName_billto_Leave);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.PeachPuff;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(4, 113);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(514, 16);
            this.label10.TabIndex = 311;
            this.label10.Text = "                       Details of Consignee (Job worker/branch/other):           " +
    "          ";
            // 
            // txtDateSupply
            // 
            this.txtDateSupply.Location = new System.Drawing.Point(559, 58);
            this.txtDateSupply.Mask = "00/00/0000";
            this.txtDateSupply.Name = "txtDateSupply";
            this.txtDateSupply.Size = new System.Drawing.Size(78, 20);
            this.txtDateSupply.TabIndex = 4;
            this.txtDateSupply.ValidatingType = typeof(System.DateTime);
            this.txtDateSupply.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtDateSupply_KeyDown);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(449, 86);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(104, 13);
            this.label8.TabIndex = 309;
            this.label8.Text = "Place of Supply :";
            // 
            // txtPlaceofSupply
            // 
            this.txtPlaceofSupply.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPlaceofSupply.Location = new System.Drawing.Point(559, 85);
            this.txtPlaceofSupply.MaxLength = 50;
            this.txtPlaceofSupply.Name = "txtPlaceofSupply";
            this.txtPlaceofSupply.Size = new System.Drawing.Size(156, 20);
            this.txtPlaceofSupply.TabIndex = 5;
            this.txtPlaceofSupply.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtPlaceofSupply_KeyDown);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(449, 58);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(99, 13);
            this.label7.TabIndex = 308;
            this.label7.Text = "Date of Supply :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(449, 34);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(104, 13);
            this.label6.TabIndex = 307;
            this.label6.Text = "Vehicle Number :";
            // 
            // txtVehicle
            // 
            this.txtVehicle.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVehicle.Location = new System.Drawing.Point(559, 32);
            this.txtVehicle.MaxLength = 50;
            this.txtVehicle.Name = "txtVehicle";
            this.txtVehicle.Size = new System.Drawing.Size(156, 20);
            this.txtVehicle.TabIndex = 3;
            this.txtVehicle.TextChanged += new System.EventHandler(this.txtVehicle_TextChanged);
            this.txtVehicle.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtVehicle_KeyDown);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(449, 10);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(104, 13);
            this.label4.TabIndex = 306;
            this.label4.Text = "Transport Mode :";
            // 
            // txtTransMode
            // 
            this.txtTransMode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTransMode.Location = new System.Drawing.Point(559, 8);
            this.txtTransMode.MaxLength = 50;
            this.txtTransMode.Name = "txtTransMode";
            this.txtTransMode.Size = new System.Drawing.Size(156, 20);
            this.txtTransMode.TabIndex = 2;
            this.txtTransMode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTransMode_KeyDown);
            // 
            // txtStateCode
            // 
            this.txtStateCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtStateCode.Location = new System.Drawing.Point(331, 65);
            this.txtStateCode.MaxLength = 50;
            this.txtStateCode.Name = "txtStateCode";
            this.txtStateCode.Size = new System.Drawing.Size(66, 20);
            this.txtStateCode.TabIndex = 343;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(253, 67);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(78, 13);
            this.label3.TabIndex = 305;
            this.label3.Text = "State Code :";
            // 
            // txtCity
            // 
            this.txtCity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCity.Location = new System.Drawing.Point(97, 87);
            this.txtCity.MaxLength = 50;
            this.txtCity.Name = "txtCity";
            this.txtCity.Size = new System.Drawing.Size(156, 20);
            this.txtCity.TabIndex = 344;
            this.txtCity.Visible = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(4, 66);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(45, 13);
            this.label1.TabIndex = 304;
            this.label1.Text = "State :";
            // 
            // txtState
            // 
            this.txtState.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtState.Location = new System.Drawing.Point(97, 64);
            this.txtState.MaxLength = 50;
            this.txtState.Name = "txtState";
            this.txtState.Size = new System.Drawing.Size(156, 20);
            this.txtState.TabIndex = 1;
            this.txtState.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtState_KeyDown);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(4, 44);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(92, 13);
            this.label2.TabIndex = 303;
            this.label2.Text = "Challan Date  :";
            // 
            // txtInvDate
            // 
            this.txtInvDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.txtInvDate.Location = new System.Drawing.Point(97, 40);
            this.txtInvDate.Name = "txtInvDate";
            this.txtInvDate.Size = new System.Drawing.Size(86, 20);
            this.txtInvDate.TabIndex = 0;
            this.txtInvDate.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtInvDate_KeyDown);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(7, 8);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(77, 13);
            this.label5.TabIndex = 302;
            this.label5.Text = "Challan No :";
            // 
            // txtInvNo
            // 
            this.txtInvNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtInvNo.Location = new System.Drawing.Point(97, 8);
            this.txtInvNo.MaxLength = 50;
            this.txtInvNo.Name = "txtInvNo";
            this.txtInvNo.Size = new System.Drawing.Size(82, 20);
            this.txtInvNo.TabIndex = 301;
            this.txtInvNo.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtInvNo_KeyDown);
            this.txtInvNo.Leave += new System.EventHandler(this.txtInvNo_Leave);
            // 
            // frmChallan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(994, 643);
            this.Controls.Add(this.txtpan);
            this.Controls.Add(this.label30);
            this.Controls.Add(this.txtTotalValue);
            this.Controls.Add(this.label29);
            this.Controls.Add(this.txtroundoff);
            this.Controls.Add(this.txtwords);
            this.Controls.Add(this.cboinvtype);
            this.Controls.Add(this.label28);
            this.Controls.Add(this.txtQty);
            this.Controls.Add(this.label27);
            this.Controls.Add(this.lblBillDt);
            this.Controls.Add(this.check_IGST);
            this.Controls.Add(this.cmdDelete);
            this.Controls.Add(this.cmdPrint);
            this.Controls.Add(this.cmdExit);
            this.Controls.Add(this.cmdRef);
            this.Controls.Add(this.cmdSave);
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
            this.Controls.Add(this.label16);
            this.Controls.Add(this.txtGST_Shippto);
            this.Controls.Add(this.txtStateCode_shippto);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.label18);
            this.Controls.Add(this.txtState_shippto);
            this.Controls.Add(this.label19);
            this.Controls.Add(this.txtAddress_Shippto);
            this.Controls.Add(this.label20);
            this.Controls.Add(this.txtName_Shippto);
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
            this.Controls.Add(this.label10);
            this.Controls.Add(this.txtDateSupply);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.txtPlaceofSupply);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtVehicle);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtTransMode);
            this.Controls.Add(this.txtStateCode);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtCity);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtState);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtInvDate);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtInvNo);
            this.Name = "frmChallan";
            this.Text = "Challan";
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtpan;
        private System.Windows.Forms.Label label30;
        private System.Windows.Forms.TextBox txtTotalValue;
        private System.Windows.Forms.Label label29;
        private System.Windows.Forms.TextBox txtroundoff;
        private System.Windows.Forms.TextBox txtwords;
        private System.Windows.Forms.ComboBox cboinvtype;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.TextBox txtQty;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.Label lblBillDt;
        private System.Windows.Forms.CheckBox check_IGST;
        private System.Windows.Forms.Button cmdDelete;
        private System.Windows.Forms.Button cmdPrint;
        private System.Windows.Forms.Button cmdExit;
        private System.Windows.Forms.Button cmdRef;
        private System.Windows.Forms.Button cmdSave;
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
        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox txtGST_Shippto;
        private System.Windows.Forms.TextBox txtStateCode_shippto;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.TextBox txtState_shippto;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.TextBox txtAddress_Shippto;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.TextBox txtName_Shippto;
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
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.MaskedTextBox txtDateSupply;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtPlaceofSupply;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtVehicle;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtTransMode;
        private System.Windows.Forms.TextBox txtStateCode;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtCity;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtState;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker txtInvDate;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtInvNo;
    }
}
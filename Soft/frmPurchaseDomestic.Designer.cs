namespace Soft
{
    partial class frmPurchaseDomestic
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
            PresentationControls.CheckBoxProperties checkBoxProperties2 = new PresentationControls.CheckBoxProperties();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPurchaseDomestic));
            this.label21 = new System.Windows.Forms.Label();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.cboProduct = new PresentationControls.CheckBoxComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.cmdAddPro = new System.Windows.Forms.Button();
            this.cmdaddfirm = new System.Windows.Forms.Button();
            this.cbofirm = new System.Windows.Forms.ComboBox();
            this.label20 = new System.Windows.Forms.Label();
            this.txtRemarks = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtPayment = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cboFr = new System.Windows.Forms.ComboBox();
            this.cboPacking = new System.Windows.Forms.ComboBox();
            this.txtPSzie = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.txtQuatRef = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cbounit = new System.Windows.Forms.ComboBox();
            this.lblMail = new System.Windows.Forms.Label();
            this.StDates = new System.Windows.Forms.DateTimePicker();
            this.label22 = new System.Windows.Forms.Label();
            this.cmdPrint = new System.Windows.Forms.Button();
            this.cmdExit = new System.Windows.Forms.Button();
            this.cmdRef = new System.Windows.Forms.Button();
            this.cmdSave = new System.Windows.Forms.Button();
            this.txtSNo = new System.Windows.Forms.TextBox();
            this.label19 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.cboPrice2 = new System.Windows.Forms.ComboBox();
            this.cboPrice = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.cboPrice1 = new System.Windows.Forms.TextBox();
            this.txtPacking1 = new System.Windows.Forms.TextBox();
            this.txtQty = new System.Windows.Forms.TextBox();
            this.txtweight = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.cmdAdd = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txtCName = new System.Windows.Forms.TextBox();
            this.cboExcise = new System.Windows.Forms.ComboBox();
            this.label13 = new System.Windows.Forms.Label();
            this.cmdDelete = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.txtsearch = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label21.Location = new System.Drawing.Point(737, 9);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(96, 15);
            this.label21.TabIndex = 258;
            this.label21.Text = "Quatation List";
            // 
            // listBox1
            // 
            this.listBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBox1.FormattingEnabled = true;
            this.listBox1.ItemHeight = 15;
            this.listBox1.Location = new System.Drawing.Point(740, 68);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(218, 289);
            this.listBox1.TabIndex = 21;
            this.listBox1.SelectedIndexChanged += new System.EventHandler(this.listBox1_SelectedIndexChanged);
            // 
            // cboProduct
            // 
            checkBoxProperties2.ForeColor = System.Drawing.SystemColors.ControlText;
            this.cboProduct.CheckBoxProperties = checkBoxProperties2;
            this.cboProduct.DisplayMemberSingleItem = "";
            this.cboProduct.FormattingEnabled = true;
            this.cboProduct.Location = new System.Drawing.Point(147, 88);
            this.cboProduct.Name = "cboProduct";
            this.cboProduct.Size = new System.Drawing.Size(347, 21);
            this.cboProduct.TabIndex = 4;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(6, 88);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(95, 13);
            this.label8.TabIndex = 256;
            this.label8.Text = "Product Name :";
            // 
            // cmdAddPro
            // 
            this.cmdAddPro.Image = ((System.Drawing.Image)(resources.GetObject("cmdAddPro.Image")));
            this.cmdAddPro.Location = new System.Drawing.Point(500, 83);
            this.cmdAddPro.Name = "cmdAddPro";
            this.cmdAddPro.Size = new System.Drawing.Size(38, 26);
            this.cmdAddPro.TabIndex = 5;
            this.cmdAddPro.UseVisualStyleBackColor = true;
            this.cmdAddPro.Click += new System.EventHandler(this.cmdAddPro_Click);
            // 
            // cmdaddfirm
            // 
            this.cmdaddfirm.Image = ((System.Drawing.Image)(resources.GetObject("cmdaddfirm.Image")));
            this.cmdaddfirm.Location = new System.Drawing.Point(522, 386);
            this.cmdaddfirm.Name = "cmdaddfirm";
            this.cmdaddfirm.Size = new System.Drawing.Size(33, 29);
            this.cmdaddfirm.TabIndex = 220;
            this.cmdaddfirm.UseVisualStyleBackColor = true;
            this.cmdaddfirm.Click += new System.EventHandler(this.cmdaddfirm_Click);
            // 
            // cbofirm
            // 
            this.cbofirm.FormattingEnabled = true;
            this.cbofirm.Location = new System.Drawing.Point(147, 389);
            this.cbofirm.MaxLength = 50;
            this.cbofirm.Name = "cbofirm";
            this.cbofirm.Size = new System.Drawing.Size(366, 21);
            this.cbofirm.TabIndex = 18;
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.Location = new System.Drawing.Point(6, 391);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(85, 13);
            this.label20.TabIndex = 252;
            this.label20.Text = "Issuer Name :";
            // 
            // txtRemarks
            // 
            this.txtRemarks.Location = new System.Drawing.Point(147, 363);
            this.txtRemarks.MaxLength = 150;
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.Size = new System.Drawing.Size(544, 20);
            this.txtRemarks.TabIndex = 18;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(6, 363);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(64, 15);
            this.label5.TabIndex = 251;
            this.label5.Text = "Remarks";
            // 
            // txtPayment
            // 
            this.txtPayment.Location = new System.Drawing.Point(147, 337);
            this.txtPayment.MaxLength = 100;
            this.txtPayment.Name = "txtPayment";
            this.txtPayment.Size = new System.Drawing.Size(544, 20);
            this.txtPayment.TabIndex = 17;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(6, 338);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(106, 15);
            this.label4.TabIndex = 250;
            this.label4.Text = "Payment Terms";
            // 
            // cboFr
            // 
            this.cboFr.FormattingEnabled = true;
            this.cboFr.Items.AddRange(new object[] {
            "INCLUSIVE",
            "EXTRA"});
            this.cboFr.Location = new System.Drawing.Point(147, 308);
            this.cboFr.MaxLength = 40;
            this.cboFr.Name = "cboFr";
            this.cboFr.Size = new System.Drawing.Size(348, 21);
            this.cboFr.TabIndex = 16;
            // 
            // cboPacking
            // 
            this.cboPacking.FormattingEnabled = true;
            this.cboPacking.Items.AddRange(new object[] {
            "LOOSE BULK STUFFED IN CONAINER",
            "BAGS"});
            this.cboPacking.Location = new System.Drawing.Point(147, 277);
            this.cboPacking.MaxLength = 40;
            this.cboPacking.Name = "cboPacking";
            this.cboPacking.Size = new System.Drawing.Size(347, 21);
            this.cboPacking.TabIndex = 14;
            // 
            // txtPSzie
            // 
            this.txtPSzie.Location = new System.Drawing.Point(147, 139);
            this.txtPSzie.MaxLength = 40;
            this.txtPSzie.Name = "txtPSzie";
            this.txtPSzie.Size = new System.Drawing.Size(277, 20);
            this.txtPSzie.TabIndex = 6;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(6, 140);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(88, 15);
            this.label2.TabIndex = 249;
            this.label2.Text = "Product Size";
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(147, 114);
            this.textBox2.MaxLength = 50;
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(587, 20);
            this.textBox2.TabIndex = 248;
            this.textBox2.Text = "We have bought from you subject to our standard terms and conditions the goods de" +
    "tails below.";
            // 
            // txtQuatRef
            // 
            this.txtQuatRef.Location = new System.Drawing.Point(147, 62);
            this.txtQuatRef.MaxLength = 40;
            this.txtQuatRef.Name = "txtQuatRef";
            this.txtQuatRef.Size = new System.Drawing.Size(347, 20);
            this.txtQuatRef.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(6, 62);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(139, 15);
            this.label3.TabIndex = 247;
            this.label3.Text = "Quatation Reference";
            // 
            // cbounit
            // 
            this.cbounit.FormattingEnabled = true;
            this.cbounit.Items.AddRange(new object[] {
            "KGS",
            "TONS"});
            this.cbounit.Location = new System.Drawing.Point(258, 190);
            this.cbounit.Name = "cbounit";
            this.cbounit.Size = new System.Drawing.Size(70, 21);
            this.cbounit.TabIndex = 9;
            // 
            // lblMail
            // 
            this.lblMail.AutoSize = true;
            this.lblMail.Location = new System.Drawing.Point(436, 39);
            this.lblMail.Name = "lblMail";
            this.lblMail.Size = new System.Drawing.Size(0, 13);
            this.lblMail.TabIndex = 246;
            // 
            // StDates
            // 
            this.StDates.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.StDates.Location = new System.Drawing.Point(367, 12);
            this.StDates.Name = "StDates";
            this.StDates.Size = new System.Drawing.Size(128, 20);
            this.StDates.TabIndex = 0;
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label22.Location = new System.Drawing.Point(289, 15);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(46, 13);
            this.label22.TabIndex = 245;
            this.label22.Text = "Date  :";
            // 
            // cmdPrint
            // 
            this.cmdPrint.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.cmdPrint.Location = new System.Drawing.Point(722, 394);
            this.cmdPrint.Name = "cmdPrint";
            this.cmdPrint.Size = new System.Drawing.Size(77, 38);
            this.cmdPrint.TabIndex = 20;
            this.cmdPrint.Text = "&Print";
            this.cmdPrint.UseVisualStyleBackColor = false;
            this.cmdPrint.Click += new System.EventHandler(this.cmdPrint_Click);
            // 
            // cmdExit
            // 
            this.cmdExit.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.cmdExit.Location = new System.Drawing.Point(883, 394);
            this.cmdExit.Name = "cmdExit";
            this.cmdExit.Size = new System.Drawing.Size(75, 37);
            this.cmdExit.TabIndex = 244;
            this.cmdExit.Text = "&Exit";
            this.cmdExit.UseVisualStyleBackColor = false;
            this.cmdExit.Click += new System.EventHandler(this.cmdExit_Click);
            // 
            // cmdRef
            // 
            this.cmdRef.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.cmdRef.Location = new System.Drawing.Point(568, 394);
            this.cmdRef.Name = "cmdRef";
            this.cmdRef.Size = new System.Drawing.Size(75, 38);
            this.cmdRef.TabIndex = 243;
            this.cmdRef.Text = "&Refresh";
            this.cmdRef.UseVisualStyleBackColor = false;
            this.cmdRef.Click += new System.EventHandler(this.cmdRef_Click);
            // 
            // cmdSave
            // 
            this.cmdSave.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.cmdSave.Location = new System.Drawing.Point(646, 394);
            this.cmdSave.Name = "cmdSave";
            this.cmdSave.Size = new System.Drawing.Size(73, 38);
            this.cmdSave.TabIndex = 19;
            this.cmdSave.Text = "&Save";
            this.cmdSave.UseVisualStyleBackColor = false;
            this.cmdSave.Click += new System.EventHandler(this.cmdSave_Click);
            // 
            // txtSNo
            // 
            this.txtSNo.Location = new System.Drawing.Point(147, 12);
            this.txtSNo.MaxLength = 50;
            this.txtSNo.Name = "txtSNo";
            this.txtSNo.Size = new System.Drawing.Size(133, 20);
            this.txtSNo.TabIndex = 242;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.Location = new System.Drawing.Point(6, 12);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(103, 15);
            this.label19.TabIndex = 241;
            this.label19.Text = "Quatation No. :";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(6, 309);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(54, 13);
            this.label12.TabIndex = 240;
            this.label12.Text = "Freight :";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(6, 281);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(61, 13);
            this.label10.TabIndex = 239;
            this.label10.Text = "Packing :";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(6, 164);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(62, 13);
            this.label11.TabIndex = 238;
            this.label11.Text = "Quantity :";
            // 
            // cboPrice2
            // 
            this.cboPrice2.FormattingEnabled = true;
            this.cboPrice2.Items.AddRange(new object[] {
            "Ex. your works",
            "Delivered our works"});
            this.cboPrice2.Location = new System.Drawing.Point(544, 216);
            this.cboPrice2.MaxLength = 25;
            this.cboPrice2.Name = "cboPrice2";
            this.cboPrice2.Size = new System.Drawing.Size(190, 21);
            this.cboPrice2.TabIndex = 12;
            // 
            // cboPrice
            // 
            this.cboPrice.FormattingEnabled = true;
            this.cboPrice.Items.AddRange(new object[] {
            "Rs."});
            this.cboPrice.Location = new System.Drawing.Point(147, 215);
            this.cboPrice.MaxLength = 25;
            this.cboPrice.Name = "cboPrice";
            this.cboPrice.Size = new System.Drawing.Size(179, 21);
            this.cboPrice.TabIndex = 10;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(6, 215);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(44, 13);
            this.label7.TabIndex = 237;
            this.label7.Text = "Price :";
            // 
            // cboPrice1
            // 
            this.cboPrice1.Location = new System.Drawing.Point(332, 216);
            this.cboPrice1.MaxLength = 25;
            this.cboPrice1.Name = "cboPrice1";
            this.cboPrice1.Size = new System.Drawing.Size(162, 20);
            this.cboPrice1.TabIndex = 11;
            // 
            // txtPacking1
            // 
            this.txtPacking1.Location = new System.Drawing.Point(544, 278);
            this.txtPacking1.MaxLength = 40;
            this.txtPacking1.Name = "txtPacking1";
            this.txtPacking1.Size = new System.Drawing.Size(190, 20);
            this.txtPacking1.TabIndex = 15;
            // 
            // txtQty
            // 
            this.txtQty.Location = new System.Drawing.Point(148, 190);
            this.txtQty.MaxLength = 15;
            this.txtQty.Name = "txtQty";
            this.txtQty.Size = new System.Drawing.Size(101, 20);
            this.txtQty.TabIndex = 8;
            // 
            // txtweight
            // 
            this.txtweight.Location = new System.Drawing.Point(147, 164);
            this.txtweight.MaxLength = 25;
            this.txtweight.Name = "txtweight";
            this.txtweight.Size = new System.Drawing.Size(179, 20);
            this.txtweight.TabIndex = 7;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(6, 188);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(59, 15);
            this.label6.TabIndex = 236;
            this.label6.Text = "Weight :";
            // 
            // cmdAdd
            // 
            this.cmdAdd.Image = ((System.Drawing.Image)(resources.GetObject("cmdAdd.Image")));
            this.cmdAdd.Location = new System.Drawing.Point(502, 35);
            this.cmdAdd.Name = "cmdAdd";
            this.cmdAdd.Size = new System.Drawing.Size(38, 26);
            this.cmdAdd.TabIndex = 2;
            this.cmdAdd.UseVisualStyleBackColor = true;
            this.cmdAdd.Click += new System.EventHandler(this.cmdAdd_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(6, 40);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(66, 15);
            this.label1.TabIndex = 235;
            this.label1.Text = "To (M/S):";
            // 
            // txtCName
            // 
            this.txtCName.Location = new System.Drawing.Point(147, 37);
            this.txtCName.MaxLength = 50;
            this.txtCName.Name = "txtCName";
            this.txtCName.Size = new System.Drawing.Size(347, 20);
            this.txtCName.TabIndex = 1;
            // 
            // cboExcise
            // 
            this.cboExcise.FormattingEnabled = true;
            this.cboExcise.Items.AddRange(new object[] {
            "EXTRA AS APPLICABLE",
            "NOT APPLICABLE",
            "CST",
            "VAT",
            ""});
            this.cboExcise.Location = new System.Drawing.Point(147, 242);
            this.cboExcise.MaxLength = 25;
            this.cboExcise.Name = "cboExcise";
            this.cboExcise.Size = new System.Drawing.Size(347, 21);
            this.cboExcise.TabIndex = 13;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(6, 242);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(82, 13);
            this.label13.TabIndex = 260;
            this.label13.Text = "Excise Duty :";
            // 
            // cmdDelete
            // 
            this.cmdDelete.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.cmdDelete.Location = new System.Drawing.Point(803, 394);
            this.cmdDelete.Name = "cmdDelete";
            this.cmdDelete.Size = new System.Drawing.Size(74, 38);
            this.cmdDelete.TabIndex = 261;
            this.cmdDelete.Text = "&Delete";
            this.cmdDelete.UseVisualStyleBackColor = false;
            this.cmdDelete.Click += new System.EventHandler(this.cmdDelete_Click);
            // 
            // button1
            // 
            this.button1.Image = ((System.Drawing.Image)(resources.GetObject("button1.Image")));
            this.button1.Location = new System.Drawing.Point(500, 243);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(38, 26);
            this.button1.TabIndex = 262;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Image = ((System.Drawing.Image)(resources.GetObject("button2.Image")));
            this.button2.Location = new System.Drawing.Point(500, 275);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(38, 26);
            this.button2.TabIndex = 263;
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.Image = ((System.Drawing.Image)(resources.GetObject("button3.Image")));
            this.button3.Location = new System.Drawing.Point(500, 306);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(38, 26);
            this.button3.TabIndex = 264;
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // txtsearch
            // 
            this.txtsearch.Location = new System.Drawing.Point(740, 42);
            this.txtsearch.MaxLength = 50;
            this.txtsearch.Name = "txtsearch";
            this.txtsearch.Size = new System.Drawing.Size(217, 20);
            this.txtsearch.TabIndex = 265;
            this.txtsearch.TextChanged += new System.EventHandler(this.txtsearch_TextChanged);
            // 
            // frmPurchaseDomestic
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(995, 489);
            this.Controls.Add(this.txtsearch);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.cmdDelete);
            this.Controls.Add(this.cboExcise);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label21);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.cboProduct);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.cmdAddPro);
            this.Controls.Add(this.cmdaddfirm);
            this.Controls.Add(this.cbofirm);
            this.Controls.Add(this.label20);
            this.Controls.Add(this.txtRemarks);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtPayment);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.cboFr);
            this.Controls.Add(this.cboPacking);
            this.Controls.Add(this.txtPSzie);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.txtQuatRef);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cbounit);
            this.Controls.Add(this.lblMail);
            this.Controls.Add(this.StDates);
            this.Controls.Add(this.label22);
            this.Controls.Add(this.cmdPrint);
            this.Controls.Add(this.cmdExit);
            this.Controls.Add(this.cmdRef);
            this.Controls.Add(this.cmdSave);
            this.Controls.Add(this.txtSNo);
            this.Controls.Add(this.label19);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.cboPrice2);
            this.Controls.Add(this.cboPrice);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.cboPrice1);
            this.Controls.Add(this.txtPacking1);
            this.Controls.Add(this.txtQty);
            this.Controls.Add(this.txtweight);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.cmdAdd);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtCName);
            this.KeyPreview = true;
            this.Name = "frmPurchaseDomestic";
            this.Text = "Purchase Contract (Domestic)";
            this.Load += new System.EventHandler(this.frmPurchaseDomestic_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmPurchaseDomestic_KeyDown);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.ListBox listBox1;
        private PresentationControls.CheckBoxComboBox cboProduct;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button cmdAddPro;
        private System.Windows.Forms.Button cmdaddfirm;
        private System.Windows.Forms.ComboBox cbofirm;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.TextBox txtRemarks;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtPayment;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cboFr;
        private System.Windows.Forms.ComboBox cboPacking;
        private System.Windows.Forms.TextBox txtPSzie;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox txtQuatRef;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cbounit;
        private System.Windows.Forms.Label lblMail;
        private System.Windows.Forms.DateTimePicker StDates;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Button cmdPrint;
        private System.Windows.Forms.Button cmdExit;
        private System.Windows.Forms.Button cmdRef;
        private System.Windows.Forms.Button cmdSave;
        private System.Windows.Forms.TextBox txtSNo;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox cboPrice2;
        private System.Windows.Forms.ComboBox cboPrice;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox cboPrice1;
        private System.Windows.Forms.TextBox txtPacking1;
        private System.Windows.Forms.TextBox txtQty;
        private System.Windows.Forms.TextBox txtweight;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button cmdAdd;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtCName;
        private System.Windows.Forms.ComboBox cboExcise;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Button cmdDelete;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.TextBox txtsearch;
    }
}
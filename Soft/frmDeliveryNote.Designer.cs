namespace Soft
{
    partial class frmDeliveryNote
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDeliveryNote));
            this.txtpan = new System.Windows.Forms.TextBox();
            this.dgv = new System.Windows.Forms.DataGridView();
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
            this.label9 = new System.Windows.Forms.Label();
            this.txtGrNo = new System.Windows.Forms.TextBox();
            this.txtPONo = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtInvNo = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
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
            this.label33 = new System.Windows.Forms.Label();
            this.cmdDelete = new System.Windows.Forms.Button();
            this.cmdPrint = new System.Windows.Forms.Button();
            this.cmdExit = new System.Windows.Forms.Button();
            this.cmdRef = new System.Windows.Forms.Button();
            this.cmdSave = new System.Windows.Forms.Button();
            this.label28 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.txtAddress3_Shippto = new System.Windows.Forms.TextBox();
            this.txtAddress2_Shippto = new System.Windows.Forms.TextBox();
            this.txtAddress3_billto = new System.Windows.Forms.TextBox();
            this.txtAddress2_billto = new System.Windows.Forms.TextBox();
            this.cboRisk = new System.Windows.Forms.ComboBox();
            this.cmdAdd = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.txtAddress4_billto = new System.Windows.Forms.TextBox();
            this.txtAddress4_Shippto = new System.Windows.Forms.TextBox();
            this.txtinvdate = new System.Windows.Forms.MaskedTextBox();
            this.txtpodate = new System.Windows.Forms.MaskedTextBox();
            this.txtGRDate = new System.Windows.Forms.MaskedTextBox();
            this.txtPAN_Shippto = new System.Windows.Forms.TextBox();
            this.cboUnit1 = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cboUnit2 = new System.Windows.Forms.ComboBox();
            this.txtAmt = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.cmdSearch = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();
            // 
            // txtpan
            // 
            this.txtpan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtpan.Enabled = false;
            this.txtpan.Location = new System.Drawing.Point(373, 265);
            this.txtpan.Margin = new System.Windows.Forms.Padding(4);
            this.txtpan.MaxLength = 50;
            this.txtpan.Name = "txtpan";
            this.txtpan.Size = new System.Drawing.Size(207, 22);
            this.txtpan.TabIndex = 386;
            // 
            // dgv
            // 
            this.dgv.BackgroundColor = System.Drawing.Color.Honeydew;
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnKeystroke;
            this.dgv.Location = new System.Drawing.Point(5, 351);
            this.dgv.Margin = new System.Windows.Forms.Padding(4);
            this.dgv.Name = "dgv";
            this.dgv.RowHeadersWidth = 51;
            this.dgv.Size = new System.Drawing.Size(1308, 286);
            this.dgv.TabIndex = 13;
            this.dgv.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellContentClick);
            this.dgv.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellEndEdit);
            this.dgv.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dgv_EditingControlShowing);
            this.dgv.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgv_KeyDown);
            this.dgv.KeyUp += new System.Windows.Forms.KeyEventHandler(this.dgv_KeyUp);
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(3, 258);
            this.label15.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(65, 17);
            this.label15.TabIndex = 377;
            this.label15.Text = "GSTIN :";
            // 
            // txtGST_billto
            // 
            this.txtGST_billto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGST_billto.Enabled = false;
            this.txtGST_billto.Location = new System.Drawing.Point(133, 263);
            this.txtGST_billto.Margin = new System.Windows.Forms.Padding(4);
            this.txtGST_billto.MaxLength = 50;
            this.txtGST_billto.Name = "txtGST_billto";
            this.txtGST_billto.Size = new System.Drawing.Size(207, 22);
            this.txtGST_billto.TabIndex = 380;
            // 
            // txtStateCode_billto
            // 
            this.txtStateCode_billto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtStateCode_billto.Enabled = false;
            this.txtStateCode_billto.Location = new System.Drawing.Point(469, 292);
            this.txtStateCode_billto.Margin = new System.Windows.Forms.Padding(4);
            this.txtStateCode_billto.MaxLength = 50;
            this.txtStateCode_billto.Name = "txtStateCode_billto";
            this.txtStateCode_billto.Size = new System.Drawing.Size(111, 22);
            this.txtStateCode_billto.TabIndex = 382;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(365, 294);
            this.label13.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(98, 17);
            this.label13.TabIndex = 376;
            this.label13.Text = "State Code :";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(3, 286);
            this.label14.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(56, 17);
            this.label14.TabIndex = 375;
            this.label14.Text = "State :";
            // 
            // txtState_billto
            // 
            this.txtState_billto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtState_billto.Enabled = false;
            this.txtState_billto.Location = new System.Drawing.Point(133, 290);
            this.txtState_billto.Margin = new System.Windows.Forms.Padding(4);
            this.txtState_billto.MaxLength = 50;
            this.txtState_billto.Name = "txtState_billto";
            this.txtState_billto.Size = new System.Drawing.Size(207, 22);
            this.txtState_billto.TabIndex = 381;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(3, 160);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(77, 17);
            this.label11.TabIndex = 374;
            this.label11.Text = "Address :";
            // 
            // txtAddress_billto
            // 
            this.txtAddress_billto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAddress_billto.Enabled = false;
            this.txtAddress_billto.Location = new System.Drawing.Point(133, 150);
            this.txtAddress_billto.Margin = new System.Windows.Forms.Padding(4);
            this.txtAddress_billto.MaxLength = 50;
            this.txtAddress_billto.Name = "txtAddress_billto";
            this.txtAddress_billto.Size = new System.Drawing.Size(447, 22);
            this.txtAddress_billto.TabIndex = 379;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(3, 118);
            this.label12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(64, 17);
            this.label12.TabIndex = 373;
            this.label12.Text = "Name  :";
            // 
            // txtName_billto
            // 
            this.txtName_billto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtName_billto.Location = new System.Drawing.Point(133, 118);
            this.txtName_billto.Margin = new System.Windows.Forms.Padding(4);
            this.txtName_billto.MaxLength = 50;
            this.txtName_billto.Name = "txtName_billto";
            this.txtName_billto.Size = new System.Drawing.Size(447, 22);
            this.txtName_billto.TabIndex = 8;
            this.txtName_billto.TextChanged += new System.EventHandler(this.txtName_billto_TextChanged);
            this.txtName_billto.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtName_billto_KeyDown);
            this.txtName_billto.Leave += new System.EventHandler(this.txtName_billto_Leave);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.PeachPuff;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(136, 96);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(124, 20);
            this.label9.TabIndex = 372;
            this.label9.Text = "Ordered By :-";
            // 
            // txtGrNo
            // 
            this.txtGrNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGrNo.Location = new System.Drawing.Point(834, 199);
            this.txtGrNo.Margin = new System.Windows.Forms.Padding(4);
            this.txtGrNo.MaxLength = 35;
            this.txtGrNo.Name = "txtGrNo";
            this.txtGrNo.Size = new System.Drawing.Size(335, 22);
            this.txtGrNo.TabIndex = 12;
            this.txtGrNo.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtGrNo_KeyDown);
            // 
            // txtPONo
            // 
            this.txtPONo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPONo.Location = new System.Drawing.Point(834, 145);
            this.txtPONo.Margin = new System.Windows.Forms.Padding(4);
            this.txtPONo.MaxLength = 35;
            this.txtPONo.Name = "txtPONo";
            this.txtPONo.Size = new System.Drawing.Size(335, 22);
            this.txtPONo.TabIndex = 10;
            this.txtPONo.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtPONo_KeyDown);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(-1, 6);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(92, 17);
            this.label5.TabIndex = 367;
            this.label5.Text = "Challan No:";
            // 
            // txtInvNo
            // 
            this.txtInvNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtInvNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtInvNo.Location = new System.Drawing.Point(133, 7);
            this.txtInvNo.Margin = new System.Windows.Forms.Padding(4);
            this.txtInvNo.MaxLength = 10;
            this.txtInvNo.Name = "txtInvNo";
            this.txtInvNo.Size = new System.Drawing.Size(151, 24);
            this.txtInvNo.TabIndex = 0;
            this.txtInvNo.TextChanged += new System.EventHandler(this.txtInvNo_TextChanged);
            this.txtInvNo.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtInvNo_KeyDown);
            this.txtInvNo.Leave += new System.EventHandler(this.txtInvNo_Leave);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(-1, 41);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(52, 17);
            this.label4.TabIndex = 388;
            this.label4.Text = "Date :";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(643, 258);
            this.label16.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(65, 17);
            this.label16.TabIndex = 398;
            this.label16.Text = "GSTIN :";
            this.label16.Visible = false;
            // 
            // txtGST_Shippto
            // 
            this.txtGST_Shippto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGST_Shippto.Enabled = false;
            this.txtGST_Shippto.Location = new System.Drawing.Point(832, 263);
            this.txtGST_Shippto.Margin = new System.Windows.Forms.Padding(4);
            this.txtGST_Shippto.MaxLength = 50;
            this.txtGST_Shippto.Name = "txtGST_Shippto";
            this.txtGST_Shippto.Size = new System.Drawing.Size(207, 22);
            this.txtGST_Shippto.TabIndex = 400;
            this.txtGST_Shippto.Visible = false;
            // 
            // txtStateCode_shippto
            // 
            this.txtStateCode_shippto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtStateCode_shippto.Enabled = false;
            this.txtStateCode_shippto.Location = new System.Drawing.Point(1144, 289);
            this.txtStateCode_shippto.Margin = new System.Windows.Forms.Padding(4);
            this.txtStateCode_shippto.MaxLength = 50;
            this.txtStateCode_shippto.Name = "txtStateCode_shippto";
            this.txtStateCode_shippto.Size = new System.Drawing.Size(129, 22);
            this.txtStateCode_shippto.TabIndex = 402;
            this.txtStateCode_shippto.Visible = false;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(1040, 292);
            this.label17.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(98, 17);
            this.label17.TabIndex = 397;
            this.label17.Text = "State Code :";
            this.label17.Visible = false;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.Location = new System.Drawing.Point(643, 287);
            this.label18.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(56, 17);
            this.label18.TabIndex = 396;
            this.label18.Text = "State :";
            this.label18.Visible = false;
            // 
            // txtState_shippto
            // 
            this.txtState_shippto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtState_shippto.Enabled = false;
            this.txtState_shippto.Location = new System.Drawing.Point(832, 289);
            this.txtState_shippto.Margin = new System.Windows.Forms.Padding(4);
            this.txtState_shippto.MaxLength = 50;
            this.txtState_shippto.Name = "txtState_shippto";
            this.txtState_shippto.Size = new System.Drawing.Size(207, 22);
            this.txtState_shippto.TabIndex = 401;
            this.txtState_shippto.Visible = false;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.Location = new System.Drawing.Point(642, 199);
            this.label19.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(93, 17);
            this.label19.TabIndex = 395;
            this.label19.Text = "Printed By :";
            // 
            // txtAddress_Shippto
            // 
            this.txtAddress_Shippto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAddress_Shippto.Enabled = false;
            this.txtAddress_Shippto.Location = new System.Drawing.Point(832, 250);
            this.txtAddress_Shippto.Margin = new System.Windows.Forms.Padding(4);
            this.txtAddress_Shippto.MaxLength = 50;
            this.txtAddress_Shippto.Name = "txtAddress_Shippto";
            this.txtAddress_Shippto.Size = new System.Drawing.Size(442, 22);
            this.txtAddress_Shippto.TabIndex = 399;
            this.txtAddress_Shippto.Visible = false;
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.Location = new System.Drawing.Point(641, 250);
            this.label20.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(64, 17);
            this.label20.TabIndex = 394;
            this.label20.Text = "Name  :";
            this.label20.Visible = false;
            // 
            // txtName_Shippto
            // 
            this.txtName_Shippto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtName_Shippto.Enabled = false;
            this.txtName_Shippto.Location = new System.Drawing.Point(832, 227);
            this.txtName_Shippto.Margin = new System.Windows.Forms.Padding(4);
            this.txtName_Shippto.MaxLength = 50;
            this.txtName_Shippto.Name = "txtName_Shippto";
            this.txtName_Shippto.Size = new System.Drawing.Size(442, 22);
            this.txtName_Shippto.TabIndex = 9;
            this.txtName_Shippto.Visible = false;
            this.txtName_Shippto.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtName_Shippto_KeyDown);
            // 
            // label33
            // 
            this.label33.AutoSize = true;
            this.label33.Font = new System.Drawing.Font("Arial Narrow", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label33.Location = new System.Drawing.Point(15, 698);
            this.label33.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label33.Name = "label33";
            this.label33.Size = new System.Drawing.Size(239, 17);
            this.label33.TabIndex = 409;
            this.label33.Text = "For Delete Row Press Delete Button Then Save";
            // 
            // cmdDelete
            // 
            this.cmdDelete.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.cmdDelete.Location = new System.Drawing.Point(253, 641);
            this.cmdDelete.Margin = new System.Windows.Forms.Padding(4);
            this.cmdDelete.Name = "cmdDelete";
            this.cmdDelete.Size = new System.Drawing.Size(111, 53);
            this.cmdDelete.TabIndex = 15;
            this.cmdDelete.Text = "&Delete";
            this.cmdDelete.UseVisualStyleBackColor = false;
            this.cmdDelete.Click += new System.EventHandler(this.cmdDelete_Click);
            // 
            // cmdPrint
            // 
            this.cmdPrint.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.cmdPrint.Location = new System.Drawing.Point(367, 641);
            this.cmdPrint.Margin = new System.Windows.Forms.Padding(4);
            this.cmdPrint.Name = "cmdPrint";
            this.cmdPrint.Size = new System.Drawing.Size(112, 53);
            this.cmdPrint.TabIndex = 16;
            this.cmdPrint.Text = "&Print Delivery Challan";
            this.cmdPrint.UseVisualStyleBackColor = false;
            this.cmdPrint.Click += new System.EventHandler(this.cmdPrint_Click);
            // 
            // cmdExit
            // 
            this.cmdExit.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.cmdExit.Location = new System.Drawing.Point(487, 641);
            this.cmdExit.Margin = new System.Windows.Forms.Padding(4);
            this.cmdExit.Name = "cmdExit";
            this.cmdExit.Size = new System.Drawing.Size(107, 53);
            this.cmdExit.TabIndex = 18;
            this.cmdExit.Text = "&Exit";
            this.cmdExit.UseVisualStyleBackColor = false;
            this.cmdExit.Click += new System.EventHandler(this.cmdExit_Click);
            // 
            // cmdRef
            // 
            this.cmdRef.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.cmdRef.Location = new System.Drawing.Point(19, 641);
            this.cmdRef.Margin = new System.Windows.Forms.Padding(4);
            this.cmdRef.Name = "cmdRef";
            this.cmdRef.Size = new System.Drawing.Size(115, 53);
            this.cmdRef.TabIndex = 17;
            this.cmdRef.Text = "&Refresh";
            this.cmdRef.UseVisualStyleBackColor = false;
            this.cmdRef.Click += new System.EventHandler(this.cmdRef_Click);
            // 
            // cmdSave
            // 
            this.cmdSave.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.cmdSave.Location = new System.Drawing.Point(137, 641);
            this.cmdSave.Margin = new System.Windows.Forms.Padding(4);
            this.cmdSave.Name = "cmdSave";
            this.cmdSave.Size = new System.Drawing.Size(113, 53);
            this.cmdSave.TabIndex = 14;
            this.cmdSave.Text = "&Save";
            this.cmdSave.UseVisualStyleBackColor = false;
            this.cmdSave.Click += new System.EventHandler(this.cmdSave_Click);
            // 
            // label28
            // 
            this.label28.AutoSize = true;
            this.label28.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label28.Location = new System.Drawing.Point(642, 118);
            this.label28.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(151, 17);
            this.label28.TabIndex = 410;
            this.label28.Text = "Traffic Instruction  :";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.button1.Location = new System.Drawing.Point(742, 641);
            this.button1.Margin = new System.Windows.Forms.Padding(4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(112, 53);
            this.button1.TabIndex = 411;
            this.button1.Text = "&Print Packing List";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Visible = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // txtAddress3_Shippto
            // 
            this.txtAddress3_Shippto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAddress3_Shippto.Enabled = false;
            this.txtAddress3_Shippto.Location = new System.Drawing.Point(832, 229);
            this.txtAddress3_Shippto.Margin = new System.Windows.Forms.Padding(4);
            this.txtAddress3_Shippto.MaxLength = 50;
            this.txtAddress3_Shippto.Name = "txtAddress3_Shippto";
            this.txtAddress3_Shippto.Size = new System.Drawing.Size(442, 22);
            this.txtAddress3_Shippto.TabIndex = 415;
            this.txtAddress3_Shippto.Visible = false;
            // 
            // txtAddress2_Shippto
            // 
            this.txtAddress2_Shippto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAddress2_Shippto.Enabled = false;
            this.txtAddress2_Shippto.Location = new System.Drawing.Point(832, 254);
            this.txtAddress2_Shippto.Margin = new System.Windows.Forms.Padding(4);
            this.txtAddress2_Shippto.MaxLength = 50;
            this.txtAddress2_Shippto.Name = "txtAddress2_Shippto";
            this.txtAddress2_Shippto.Size = new System.Drawing.Size(442, 22);
            this.txtAddress2_Shippto.TabIndex = 414;
            this.txtAddress2_Shippto.Visible = false;
            // 
            // txtAddress3_billto
            // 
            this.txtAddress3_billto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAddress3_billto.Enabled = false;
            this.txtAddress3_billto.Location = new System.Drawing.Point(133, 202);
            this.txtAddress3_billto.Margin = new System.Windows.Forms.Padding(4);
            this.txtAddress3_billto.MaxLength = 50;
            this.txtAddress3_billto.Name = "txtAddress3_billto";
            this.txtAddress3_billto.Size = new System.Drawing.Size(447, 22);
            this.txtAddress3_billto.TabIndex = 413;
            // 
            // txtAddress2_billto
            // 
            this.txtAddress2_billto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAddress2_billto.Enabled = false;
            this.txtAddress2_billto.Location = new System.Drawing.Point(133, 176);
            this.txtAddress2_billto.Margin = new System.Windows.Forms.Padding(4);
            this.txtAddress2_billto.MaxLength = 50;
            this.txtAddress2_billto.Name = "txtAddress2_billto";
            this.txtAddress2_billto.Size = new System.Drawing.Size(447, 22);
            this.txtAddress2_billto.TabIndex = 412;
            // 
            // cboRisk
            // 
            this.cboRisk.FormattingEnabled = true;
            this.cboRisk.Location = new System.Drawing.Point(834, 115);
            this.cboRisk.Margin = new System.Windows.Forms.Padding(4);
            this.cboRisk.Name = "cboRisk";
            this.cboRisk.Size = new System.Drawing.Size(335, 24);
            this.cboRisk.TabIndex = 9;
            this.cboRisk.SelectedIndexChanged += new System.EventHandler(this.cboRisk_SelectedIndexChanged);
            this.cboRisk.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cboRisk_KeyDown);
            // 
            // cmdAdd
            // 
            this.cmdAdd.Image = ((System.Drawing.Image)(resources.GetObject("cmdAdd.Image")));
            this.cmdAdd.Location = new System.Drawing.Point(1252, 114);
            this.cmdAdd.Margin = new System.Windows.Forms.Padding(4);
            this.cmdAdd.Name = "cmdAdd";
            this.cmdAdd.Size = new System.Drawing.Size(49, 39);
            this.cmdAdd.TabIndex = 418;
            this.cmdAdd.UseVisualStyleBackColor = true;
            this.cmdAdd.Click += new System.EventHandler(this.cmdAdd_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Red;
            this.label3.Location = new System.Drawing.Point(128, 326);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(128, 17);
            this.label3.TabIndex = 420;
            this.label3.Text = "F2 For Search Item";
            // 
            // txtAddress4_billto
            // 
            this.txtAddress4_billto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAddress4_billto.Enabled = false;
            this.txtAddress4_billto.Location = new System.Drawing.Point(133, 229);
            this.txtAddress4_billto.Margin = new System.Windows.Forms.Padding(4);
            this.txtAddress4_billto.MaxLength = 50;
            this.txtAddress4_billto.Name = "txtAddress4_billto";
            this.txtAddress4_billto.Size = new System.Drawing.Size(447, 22);
            this.txtAddress4_billto.TabIndex = 421;
            // 
            // txtAddress4_Shippto
            // 
            this.txtAddress4_Shippto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAddress4_Shippto.Location = new System.Drawing.Point(834, 172);
            this.txtAddress4_Shippto.Margin = new System.Windows.Forms.Padding(4);
            this.txtAddress4_Shippto.MaxLength = 50;
            this.txtAddress4_Shippto.Name = "txtAddress4_Shippto";
            this.txtAddress4_Shippto.Size = new System.Drawing.Size(335, 22);
            this.txtAddress4_Shippto.TabIndex = 11;
            this.txtAddress4_Shippto.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtAddress4_Shippto_KeyDown);
            // 
            // txtinvdate
            // 
            this.txtinvdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtinvdate.Location = new System.Drawing.Point(133, 36);
            this.txtinvdate.Margin = new System.Windows.Forms.Padding(4);
            this.txtinvdate.Mask = "00/00/0000";
            this.txtinvdate.Name = "txtinvdate";
            this.txtinvdate.Size = new System.Drawing.Size(103, 24);
            this.txtinvdate.TabIndex = 1;
            this.txtinvdate.ValidatingType = typeof(System.DateTime);
            this.txtinvdate.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtinvdate_KeyDown_1);
            // 
            // txtpodate
            // 
            this.txtpodate.Location = new System.Drawing.Point(807, 13);
            this.txtpodate.Margin = new System.Windows.Forms.Padding(4);
            this.txtpodate.Mask = "00/00/0000";
            this.txtpodate.Name = "txtpodate";
            this.txtpodate.Size = new System.Drawing.Size(103, 22);
            this.txtpodate.TabIndex = 3;
            this.txtpodate.ValidatingType = typeof(System.DateTime);
            this.txtpodate.Visible = false;
            this.txtpodate.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtpodate_KeyDown_1);
            // 
            // txtGRDate
            // 
            this.txtGRDate.Location = new System.Drawing.Point(1035, 11);
            this.txtGRDate.Margin = new System.Windows.Forms.Padding(4);
            this.txtGRDate.Mask = "00/00/0000";
            this.txtGRDate.Name = "txtGRDate";
            this.txtGRDate.Size = new System.Drawing.Size(103, 22);
            this.txtGRDate.TabIndex = 5;
            this.txtGRDate.ValidatingType = typeof(System.DateTime);
            this.txtGRDate.Visible = false;
            this.txtGRDate.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtGRDate_KeyDown_1);
            // 
            // txtPAN_Shippto
            // 
            this.txtPAN_Shippto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPAN_Shippto.Enabled = false;
            this.txtPAN_Shippto.Location = new System.Drawing.Point(1044, 263);
            this.txtPAN_Shippto.Margin = new System.Windows.Forms.Padding(4);
            this.txtPAN_Shippto.MaxLength = 50;
            this.txtPAN_Shippto.Name = "txtPAN_Shippto";
            this.txtPAN_Shippto.Size = new System.Drawing.Size(229, 22);
            this.txtPAN_Shippto.TabIndex = 423;
            this.txtPAN_Shippto.Visible = false;
            // 
            // cboUnit1
            // 
            this.cboUnit1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.cboUnit1.FormattingEnabled = true;
            this.cboUnit1.Location = new System.Drawing.Point(877, 319);
            this.cboUnit1.Margin = new System.Windows.Forms.Padding(4);
            this.cboUnit1.Name = "cboUnit1";
            this.cboUnit1.Size = new System.Drawing.Size(85, 24);
            this.cboUnit1.TabIndex = 9;
            this.cboUnit1.Visible = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(828, 322);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(47, 17);
            this.label1.TabIndex = 425;
            this.label1.Text = "Unit :";
            this.label1.Visible = false;
            // 
            // cboUnit2
            // 
            this.cboUnit2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.cboUnit2.FormattingEnabled = true;
            this.cboUnit2.Location = new System.Drawing.Point(964, 318);
            this.cboUnit2.Margin = new System.Windows.Forms.Padding(4);
            this.cboUnit2.Name = "cboUnit2";
            this.cboUnit2.Size = new System.Drawing.Size(75, 24);
            this.cboUnit2.TabIndex = 10;
            this.cboUnit2.Visible = false;
            this.cboUnit2.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // txtAmt
            // 
            this.txtAmt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAmt.Enabled = false;
            this.txtAmt.Location = new System.Drawing.Point(1133, 645);
            this.txtAmt.Margin = new System.Windows.Forms.Padding(4);
            this.txtAmt.MaxLength = 50;
            this.txtAmt.Name = "txtAmt";
            this.txtAmt.Size = new System.Drawing.Size(111, 22);
            this.txtAmt.TabIndex = 426;
            this.txtAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtAmt.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(1052, 646);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(72, 17);
            this.label2.TabIndex = 427;
            this.label2.Text = "Amount :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(642, 145);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(174, 17);
            this.label6.TabIndex = 428;
            this.label6.Text = "Nature Of Precessing :";
            // 
            // cmdSearch
            // 
            this.cmdSearch.BackColor = System.Drawing.Color.White;
            this.cmdSearch.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmdSearch.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdSearch.ForeColor = System.Drawing.Color.Black;
            this.cmdSearch.Image = ((System.Drawing.Image)(resources.GetObject("cmdSearch.Image")));
            this.cmdSearch.Location = new System.Drawing.Point(297, 6);
            this.cmdSearch.Name = "cmdSearch";
            this.cmdSearch.Size = new System.Drawing.Size(111, 55);
            this.cmdSearch.TabIndex = 429;
            this.cmdSearch.Text = "S&earch";
            this.cmdSearch.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.cmdSearch.UseVisualStyleBackColor = false;
            this.cmdSearch.Click += new System.EventHandler(this.cmdSearch_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(642, 171);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(121, 17);
            this.label7.TabIndex = 430;
            this.label7.Text = "E. Way Bill No :";
            // 
            // frmDeliveryNote
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1333, 734);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.cmdSearch);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtAmt);
            this.Controls.Add(this.cboUnit2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cboUnit1);
            this.Controls.Add(this.txtPAN_Shippto);
            this.Controls.Add(this.txtGRDate);
            this.Controls.Add(this.txtpodate);
            this.Controls.Add(this.txtinvdate);
            this.Controls.Add(this.txtAddress4_Shippto);
            this.Controls.Add(this.txtAddress4_billto);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cmdAdd);
            this.Controls.Add(this.cboRisk);
            this.Controls.Add(this.txtAddress3_Shippto);
            this.Controls.Add(this.txtAddress2_Shippto);
            this.Controls.Add(this.txtAddress3_billto);
            this.Controls.Add(this.txtAddress2_billto);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label28);
            this.Controls.Add(this.label33);
            this.Controls.Add(this.cmdDelete);
            this.Controls.Add(this.cmdPrint);
            this.Controls.Add(this.cmdExit);
            this.Controls.Add(this.cmdRef);
            this.Controls.Add(this.cmdSave);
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
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtpan);
            this.Controls.Add(this.dgv);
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
            this.Controls.Add(this.label9);
            this.Controls.Add(this.txtGrNo);
            this.Controls.Add(this.txtPONo);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtInvNo);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmDeliveryNote";
            this.Text = "Challan Entry ...";
            this.Load += new System.EventHandler(this.frmDeliveryNote_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtpan;
        private System.Windows.Forms.DataGridView dgv;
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
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtGrNo;
        private System.Windows.Forms.TextBox txtPONo;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtInvNo;
        private System.Windows.Forms.Label label4;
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
        private System.Windows.Forms.Label label33;
        private System.Windows.Forms.Button cmdDelete;
        private System.Windows.Forms.Button cmdPrint;
        private System.Windows.Forms.Button cmdExit;
        private System.Windows.Forms.Button cmdRef;
        private System.Windows.Forms.Button cmdSave;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox txtAddress3_Shippto;
        private System.Windows.Forms.TextBox txtAddress2_Shippto;
        private System.Windows.Forms.TextBox txtAddress3_billto;
        private System.Windows.Forms.TextBox txtAddress2_billto;
        private System.Windows.Forms.ComboBox cboRisk;
        private System.Windows.Forms.Button cmdAdd;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtAddress4_billto;
        private System.Windows.Forms.TextBox txtAddress4_Shippto;
        private System.Windows.Forms.MaskedTextBox txtinvdate;
        private System.Windows.Forms.MaskedTextBox txtpodate;
        private System.Windows.Forms.MaskedTextBox txtGRDate;
        private System.Windows.Forms.TextBox txtPAN_Shippto;
        private System.Windows.Forms.ComboBox cboUnit1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cboUnit2;
        private System.Windows.Forms.TextBox txtAmt;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button cmdSearch;
        private System.Windows.Forms.Label label7;
    }
}
namespace Soft
{
    partial class frmItem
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
            this.label8 = new System.Windows.Forms.Label();
            this.txtitem = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtrate = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtop = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.cmdref = new System.Windows.Forms.Button();
            this.cmdExit = new System.Windows.Forms.Button();
            this.cmdDelete = new System.Windows.Forms.Button();
            this.cmdSave = new System.Windows.Forms.Button();
            this.cbogp = new System.Windows.Forms.ComboBox();
            this.lblId = new System.Windows.Forms.Label();
            this.cbounit = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtHSNcode = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtgstrate = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(5, 20);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(117, 17);
            this.label8.TabIndex = 43;
            this.label8.Text = "Group Master :";
            // 
            // txtitem
            // 
            this.txtitem.Location = new System.Drawing.Point(128, 47);
            this.txtitem.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtitem.MaxLength = 40;
            this.txtitem.Name = "txtitem";
            this.txtitem.Size = new System.Drawing.Size(389, 22);
            this.txtitem.TabIndex = 1;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(7, 50);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(84, 17);
            this.label6.TabIndex = 45;
            this.label6.Text = "Item Name";
            // 
            // txtrate
            // 
            this.txtrate.Location = new System.Drawing.Point(128, 110);
            this.txtrate.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtrate.MaxLength = 50;
            this.txtrate.Name = "txtrate";
            this.txtrate.Size = new System.Drawing.Size(104, 22);
            this.txtrate.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(7, 111);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(71, 17);
            this.label1.TabIndex = 47;
            this.label1.Text = "Rate/Kg.";
            // 
            // txtop
            // 
            this.txtop.Location = new System.Drawing.Point(837, 124);
            this.txtop.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtop.MaxLength = 50;
            this.txtop.Name = "txtop";
            this.txtop.Size = new System.Drawing.Size(65, 22);
            this.txtop.TabIndex = 3;
            this.txtop.Visible = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(833, 128);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(98, 17);
            this.label2.TabIndex = 49;
            this.label2.Text = "Opening/Kg.";
            this.label2.Visible = false;
            // 
            // dgv
            // 
            this.dgv.BackgroundColor = System.Drawing.Color.Honeydew;
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnKeystroke;
            this.dgv.Location = new System.Drawing.Point(9, 188);
            this.dgv.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgv.Name = "dgv";
            this.dgv.RowHeadersWidth = 51;
            this.dgv.Size = new System.Drawing.Size(1007, 464);
            this.dgv.TabIndex = 7;
            this.dgv.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellClick);
            this.dgv.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellContentClick);
            // 
            // cmdref
            // 
            this.cmdref.Location = new System.Drawing.Point(355, 133);
            this.cmdref.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmdref.Name = "cmdref";
            this.cmdref.Size = new System.Drawing.Size(80, 43);
            this.cmdref.TabIndex = 8;
            this.cmdref.Text = "&Refresh";
            this.cmdref.UseVisualStyleBackColor = true;
            this.cmdref.Click += new System.EventHandler(this.cmdRef_Click);
            // 
            // cmdExit
            // 
            this.cmdExit.Location = new System.Drawing.Point(619, 133);
            this.cmdExit.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmdExit.Name = "cmdExit";
            this.cmdExit.Size = new System.Drawing.Size(80, 43);
            this.cmdExit.TabIndex = 8;
            this.cmdExit.Text = "&Exit";
            this.cmdExit.UseVisualStyleBackColor = true;
            this.cmdExit.Click += new System.EventHandler(this.cmdExit_Click);
            // 
            // cmdDelete
            // 
            this.cmdDelete.Location = new System.Drawing.Point(528, 133);
            this.cmdDelete.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmdDelete.Name = "cmdDelete";
            this.cmdDelete.Size = new System.Drawing.Size(80, 43);
            this.cmdDelete.TabIndex = 7;
            this.cmdDelete.Text = "&Delete";
            this.cmdDelete.UseVisualStyleBackColor = true;
            this.cmdDelete.Click += new System.EventHandler(this.cmdDelete_Click);
            // 
            // cmdSave
            // 
            this.cmdSave.Location = new System.Drawing.Point(441, 133);
            this.cmdSave.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmdSave.Name = "cmdSave";
            this.cmdSave.Size = new System.Drawing.Size(80, 43);
            this.cmdSave.TabIndex = 6;
            this.cmdSave.Text = "&Save";
            this.cmdSave.UseVisualStyleBackColor = true;
            this.cmdSave.Click += new System.EventHandler(this.cmdSave_Click);
            // 
            // cbogp
            // 
            this.cbogp.BackColor = System.Drawing.Color.White;
            this.cbogp.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbogp.FormattingEnabled = true;
            this.cbogp.Location = new System.Drawing.Point(128, 16);
            this.cbogp.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cbogp.Name = "cbogp";
            this.cbogp.Size = new System.Drawing.Size(389, 25);
            this.cbogp.TabIndex = 0;
            this.cbogp.SelectedIndexChanged += new System.EventHandler(this.cbogp_SelectedIndexChanged);
            // 
            // lblId
            // 
            this.lblId.AutoSize = true;
            this.lblId.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblId.Location = new System.Drawing.Point(527, 20);
            this.lblId.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblId.Name = "lblId";
            this.lblId.Size = new System.Drawing.Size(0, 17);
            this.lblId.TabIndex = 50;
            // 
            // cbounit
            // 
            this.cbounit.BackColor = System.Drawing.Color.White;
            this.cbounit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbounit.FormattingEnabled = true;
            this.cbounit.Location = new System.Drawing.Point(128, 143);
            this.cbounit.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cbounit.Name = "cbounit";
            this.cbounit.Size = new System.Drawing.Size(104, 25);
            this.cbounit.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(7, 145);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(47, 17);
            this.label3.TabIndex = 52;
            this.label3.Text = "Unit :";
            // 
            // txtHSNcode
            // 
            this.txtHSNcode.Location = new System.Drawing.Point(128, 79);
            this.txtHSNcode.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtHSNcode.MaxLength = 10;
            this.txtHSNcode.Name = "txtHSNcode";
            this.txtHSNcode.Size = new System.Drawing.Size(104, 22);
            this.txtHSNcode.TabIndex = 2;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(7, 82);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(82, 17);
            this.label4.TabIndex = 54;
            this.label4.Text = "HSN Code";
            // 
            // txtgstrate
            // 
            this.txtgstrate.Location = new System.Drawing.Point(251, 146);
            this.txtgstrate.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtgstrate.MaxLength = 5;
            this.txtgstrate.Name = "txtgstrate";
            this.txtgstrate.Size = new System.Drawing.Size(60, 22);
            this.txtgstrate.TabIndex = 5;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(244, 124);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(79, 17);
            this.label5.TabIndex = 56;
            this.label5.Text = "GST Rate";
            // 
            // frmItem
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1016, 667);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtgstrate);
            this.Controls.Add(this.txtHSNcode);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.cbounit);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lblId);
            this.Controls.Add(this.cbogp);
            this.Controls.Add(this.cmdref);
            this.Controls.Add(this.cmdExit);
            this.Controls.Add(this.cmdDelete);
            this.Controls.Add(this.cmdSave);
            this.Controls.Add(this.dgv);
            this.Controls.Add(this.txtop);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtrate);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtitem);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label8);
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.Name = "frmItem";
            this.Text = "Item Master";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmItem_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtitem;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtrate;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtop;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.Button cmdref;
        private System.Windows.Forms.Button cmdExit;
        private System.Windows.Forms.Button cmdDelete;
        private System.Windows.Forms.Button cmdSave;
        private System.Windows.Forms.ComboBox cbogp;
        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.ComboBox cbounit;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtHSNcode;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtgstrate;
        private System.Windows.Forms.Label label5;
    }
}
namespace DATA_BASE_CONNECTED_LAYER
{
    partial class AddRecord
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
            this.lblPNO = new System.Windows.Forms.Label();
            this.lblPNAME = new System.Windows.Forms.Label();
            this.txtPNO = new System.Windows.Forms.TextBox();
            this.txtPNAME = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.lblBUDGET = new System.Windows.Forms.Label();
            this.txtBUDGET = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // lblPNO
            // 
            this.lblPNO.AutoSize = true;
            this.lblPNO.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.lblPNO.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPNO.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblPNO.Location = new System.Drawing.Point(141, 96);
            this.lblPNO.Name = "lblPNO";
            this.lblPNO.Size = new System.Drawing.Size(69, 29);
            this.lblPNO.TabIndex = 0;
            this.lblPNO.Text = "PNO";
            // 
            // lblPNAME
            // 
            this.lblPNAME.AutoSize = true;
            this.lblPNAME.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.lblPNAME.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPNAME.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblPNAME.Location = new System.Drawing.Point(141, 155);
            this.lblPNAME.Name = "lblPNAME";
            this.lblPNAME.Size = new System.Drawing.Size(103, 29);
            this.lblPNAME.TabIndex = 2;
            this.lblPNAME.Text = "PNAME";
            // 
            // txtPNO
            // 
            this.txtPNO.Location = new System.Drawing.Point(314, 96);
            this.txtPNO.Name = "txtPNO";
            this.txtPNO.Size = new System.Drawing.Size(269, 26);
            this.txtPNO.TabIndex = 3;
            // 
            // txtPNAME
            // 
            this.txtPNAME.Location = new System.Drawing.Point(314, 159);
            this.txtPNAME.Name = "txtPNAME";
            this.txtPNAME.Size = new System.Drawing.Size(269, 26);
            this.txtPNAME.TabIndex = 4;
            // 
            // btnAdd
            // 
            this.btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnAdd.Location = new System.Drawing.Point(315, 289);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(268, 58);
            this.btnAdd.TabIndex = 5;
            this.btnAdd.Text = "Add Record";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // lblBUDGET
            // 
            this.lblBUDGET.AutoSize = true;
            this.lblBUDGET.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.lblBUDGET.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBUDGET.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblBUDGET.Location = new System.Drawing.Point(141, 227);
            this.lblBUDGET.Name = "lblBUDGET";
            this.lblBUDGET.Size = new System.Drawing.Size(119, 29);
            this.lblBUDGET.TabIndex = 6;
            this.lblBUDGET.Text = "BUDGET";
            // 
            // txtBUDGET
            // 
            this.txtBUDGET.Location = new System.Drawing.Point(314, 231);
            this.txtBUDGET.Name = "txtBUDGET";
            this.txtBUDGET.Size = new System.Drawing.Size(269, 26);
            this.txtBUDGET.TabIndex = 7;
            // 
            // AddRecord
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(914, 646);
            this.Controls.Add(this.txtBUDGET);
            this.Controls.Add(this.lblBUDGET);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.txtPNAME);
            this.Controls.Add(this.txtPNO);
            this.Controls.Add(this.lblPNAME);
            this.Controls.Add(this.lblPNO);
            this.Name = "AddRecord";
            this.Text = "AddRecord";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblPNO;
        private System.Windows.Forms.Label lblPNAME;
        private System.Windows.Forms.TextBox txtPNO;
        private System.Windows.Forms.TextBox txtPNAME;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Label lblBUDGET;
        private System.Windows.Forms.TextBox txtBUDGET;
    }
}
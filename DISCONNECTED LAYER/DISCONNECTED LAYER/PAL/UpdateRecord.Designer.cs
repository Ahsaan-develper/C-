namespace DISCONNECTED_LAYER.PAL
{
    partial class UpdateRecord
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
            this.btnupdateRecord = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txtdoctname = new System.Windows.Forms.TextBox();
            this.lblDoctorName = new System.Windows.Forms.Label();
            this.txthopid = new System.Windows.Forms.TextBox();
            this.lblHospitalid = new System.Windows.Forms.Label();
            this.lblDoctorid = new System.Windows.Forms.Label();
            this.cmbupdate = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // btnupdateRecord
            // 
            this.btnupdateRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnupdateRecord.ForeColor = System.Drawing.Color.Blue;
            this.btnupdateRecord.Location = new System.Drawing.Point(468, 389);
            this.btnupdateRecord.Name = "btnupdateRecord";
            this.btnupdateRecord.Size = new System.Drawing.Size(303, 52);
            this.btnupdateRecord.TabIndex = 15;
            this.btnupdateRecord.Text = "Update Record";
            this.btnupdateRecord.UseVisualStyleBackColor = true;
            this.btnupdateRecord.Click += new System.EventHandler(this.btnupdateRecord_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Blue;
            this.label1.Location = new System.Drawing.Point(309, 57);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(566, 69);
            this.label1.TabIndex = 14;
            this.label1.Text = "Update The Record";
            // 
            // txtdoctname
            // 
            this.txtdoctname.Location = new System.Drawing.Point(468, 248);
            this.txtdoctname.Name = "txtdoctname";
            this.txtdoctname.Size = new System.Drawing.Size(304, 26);
            this.txtdoctname.TabIndex = 13;
            // 
            // lblDoctorName
            // 
            this.lblDoctorName.AutoSize = true;
            this.lblDoctorName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDoctorName.ForeColor = System.Drawing.Color.Blue;
            this.lblDoctorName.Location = new System.Drawing.Point(256, 245);
            this.lblDoctorName.Name = "lblDoctorName";
            this.lblDoctorName.Size = new System.Drawing.Size(166, 29);
            this.lblDoctorName.TabIndex = 12;
            this.lblDoctorName.Text = "Doctor Name";
            // 
            // txthopid
            // 
            this.txthopid.Location = new System.Drawing.Point(468, 316);
            this.txthopid.Name = "txthopid";
            this.txthopid.Size = new System.Drawing.Size(304, 26);
            this.txthopid.TabIndex = 11;
            // 
            // lblHospitalid
            // 
            this.lblHospitalid.AutoSize = true;
            this.lblHospitalid.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHospitalid.ForeColor = System.Drawing.Color.Blue;
            this.lblHospitalid.Location = new System.Drawing.Point(256, 312);
            this.lblHospitalid.Name = "lblHospitalid";
            this.lblHospitalid.Size = new System.Drawing.Size(141, 29);
            this.lblHospitalid.TabIndex = 10;
            this.lblHospitalid.Text = "Hospital ID";
            // 
            // lblDoctorid
            // 
            this.lblDoctorid.AutoSize = true;
            this.lblDoctorid.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDoctorid.ForeColor = System.Drawing.Color.Blue;
            this.lblDoctorid.Location = new System.Drawing.Point(256, 192);
            this.lblDoctorid.Name = "lblDoctorid";
            this.lblDoctorid.Size = new System.Drawing.Size(122, 29);
            this.lblDoctorid.TabIndex = 8;
            this.lblDoctorid.Text = "Doctor ID";
            // 
            // cmbupdate
            // 
            this.cmbupdate.FormattingEnabled = true;
            this.cmbupdate.Location = new System.Drawing.Point(467, 192);
            this.cmbupdate.Name = "cmbupdate";
            this.cmbupdate.Size = new System.Drawing.Size(304, 28);
            this.cmbupdate.TabIndex = 16;
            this.cmbupdate.SelectedIndexChanged += new System.EventHandler(this.cmbupdate_SelectedIndexChanged);
            // 
            // UpdateRecord
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1149, 755);
            this.Controls.Add(this.cmbupdate);
            this.Controls.Add(this.btnupdateRecord);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtdoctname);
            this.Controls.Add(this.lblDoctorName);
            this.Controls.Add(this.txthopid);
            this.Controls.Add(this.lblHospitalid);
            this.Controls.Add(this.lblDoctorid);
            this.Name = "UpdateRecord";
            this.Text = "UpdateRecord";
            this.Load += new System.EventHandler(this.UpdateRecord_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnupdateRecord;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtdoctname;
        private System.Windows.Forms.Label lblDoctorName;
        private System.Windows.Forms.TextBox txthopid;
        private System.Windows.Forms.Label lblHospitalid;
        private System.Windows.Forms.Label lblDoctorid;
        private System.Windows.Forms.ComboBox cmbupdate;
    }
}
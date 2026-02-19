namespace DISCONNECTED_LAYER.PAL
{
    partial class Add_Record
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
            this.lblDoctorid = new System.Windows.Forms.Label();
            this.txtDoctid = new System.Windows.Forms.TextBox();
            this.txthodpitalid = new System.Windows.Forms.TextBox();
            this.lblHospitalid = new System.Windows.Forms.Label();
            this.txtDoctName = new System.Windows.Forms.TextBox();
            this.lblDoctorName = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnAddRecord = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblDoctorid
            // 
            this.lblDoctorid.AutoSize = true;
            this.lblDoctorid.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDoctorid.ForeColor = System.Drawing.Color.Blue;
            this.lblDoctorid.Location = new System.Drawing.Point(254, 169);
            this.lblDoctorid.Name = "lblDoctorid";
            this.lblDoctorid.Size = new System.Drawing.Size(105, 29);
            this.lblDoctorid.TabIndex = 0;
            this.lblDoctorid.Text = "Doct_ID";
            // 
            // txtDoctid
            // 
            this.txtDoctid.Location = new System.Drawing.Point(466, 173);
            this.txtDoctid.Name = "txtDoctid";
            this.txtDoctid.Size = new System.Drawing.Size(304, 26);
            this.txtDoctid.TabIndex = 1;
            // 
            // txthodpitalid
            // 
            this.txthodpitalid.Location = new System.Drawing.Point(466, 293);
            this.txthodpitalid.Name = "txthodpitalid";
            this.txthodpitalid.Size = new System.Drawing.Size(304, 26);
            this.txthodpitalid.TabIndex = 3;
            // 
            // lblHospitalid
            // 
            this.lblHospitalid.AutoSize = true;
            this.lblHospitalid.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHospitalid.ForeColor = System.Drawing.Color.Blue;
            this.lblHospitalid.Location = new System.Drawing.Point(254, 289);
            this.lblHospitalid.Name = "lblHospitalid";
            this.lblHospitalid.Size = new System.Drawing.Size(145, 29);
            this.lblHospitalid.TabIndex = 2;
            this.lblHospitalid.Text = "Hospital_id";
            this.lblHospitalid.Click += new System.EventHandler(this.lblHospitalid_Click);
            // 
            // txtDoctName
            // 
            this.txtDoctName.Location = new System.Drawing.Point(466, 225);
            this.txtDoctName.Name = "txtDoctName";
            this.txtDoctName.Size = new System.Drawing.Size(304, 26);
            this.txtDoctName.TabIndex = 5;
            this.txtDoctName.TextChanged += new System.EventHandler(this.textBox3_TextChanged);
            // 
            // lblDoctorName
            // 
            this.lblDoctorName.AutoSize = true;
            this.lblDoctorName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDoctorName.ForeColor = System.Drawing.Color.Blue;
            this.lblDoctorName.Location = new System.Drawing.Point(254, 222);
            this.lblDoctorName.Name = "lblDoctorName";
            this.lblDoctorName.Size = new System.Drawing.Size(142, 29);
            this.lblDoctorName.TabIndex = 4;
            this.lblDoctorName.Text = "Doc_Name";
            this.lblDoctorName.Click += new System.EventHandler(this.lblDoctorName_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Blue;
            this.label1.Location = new System.Drawing.Point(307, 34);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(493, 69);
            this.label1.TabIndex = 6;
            this.label1.Text = "Add New Record";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // btnAddRecord
            // 
            this.btnAddRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddRecord.ForeColor = System.Drawing.Color.Blue;
            this.btnAddRecord.Location = new System.Drawing.Point(466, 366);
            this.btnAddRecord.Name = "btnAddRecord";
            this.btnAddRecord.Size = new System.Drawing.Size(303, 52);
            this.btnAddRecord.TabIndex = 7;
            this.btnAddRecord.Text = "Add Record";
            this.btnAddRecord.UseVisualStyleBackColor = true;
            this.btnAddRecord.Click += new System.EventHandler(this.btnAddRecord_Click);
            // 
            // Add_Record
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1074, 656);
            this.Controls.Add(this.btnAddRecord);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtDoctName);
            this.Controls.Add(this.lblDoctorName);
            this.Controls.Add(this.txthodpitalid);
            this.Controls.Add(this.lblHospitalid);
            this.Controls.Add(this.txtDoctid);
            this.Controls.Add(this.lblDoctorid);
            this.Name = "Add_Record";
            this.Text = "Add_Record";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblDoctorid;
        private System.Windows.Forms.TextBox txtDoctid;
        private System.Windows.Forms.TextBox txthodpitalid;
        private System.Windows.Forms.Label lblHospitalid;
        private System.Windows.Forms.TextBox txtDoctName;
        private System.Windows.Forms.Label lblDoctorName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnAddRecord;
    }
}
namespace DISCONNECTED_LAYER.PAL
{
    partial class DeleteRecord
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
            this.btndelete = new System.Windows.Forms.Button();
            this.txtDoctName = new System.Windows.Forms.TextBox();
            this.txthodpitalid = new System.Windows.Forms.TextBox();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.lbldocid = new System.Windows.Forms.Label();
            this.lblhospid = new System.Windows.Forms.Label();
            this.lbldoctName = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btndelete
            // 
            this.btndelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btndelete.ForeColor = System.Drawing.Color.Blue;
            this.btndelete.Location = new System.Drawing.Point(371, 424);
            this.btndelete.Name = "btndelete";
            this.btndelete.Size = new System.Drawing.Size(303, 52);
            this.btndelete.TabIndex = 11;
            this.btndelete.Text = "Delete Record";
            this.btndelete.UseVisualStyleBackColor = true;
            this.btndelete.Click += new System.EventHandler(this.btndelete_Click);
            // 
            // txtDoctName
            // 
            this.txtDoctName.Location = new System.Drawing.Point(371, 283);
            this.txtDoctName.Name = "txtDoctName";
            this.txtDoctName.Size = new System.Drawing.Size(304, 26);
            this.txtDoctName.TabIndex = 10;
            // 
            // txthodpitalid
            // 
            this.txthodpitalid.Location = new System.Drawing.Point(371, 351);
            this.txthodpitalid.Name = "txthodpitalid";
            this.txthodpitalid.Size = new System.Drawing.Size(304, 26);
            this.txthodpitalid.TabIndex = 9;
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(371, 216);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(303, 28);
            this.comboBox1.TabIndex = 12;
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Blue;
            this.label2.Location = new System.Drawing.Point(304, 42);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(546, 69);
            this.label2.TabIndex = 13;
            this.label2.Text = "Delete The Record";
            // 
            // lbldocid
            // 
            this.lbldocid.AutoSize = true;
            this.lbldocid.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbldocid.ForeColor = System.Drawing.Color.Blue;
            this.lbldocid.Location = new System.Drawing.Point(158, 212);
            this.lbldocid.Name = "lbldocid";
            this.lbldocid.Size = new System.Drawing.Size(122, 29);
            this.lbldocid.TabIndex = 14;
            this.lbldocid.Text = "Doctor ID";
            // 
            // lblhospid
            // 
            this.lblhospid.AutoSize = true;
            this.lblhospid.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblhospid.ForeColor = System.Drawing.Color.Blue;
            this.lblhospid.Location = new System.Drawing.Point(158, 347);
            this.lblhospid.Name = "lblhospid";
            this.lblhospid.Size = new System.Drawing.Size(141, 29);
            this.lblhospid.TabIndex = 15;
            this.lblhospid.Text = "Hospital ID";
            // 
            // lbldoctName
            // 
            this.lbldoctName.AutoSize = true;
            this.lbldoctName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbldoctName.ForeColor = System.Drawing.Color.Blue;
            this.lbldoctName.Location = new System.Drawing.Point(158, 279);
            this.lbldoctName.Name = "lbldoctName";
            this.lbldoctName.Size = new System.Drawing.Size(166, 29);
            this.lbldoctName.TabIndex = 16;
            this.lbldoctName.Text = "Doctor Name";
            // 
            // DeleteRecord
            // 
            this.ClientSize = new System.Drawing.Size(1185, 707);
            this.Controls.Add(this.lbldoctName);
            this.Controls.Add(this.lblhospid);
            this.Controls.Add(this.lbldocid);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.btndelete);
            this.Controls.Add(this.txtDoctName);
            this.Controls.Add(this.txthodpitalid);
            this.Name = "DeleteRecord";
            this.Load += new System.EventHandler(this.DeleteRecord_Load_1);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btndeleterecord;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtDoctorName;
        private System.Windows.Forms.Label lblDoctorName;
        private System.Windows.Forms.TextBox txtHospID;
        private System.Windows.Forms.Label lblHospitalid;
        private System.Windows.Forms.Label lblDoctorid;
        private System.Windows.Forms.ComboBox cmbDoctid;
        private System.Windows.Forms.Button btndelete;
        private System.Windows.Forms.TextBox txtDoctName;
        private System.Windows.Forms.TextBox txthodpitalid;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lbldocid;
        private System.Windows.Forms.Label lblhospid;
        private System.Windows.Forms.Label lbldoctName;
    }
}
namespace form
{
    partial class Form1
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
            this.btn = new System.Windows.Forms.Button();
            this.lblStudent = new System.Windows.Forms.Label();
            this.drop = new System.Windows.Forms.ComboBox();
            this.txtAdd = new System.Windows.Forms.TextBox();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.cmbADD = new System.Windows.Forms.ComboBox();
            this.cmbHave = new System.Windows.Forms.ComboBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btn
            // 
            this.btn.BackColor = System.Drawing.Color.Red;
            this.btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn.ForeColor = System.Drawing.Color.White;
            this.btn.Location = new System.Drawing.Point(1, 12);
            this.btn.Name = "btn";
            this.btn.Size = new System.Drawing.Size(307, 56);
            this.btn.TabIndex = 0;
            this.btn.Text = "OFF";
            this.btn.UseVisualStyleBackColor = false;
            this.btn.Click += new System.EventHandler(this.btn_Click);
            // 
            // lblStudent
            // 
            this.lblStudent.AutoSize = true;
            this.lblStudent.Location = new System.Drawing.Point(333, 33);
            this.lblStudent.Name = "lblStudent";
            this.lblStudent.Size = new System.Drawing.Size(123, 20);
            this.lblStudent.TabIndex = 1;
            this.lblStudent.Text = "ADD STUDENT";
            // 
            // drop
            // 
            this.drop.FormattingEnabled = true;
            this.drop.Location = new System.Drawing.Point(750, 27);
            this.drop.Name = "drop";
            this.drop.Size = new System.Drawing.Size(121, 28);
            this.drop.TabIndex = 2;
            // 
            // txtAdd
            // 
            this.txtAdd.Location = new System.Drawing.Point(462, 27);
            this.txtAdd.Name = "txtAdd";
            this.txtAdd.Size = new System.Drawing.Size(247, 26);
            this.txtAdd.TabIndex = 3;
            // 
            // btnSubmit
            // 
            this.btnSubmit.Location = new System.Drawing.Point(462, 85);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(242, 39);
            this.btnSubmit.TabIndex = 4;
            this.btnSubmit.Text = "Submit";
            this.btnSubmit.UseVisualStyleBackColor = true;
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);
            // 
            // cmbADD
            // 
            this.cmbADD.FormattingEnabled = true;
            this.cmbADD.Location = new System.Drawing.Point(387, 235);
            this.cmbADD.Name = "cmbADD";
            this.cmbADD.Size = new System.Drawing.Size(178, 28);
            this.cmbADD.TabIndex = 5;
            // 
            // cmbHave
            // 
            this.cmbHave.FormattingEnabled = true;
            this.cmbHave.Items.AddRange(new object[] {
            "BSCS",
            "BSIT",
            "BSSE",
            "BSAI"});
            this.cmbHave.Location = new System.Drawing.Point(92, 235);
            this.cmbHave.Name = "cmbHave";
            this.cmbHave.Size = new System.Drawing.Size(199, 28);
            this.cmbHave.TabIndex = 6;
            this.cmbHave.SelectedIndexChanged += new System.EventHandler(this.comboBox2_SelectedIndexChanged);
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(92, 305);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(178, 51);
            this.btnAdd.TabIndex = 7;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(911, 540);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.cmbHave);
            this.Controls.Add(this.cmbADD);
            this.Controls.Add(this.btnSubmit);
            this.Controls.Add(this.txtAdd);
            this.Controls.Add(this.drop);
            this.Controls.Add(this.lblStudent);
            this.Controls.Add(this.btn);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn;
        private System.Windows.Forms.Label lblStudent;
        private System.Windows.Forms.ComboBox drop;
        private System.Windows.Forms.TextBox txtAdd;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.ComboBox cmbADD;
        private System.Windows.Forms.ComboBox cmbHave;
        private System.Windows.Forms.Button btnAdd;
    }
}


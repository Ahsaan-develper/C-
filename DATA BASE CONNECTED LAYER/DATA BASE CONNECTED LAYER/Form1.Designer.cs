namespace DATA_BASE_CONNECTED_LAYER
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
            this.btnDatabaseConnection = new System.Windows.Forms.Button();
            this.btnDataLoad = new System.Windows.Forms.Button();
            this.cmbDataLoad = new System.Windows.Forms.ComboBox();
            this.btnAddData = new System.Windows.Forms.Button();
            this.rich = new System.Windows.Forms.RichTextBox();
            this.btndatabaseconnect = new System.Windows.Forms.Button();
            this.btnLoad = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnDatabaseConnection
            // 
            this.btnDatabaseConnection.BackColor = System.Drawing.Color.Red;
            this.btnDatabaseConnection.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDatabaseConnection.ForeColor = System.Drawing.Color.White;
            this.btnDatabaseConnection.Location = new System.Drawing.Point(2, 12);
            this.btnDatabaseConnection.Name = "btnDatabaseConnection";
            this.btnDatabaseConnection.Size = new System.Drawing.Size(211, 83);
            this.btnDatabaseConnection.TabIndex = 0;
            this.btnDatabaseConnection.Text = "Database Connection";
            this.btnDatabaseConnection.UseVisualStyleBackColor = false;
            this.btnDatabaseConnection.Click += new System.EventHandler(this.btnDatabaseConnection_Click);
            // 
            // btnDataLoad
            // 
            this.btnDataLoad.BackColor = System.Drawing.Color.Red;
            this.btnDataLoad.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDataLoad.ForeColor = System.Drawing.Color.White;
            this.btnDataLoad.Location = new System.Drawing.Point(229, 12);
            this.btnDataLoad.Name = "btnDataLoad";
            this.btnDataLoad.Size = new System.Drawing.Size(209, 83);
            this.btnDataLoad.TabIndex = 1;
            this.btnDataLoad.Text = "Load Data";
            this.btnDataLoad.UseVisualStyleBackColor = false;
            this.btnDataLoad.Click += new System.EventHandler(this.btnDataLoad_Click);
            // 
            // cmbDataLoad
            // 
            this.cmbDataLoad.FormattingEnabled = true;
            this.cmbDataLoad.Location = new System.Drawing.Point(1, 126);
            this.cmbDataLoad.Name = "cmbDataLoad";
            this.cmbDataLoad.Size = new System.Drawing.Size(1025, 28);
            this.cmbDataLoad.TabIndex = 2;
            // 
            // btnAddData
            // 
            this.btnAddData.BackColor = System.Drawing.Color.Red;
            this.btnAddData.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddData.ForeColor = System.Drawing.Color.White;
            this.btnAddData.Location = new System.Drawing.Point(454, 12);
            this.btnAddData.Name = "btnAddData";
            this.btnAddData.Size = new System.Drawing.Size(207, 83);
            this.btnAddData.TabIndex = 3;
            this.btnAddData.Text = "Add Data";
            this.btnAddData.UseVisualStyleBackColor = false;
            this.btnAddData.Click += new System.EventHandler(this.btnAddData_Click);
            // 
            // rich
            // 
            this.rich.Location = new System.Drawing.Point(2, 301);
            this.rich.Name = "rich";
            this.rich.Size = new System.Drawing.Size(836, 352);
            this.rich.TabIndex = 4;
            this.rich.Text = "";
            this.rich.TextChanged += new System.EventHandler(this.rich_TextChanged);
            // 
            // btndatabaseconnect
            // 
            this.btndatabaseconnect.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btndatabaseconnect.Location = new System.Drawing.Point(683, 18);
            this.btndatabaseconnect.Name = "btndatabaseconnect";
            this.btndatabaseconnect.Size = new System.Drawing.Size(164, 76);
            this.btndatabaseconnect.TabIndex = 5;
            this.btndatabaseconnect.Text = "Connect ";
            this.btndatabaseconnect.UseVisualStyleBackColor = true;
            this.btndatabaseconnect.Click += new System.EventHandler(this.btndatabaseconnect_Click);
            // 
            // btnLoad
            // 
            this.btnLoad.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLoad.Location = new System.Drawing.Point(862, 19);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(164, 76);
            this.btnLoad.TabIndex = 6;
            this.btnLoad.Text = "Load";
            this.btnLoad.UseVisualStyleBackColor = true;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1038, 643);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.btndatabaseconnect);
            this.Controls.Add(this.rich);
            this.Controls.Add(this.btnAddData);
            this.Controls.Add(this.cmbDataLoad);
            this.Controls.Add(this.btnDataLoad);
            this.Controls.Add(this.btnDatabaseConnection);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnDatabaseConnection;
        private System.Windows.Forms.Button btnDataLoad;
        private System.Windows.Forms.ComboBox cmbDataLoad;
        private System.Windows.Forms.Button btnAddData;
        private System.Windows.Forms.RichTextBox rich;
        private System.Windows.Forms.Button btndatabaseconnect;
        private System.Windows.Forms.Button btnLoad;
    }
}


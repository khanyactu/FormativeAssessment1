namespace HomeAffairsDigitalIdentityProcessor
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblID = new System.Windows.Forms.Label();
            this.txtID = new System.Windows.Forms.TextBox();
            this.lblCitizen = new System.Windows.Forms.Label();
            this.cmbCitizen = new System.Windows.Forms.ComboBox();
            this.btnValidate = new System.Windows.Forms.Button();
            this.lblValidation = new System.Windows.Forms.Label();
            this.txtResults = new System.Windows.Forms.TextBox();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.picCoatOfArms = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.picCoatOfArms)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.14286F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.Green;
            this.lblTitle.Location = new System.Drawing.Point(444, 30);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(638, 39);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Home Affairs Digital Identity Processor";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(424, 98);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(164, 25);
            this.lblName.TabIndex = 1;
            this.lblName.Text = "Enter your Name:";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(646, 98);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(386, 29);
            this.txtName.TabIndex = 2;
            // 
            // lblID
            // 
            this.lblID.AutoSize = true;
            this.lblID.Location = new System.Drawing.Point(424, 163);
            this.lblID.Name = "lblID";
            this.lblID.Size = new System.Drawing.Size(131, 25);
            this.lblID.TabIndex = 3;
            this.lblID.Text = "Enter your ID:";
            // 
            // txtID
            // 
            this.txtID.Location = new System.Drawing.Point(646, 159);
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(386, 29);
            this.txtID.TabIndex = 4;
            // 
            // lblCitizen
            // 
            this.lblCitizen.AutoSize = true;
            this.lblCitizen.Location = new System.Drawing.Point(424, 225);
            this.lblCitizen.Name = "lblCitizen";
            this.lblCitizen.Size = new System.Drawing.Size(195, 25);
            this.lblCitizen.TabIndex = 5;
            this.lblCitizen.Text = "Choose your Citizen:";
            // 
            // cmbCitizen
            // 
            this.cmbCitizen.FormattingEnabled = true;
            this.cmbCitizen.Location = new System.Drawing.Point(646, 222);
            this.cmbCitizen.Name = "cmbCitizen";
            this.cmbCitizen.Size = new System.Drawing.Size(386, 32);
            this.cmbCitizen.TabIndex = 6;
            // 
            // btnValidate
            // 
            this.btnValidate.BackColor = System.Drawing.Color.Green;
            this.btnValidate.ForeColor = System.Drawing.Color.White;
            this.btnValidate.Location = new System.Drawing.Point(762, 274);
            this.btnValidate.Name = "btnValidate";
            this.btnValidate.Size = new System.Drawing.Size(153, 33);
            this.btnValidate.TabIndex = 7;
            this.btnValidate.Text = "Validate ID";
            this.btnValidate.UseVisualStyleBackColor = false;
            this.btnValidate.Click += new System.EventHandler(this.btnValidate_Click);
            // 
            // lblValidation
            // 
            this.lblValidation.AutoSize = true;
            this.lblValidation.Location = new System.Drawing.Point(646, 323);
            this.lblValidation.Name = "lblValidation";
            this.lblValidation.Size = new System.Drawing.Size(0, 25);
            this.lblValidation.TabIndex = 8;
            // 
            // txtResults
            // 
            this.txtResults.Location = new System.Drawing.Point(646, 370);
            this.txtResults.Multiline = true;
            this.txtResults.Name = "txtResults";
            this.txtResults.ReadOnly = true;
            this.txtResults.Size = new System.Drawing.Size(371, 160);
            this.txtResults.TabIndex = 9;
            // 
            // btnGenerate
            // 
            this.btnGenerate.BackColor = System.Drawing.Color.Green;
            this.btnGenerate.ForeColor = System.Drawing.Color.White;
            this.btnGenerate.Location = new System.Drawing.Point(762, 536);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(153, 33);
            this.btnGenerate.TabIndex = 10;
            this.btnGenerate.Text = "Generate profile";
            this.btnGenerate.UseVisualStyleBackColor = false;
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);
            // 
            // picCoatOfArms
            // 
            this.picCoatOfArms.Location = new System.Drawing.Point(12, 80);
            this.picCoatOfArms.Name = "picCoatOfArms";
            this.picCoatOfArms.Size = new System.Drawing.Size(380, 450);
            this.picCoatOfArms.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picCoatOfArms.TabIndex = 11;
            this.picCoatOfArms.TabStop = false;
            this.picCoatOfArms.Click += new System.EventHandler(this.picCoatOfArms_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(160)))), ((int)(((byte)(122)))));
            this.ClientSize = new System.Drawing.Size(1149, 603);
            this.Controls.Add(this.btnGenerate);
            this.Controls.Add(this.txtResults);
            this.Controls.Add(this.lblValidation);
            this.Controls.Add(this.btnValidate);
            this.Controls.Add(this.cmbCitizen);
            this.Controls.Add(this.lblCitizen);
            this.Controls.Add(this.txtID);
            this.Controls.Add(this.lblID);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.picCoatOfArms);
            this.Name = "Form1";
            this.Text = "Home Affairs Digital Identity Processor";
            ((System.ComponentModel.ISupportInitialize)(this.picCoatOfArms)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblID;
        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.Label lblCitizen;
        private System.Windows.Forms.ComboBox cmbCitizen;
        private System.Windows.Forms.Button btnValidate;
        private System.Windows.Forms.Label lblValidation;
        private System.Windows.Forms.TextBox txtResults;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.PictureBox picCoatOfArms;
    }
}
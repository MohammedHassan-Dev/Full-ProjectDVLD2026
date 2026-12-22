namespace DriverManagementSystem.People
{
    partial class frmShowPersonInfo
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
            this.pnlTitle = new System.Windows.Forms.Panel();
            this.lblTitls = new System.Windows.Forms.Label();
            this.pbpersondetail = new System.Windows.Forms.PictureBox();
            this.ctrlPersonCard1 = new DriverManagementSystem.People.Controls.ctrlPersonCard1();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlTitle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbpersondetail)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTitle
            // 
            this.pnlTitle.Controls.Add(this.lblTitls);
            this.pnlTitle.Controls.Add(this.pbpersondetail);
            this.pnlTitle.Location = new System.Drawing.Point(330, 27);
            this.pnlTitle.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlTitle.Name = "pnlTitle";
            this.pnlTitle.Size = new System.Drawing.Size(1028, 179);
            this.pnlTitle.TabIndex = 76;
            // 
            // lblTitls
            // 
            this.lblTitls.AutoSize = true;
            this.lblTitls.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitls.Location = new System.Drawing.Point(192, 54);
            this.lblTitls.Name = "lblTitls";
            this.lblTitls.Size = new System.Drawing.Size(261, 42);
            this.lblTitls.TabIndex = 1;
            this.lblTitls.Text = "Person Details";
            // 
            // pbpersondetail
            // 
            this.pbpersondetail.Image = global::DriverManagementSystem.Properties.Resources.user_data;
            this.pbpersondetail.Location = new System.Drawing.Point(21, 16);
            this.pbpersondetail.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pbpersondetail.Name = "pbpersondetail";
            this.pbpersondetail.Size = new System.Drawing.Size(188, 118);
            this.pbpersondetail.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbpersondetail.TabIndex = 0;
            this.pbpersondetail.TabStop = false;
            // 
            // ctrlPersonCard1
            // 
            this.ctrlPersonCard1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ctrlPersonCard1.Location = new System.Drawing.Point(145, 227);
            this.ctrlPersonCard1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.ctrlPersonCard1.Name = "ctrlPersonCard1";
            this.ctrlPersonCard1.Size = new System.Drawing.Size(1326, 528);
            this.ctrlPersonCard1.TabIndex = 77;
            // 
            // btnClose
            // 
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnClose.Image = global::DriverManagementSystem.Properties.Resources.error11;
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.Location = new System.Drawing.Point(719, 780);
            this.btnClose.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(188, 73);
            this.btnClose.TabIndex = 78;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // frmShowPersonInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1632, 901);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.ctrlPersonCard1);
            this.Controls.Add(this.pnlTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmShowPersonInfo";
            this.Text = "Show PersonInfo";
            this.Load += new System.EventHandler(this.frmShowPersonInfo_Load);
            this.pnlTitle.ResumeLayout(false);
            this.pnlTitle.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbpersondetail)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTitle;
        private System.Windows.Forms.Label lblTitls;
        private System.Windows.Forms.PictureBox pbpersondetail;
        private Controls.ctrlPersonCard1 ctrlPersonCard1;
        private System.Windows.Forms.Button btnClose;
    }
}
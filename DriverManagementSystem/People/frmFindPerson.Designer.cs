namespace DriverManagementSystem.People
{
    partial class FindPerson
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
            this.pbImageModeInPenal = new System.Windows.Forms.PictureBox();
            this.ctrlPersonCardWithFilter1 = new DriverManagementSystem.People.Controls.ctrlPersonCardWithFilter();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlTitle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbImageModeInPenal)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTitle
            // 
            this.pnlTitle.Controls.Add(this.lblTitls);
            this.pnlTitle.Controls.Add(this.pbImageModeInPenal);
            this.pnlTitle.Location = new System.Drawing.Point(349, 34);
            this.pnlTitle.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlTitle.Name = "pnlTitle";
            this.pnlTitle.Size = new System.Drawing.Size(1039, 147);
            this.pnlTitle.TabIndex = 75;
            // 
            // lblTitls
            // 
            this.lblTitls.AutoSize = true;
            this.lblTitls.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitls.Location = new System.Drawing.Point(230, 45);
            this.lblTitls.Name = "lblTitls";
            this.lblTitls.Size = new System.Drawing.Size(235, 46);
            this.lblTitls.TabIndex = 1;
            this.lblTitls.Text = "Find Person";
            // 
            // pbImageModeInPenal
            // 
            this.pbImageModeInPenal.Image = global::DriverManagementSystem.Properties.Resources.find;
            this.pbImageModeInPenal.Location = new System.Drawing.Point(40, 16);
            this.pbImageModeInPenal.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pbImageModeInPenal.Name = "pbImageModeInPenal";
            this.pbImageModeInPenal.Size = new System.Drawing.Size(184, 114);
            this.pbImageModeInPenal.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbImageModeInPenal.TabIndex = 0;
            this.pbImageModeInPenal.TabStop = false;
            // 
            // ctrlPersonCardWithFilter1
            // 
            this.ctrlPersonCardWithFilter1.BackColor = System.Drawing.Color.White;
            this.ctrlPersonCardWithFilter1.FilterEnabled = true;
            this.ctrlPersonCardWithFilter1.Location = new System.Drawing.Point(234, 185);
            this.ctrlPersonCardWithFilter1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.ctrlPersonCardWithFilter1.Name = "ctrlPersonCardWithFilter1";
            this.ctrlPersonCardWithFilter1.ShowAddPerson = true;
            this.ctrlPersonCardWithFilter1.Size = new System.Drawing.Size(1247, 664);
            this.ctrlPersonCardWithFilter1.TabIndex = 76;
            // 
            // btnClose
            // 
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnClose.Image = global::DriverManagementSystem.Properties.Resources.error11;
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.Location = new System.Drawing.Point(1318, 856);
            this.btnClose.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(163, 72);
            this.btnClose.TabIndex = 77;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // FindPerson
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1662, 966);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.ctrlPersonCardWithFilter1);
            this.Controls.Add(this.pnlTitle);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "FindPerson";
            this.Text = "frmFindPerson";
            this.pnlTitle.ResumeLayout(false);
            this.pnlTitle.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbImageModeInPenal)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTitle;
        private System.Windows.Forms.Label lblTitls;
        private System.Windows.Forms.PictureBox pbImageModeInPenal;
       // private Controls.ctrlPersonCardWithFilter ctrlPersonCardWithFilter1; im here under test
        private People.Controls.ctrlPersonCardWithFilter ctrlPersonCardWithFilter1;
        private System.Windows.Forms.Button btnClose;
    }
}
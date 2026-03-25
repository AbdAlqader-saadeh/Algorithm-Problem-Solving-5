namespace WindowsFormsApp2
{
    partial class frmMassageBox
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
            this.btnMassageBox = new System.Windows.Forms.Button();
            this.btnMassageBoxTitle = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnMassageBox
            // 
            this.btnMassageBox.Location = new System.Drawing.Point(309, 51);
            this.btnMassageBox.Name = "btnMassageBox";
            this.btnMassageBox.Size = new System.Drawing.Size(180, 72);
            this.btnMassageBox.TabIndex = 0;
            this.btnMassageBox.Text = "Show Massage ";
            this.btnMassageBox.UseVisualStyleBackColor = true;
            this.btnMassageBox.Click += new System.EventHandler(this.btnMassageBox_Click);
            // 
            // btnMassageBoxTitle
            // 
            this.btnMassageBoxTitle.Location = new System.Drawing.Point(309, 152);
            this.btnMassageBoxTitle.Name = "btnMassageBoxTitle";
            this.btnMassageBoxTitle.Size = new System.Drawing.Size(180, 72);
            this.btnMassageBoxTitle.TabIndex = 1;
            this.btnMassageBoxTitle.Text = "Show Massage with title";
            this.btnMassageBoxTitle.UseVisualStyleBackColor = true;
            this.btnMassageBoxTitle.Click += new System.EventHandler(this.btnMassageBoxTitle_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(309, 253);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(180, 72);
            this.button3.TabIndex = 2;
            this.button3.Text = "Show Massage with title and buttons";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(309, 354);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(180, 72);
            this.button1.TabIndex = 3;
            this.button1.Text = "Show Massage with title and buttons and image";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(86, 354);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(180, 72);
            this.button2.TabIndex = 4;
            this.button2.Text = "Show Massage with title and buttons and image and Default Button";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // frmMassageBox
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.btnMassageBoxTitle);
            this.Controls.Add(this.btnMassageBox);
            this.Name = "frmMassageBox";
            this.Text = "frmMassageBox";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnMassageBox;
        private System.Windows.Forms.Button btnMassageBoxTitle;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
    }
}
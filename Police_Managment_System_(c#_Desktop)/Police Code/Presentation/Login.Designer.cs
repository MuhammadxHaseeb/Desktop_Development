namespace Policetutor
{
    partial class Login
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            this.pnlLogin1 = new System.Windows.Forms.Panel();
            this.picLogin2 = new System.Windows.Forms.PictureBox();
            this.picLogin1 = new System.Windows.Forms.PictureBox();
            this.pnlLogin2 = new System.Windows.Forms.Panel();
            this.lblLogin = new System.Windows.Forms.Label();
            this.txtUserName = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.cmbLogin = new System.Windows.Forms.ComboBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.lblUserName = new System.Windows.Forms.Label();
            this.btnLogin = new System.Windows.Forms.Button();
            this.pnlLogin1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogin2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLogin1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlLogin1
            // 
            this.pnlLogin1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.pnlLogin1.BackgroundImage = global::Policetutor.Resource1._374476;
            this.pnlLogin1.Controls.Add(this.picLogin2);
            this.pnlLogin1.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLogin1.Location = new System.Drawing.Point(0, 0);
            this.pnlLogin1.Name = "pnlLogin1";
            this.pnlLogin1.Size = new System.Drawing.Size(251, 450);
            this.pnlLogin1.TabIndex = 0;
            // 
            // picLogin2
            // 
            this.picLogin2.Image = ((System.Drawing.Image)(resources.GetObject("picLogin2.Image")));
            this.picLogin2.Location = new System.Drawing.Point(50, 46);
            this.picLogin2.Name = "picLogin2";
            this.picLogin2.Size = new System.Drawing.Size(135, 135);
            this.picLogin2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogin2.TabIndex = 0;
            this.picLogin2.TabStop = false;
            // 
            // picLogin1
            // 
            this.picLogin1.Image = ((System.Drawing.Image)(resources.GetObject("picLogin1.Image")));
            this.picLogin1.Location = new System.Drawing.Point(472, 89);
            this.picLogin1.Name = "picLogin1";
            this.picLogin1.Size = new System.Drawing.Size(217, 92);
            this.picLogin1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogin1.TabIndex = 1;
            this.picLogin1.TabStop = false;
            this.picLogin1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // pnlLogin2
            // 
            this.pnlLogin2.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.pnlLogin2.Location = new System.Drawing.Point(282, 69);
            this.pnlLogin2.Name = "pnlLogin2";
            this.pnlLogin2.Size = new System.Drawing.Size(592, 5);
            this.pnlLogin2.TabIndex = 7;
            this.pnlLogin2.Paint += new System.Windows.Forms.PaintEventHandler(this.panel4_Paint);
            // 
            // lblLogin
            // 
            this.lblLogin.AutoSize = true;
            this.lblLogin.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLogin.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblLogin.Location = new System.Drawing.Point(457, 30);
            this.lblLogin.Name = "lblLogin";
            this.lblLogin.Size = new System.Drawing.Size(239, 22);
            this.lblLogin.TabIndex = 8;
            this.lblLogin.Text = "Faisalabad Police Station";
            // 
            // txtUserName
            // 
            this.txtUserName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUserName.Location = new System.Drawing.Point(437, 265);
            this.txtUserName.Name = "txtUserName";
            this.txtUserName.Size = new System.Drawing.Size(287, 30);
            this.txtUserName.TabIndex = 9;
            // 
            // txtPassword
            // 
            this.txtPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPassword.Location = new System.Drawing.Point(437, 323);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '*';
            this.txtPassword.Size = new System.Drawing.Size(287, 30);
            this.txtPassword.TabIndex = 10;
            // 
            // cmbLogin
            // 
            this.cmbLogin.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbLogin.FormattingEnabled = true;
            this.cmbLogin.Items.AddRange(new object[] {
            "Admin",
            "Officer"});
            this.cmbLogin.Location = new System.Drawing.Point(437, 204);
            this.cmbLogin.Name = "cmbLogin";
            this.cmbLogin.Size = new System.Drawing.Size(287, 33);
            this.cmbLogin.TabIndex = 11;
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPassword.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblPassword.Location = new System.Drawing.Point(433, 298);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(94, 22);
            this.lblPassword.TabIndex = 12;
            this.lblPassword.Text = "Password";
            // 
            // lblUserName
            // 
            this.lblUserName.AutoSize = true;
            this.lblUserName.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserName.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblUserName.Location = new System.Drawing.Point(433, 240);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(101, 22);
            this.lblUserName.TabIndex = 13;
            this.lblUserName.Text = "UserName";
            // 
            // btnLogin
            // 
            this.btnLogin.Location = new System.Drawing.Point(519, 378);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(126, 36);
            this.btnLogin.TabIndex = 14;
            this.btnLogin.Text = "Login";
            this.btnLogin.UseVisualStyleBackColor = true;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // Login
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FloralWhite;
            this.BackgroundImage = global::Policetutor.Resource1._1351401;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(903, 450);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.lblUserName);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.cmbLogin);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.txtUserName);
            this.Controls.Add(this.picLogin1);
            this.Controls.Add(this.lblLogin);
            this.Controls.Add(this.pnlLogin2);
            this.Controls.Add(this.pnlLogin1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Login";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Login";
            this.Load += new System.EventHandler(this.Login_Load);
            this.pnlLogin1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picLogin2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLogin1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlLogin1;
        private System.Windows.Forms.PictureBox picLogin1;
        private System.Windows.Forms.Panel pnlLogin2;
        private System.Windows.Forms.PictureBox picLogin2;
        private System.Windows.Forms.Label lblLogin;
        private System.Windows.Forms.TextBox txtUserName;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.ComboBox cmbLogin;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.Button btnLogin;
    }
}
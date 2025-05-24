namespace SchoolIS
{
    partial class LoginForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            usrNameTxtBx = new TextBox();
            pwdTxtBx = new TextBox();
            loginBtn = new Button();
            schoolMsPBx = new PictureBox();
            loginStatusMSgLbl = new Label();
            rememberMeChkBx = new CheckBox();
            ((System.ComponentModel.ISupportInitialize)schoolMsPBx).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.Location = new Point(147, 153);
            label1.Name = "label1";
            label1.Size = new Size(113, 28);
            label1.TabIndex = 0;
            label1.Text = "Username : ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.Location = new Point(148, 240);
            label2.Name = "label2";
            label2.Size = new Size(107, 28);
            label2.TabIndex = 1;
            label2.Text = "Password : ";
            // 
            // usrNameTxtBx
            // 
            usrNameTxtBx.BorderStyle = BorderStyle.FixedSingle;
            usrNameTxtBx.Font = new Font("Segoe UI", 14F);
            usrNameTxtBx.Location = new Point(130, 171);
            usrNameTxtBx.Multiline = true;
            usrNameTxtBx.Name = "usrNameTxtBx";
            usrNameTxtBx.Size = new Size(531, 54);
            usrNameTxtBx.TabIndex = 2;
            // 
            // pwdTxtBx
            // 
            pwdTxtBx.BorderStyle = BorderStyle.FixedSingle;
            pwdTxtBx.Font = new Font("Segoe UI", 14F);
            pwdTxtBx.Location = new Point(130, 259);
            pwdTxtBx.MaxLength = 1000;
            pwdTxtBx.Multiline = true;
            pwdTxtBx.Name = "pwdTxtBx";
            pwdTxtBx.PasswordChar = '*';
            pwdTxtBx.Size = new Size(531, 54);
            pwdTxtBx.TabIndex = 3;
            pwdTxtBx.UseSystemPasswordChar = true;
            // 
            // loginBtn
            // 
            loginBtn.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            loginBtn.Font = new Font("Gagalin", 16F, FontStyle.Italic);
            loginBtn.ForeColor = Color.FromArgb(33, 150, 243);
            loginBtn.Location = new Point(313, 367);
            loginBtn.Name = "loginBtn";
            loginBtn.Size = new Size(151, 48);
            loginBtn.TabIndex = 4;
            loginBtn.Text = "Login";
            loginBtn.UseVisualStyleBackColor = false;
            loginBtn.Click += loginBtn_Click;
            // 
            // schoolMsPBx
            // 
            schoolMsPBx.Image = Properties.Resources.School_Ms;
            schoolMsPBx.ImageLocation = "";
            schoolMsPBx.InitialImage = null;
            schoolMsPBx.Location = new Point(14, 31);
            schoolMsPBx.Name = "schoolMsPBx";
            schoolMsPBx.Size = new Size(750, 81);
            schoolMsPBx.SizeMode = PictureBoxSizeMode.Zoom;
            schoolMsPBx.TabIndex = 5;
            schoolMsPBx.TabStop = false;
            // 
            // loginStatusMSgLbl
            // 
            loginStatusMSgLbl.AutoSize = true;
            loginStatusMSgLbl.ForeColor = Color.IndianRed;
            loginStatusMSgLbl.Location = new Point(219, 124);
            loginStatusMSgLbl.Name = "loginStatusMSgLbl";
            loginStatusMSgLbl.Size = new Size(0, 25);
            loginStatusMSgLbl.TabIndex = 6;
            // 
            // rememberMeChkBx
            // 
            rememberMeChkBx.AutoSize = true;
            rememberMeChkBx.Location = new Point(312, 324);
            rememberMeChkBx.Name = "rememberMeChkBx";
            rememberMeChkBx.Size = new Size(154, 29);
            rememberMeChkBx.TabIndex = 7;
            rememberMeChkBx.Text = "Remember Me";
            rememberMeChkBx.UseVisualStyleBackColor = true;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(778, 444);
            Controls.Add(rememberMeChkBx);
            Controls.Add(loginStatusMSgLbl);
            Controls.Add(schoolMsPBx);
            Controls.Add(loginBtn);
            Controls.Add(label1);
            Controls.Add(label2);
            Controls.Add(pwdTxtBx);
            Controls.Add(usrNameTxtBx);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "LoginForm";
            Text = "Login";
            Load += LoginForm_Load;
            Shown += LoginForm_Shown;
            ((System.ComponentModel.ISupportInitialize)schoolMsPBx).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox usrNameTxtBx;
        private TextBox pwdTxtBx;
        private Button loginBtn;
        private PictureBox schoolMsPBx;
        private Label loginStatusMSgLbl;
        private CheckBox rememberMeChkBx;
    }
}

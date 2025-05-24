using SchoolIS;
using SchoolIS.Controllers;
using SchoolIS.Cryptography;
using System.Text;

namespace SchoolIS
{
    public partial class LoginForm : Form
    {
        /* Data Members of Login-Form */
        bool autologin;

        /* Constructor */
        public LoginForm()
        {
            InitializeComponent();
            autologin = false;
        }

        // Login button click event handler
        private void loginBtn_Click(object sender, EventArgs e)
        {
            string ur = usrNameTxtBx.Text;
            string pwd = pwdTxtBx.Text;

            if (ur != string.Empty && pwd != string.Empty)
            {
                usrNameTxtBx.Clear(); pwdTxtBx.Clear();
                loginStatusMSgLbl.Text = string.Empty;

                Account account = new Account();
                var user = account.ValidateAccount(ur, pwd);
                
                if (user.Item2)
                {
                    if (!File.Exists(ConstantLiterals.COOKIE_FILE_NAME) && rememberMeChkBx.Checked)
                    {
                        DpApiHelper.EncryptedData(ref ur, ref pwd);
                        string[] temp = { ur, pwd };
                        File.WriteAllLines(ConstantLiterals.COOKIE_FILE_NAME, temp);
                        rememberMeChkBx.Checked = false;
                    }

                    if (account.Role == ConstantLiterals.ADMIN)
                    {
                        if (!autologin) this.Hide();
                        new AdminForm(this, account.AccountID, user.Item1.Role, user.Item1.ID, user.Item1.FirstName, user.Item1.LastName, user.Item1.MiddleName, user.Item1.Gender, account.Password).Show();
                        account.DestructAccountMembers();
                    }
                    else if (account.Role == ConstantLiterals.TEACHER)
                    {
                        if (!autologin) this.Hide();
                        new TeacherForm(this, account.AccountID, user.Item1.Role, user.Item1.ID, user.Item1.FirstName, user.Item1.LastName, user.Item1.MiddleName, user.Item1.Gender, account.Password).Show();
                        account.DestructAccountMembers();
                    }
                    else if (account.Role == ConstantLiterals.BABYSITTER)
                    {
                        if (!autologin) this.Hide();
                        new BabysitterForm(this, account.AccountID, user.Item1.Role, user.Item1.ID, user.Item1.FirstName, user.Item1.LastName, user.Item1.MiddleName, user.Item1.Gender, user.Item1.DateOfBirth, account.Password, account.UserName).Show();
                        account.DestructAccountMembers();
                    }
                    else if (account.Role == ConstantLiterals.STUDENT)
                    {
                        if (!autologin) this.Hide();
                        new StudentForm(this, account.AccountID, user.Item1.Role, user.Item1.ID, user.Item1.FirstName, user.Item1.LastName, user.Item1.MiddleName, user.Item1.Gender, user.Item1.DateOfBirth, account.Password, account.UserName).Show();
                        account.DestructAccountMembers();
                    }
                    else
                    {
                        if (autologin) { loginStatusMSgLbl.Text = ConstantLiterals.AUTOLOGIN_FAILED; }
                        autologin = false;
                    }
                }
                else
                {
                    if (autologin) 
                    { 
                        autologin = false;
                        if (File.Exists(ConstantLiterals.COOKIE_FILE_NAME)) { File.Delete(ConstantLiterals.COOKIE_FILE_NAME); }
                        loginStatusMSgLbl.Text = ConstantLiterals.AUTOLOGIN_FAILED; 
                    }
                    else { loginStatusMSgLbl.Text = ConstantLiterals.INVALID_USERNAME_OR_PASSWORD; }
                }
            }
            else
            {
                loginStatusMSgLbl.Text = ConstantLiterals.FORM_INPUT_WARNING_MESSAGE;
            }
        }

        // Form load event handler
        private void LoginForm_Load(object sender, EventArgs e)
        {
            if (File.Exists(ConstantLiterals.COOKIE_FILE_NAME))
            {
                string[] strArray = File.ReadAllLines(ConstantLiterals.COOKIE_FILE_NAME);
                string ur, pwd;

                if (strArray.Length == 2)
                {
                    ur = strArray[0];
                    pwd = strArray[1];

                    DpApiHelper.DecryptData(ref ur, ref pwd);
                    usrNameTxtBx.Text = ur;
                    pwdTxtBx.Text = pwd;
                    autologin = true;

                    loginBtn.PerformClick();
                }
                else 
                {
                    MessageBox.Show(ConstantLiterals.AUTOLOGIN_FAILED);
                }
            }
        }

        // Form shown event handler
        private void LoginForm_Shown(object sender, EventArgs e)
        {
            if (autologin) { this.Hide(); }
        }
    }
}
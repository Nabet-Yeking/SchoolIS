using SchoolIS.Forms;
using SchoolIS;
using SchoolIS.Controllers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SchoolIS
{
    public partial class StudentForm : Form
    {
        /* Data Members of Student-Form */
        LoginForm loginForm;
        Student student;
        string op;

        /* Constructor */
        public StudentForm(LoginForm loginForm, Guid accountId, string role, Guid studentId, string firstname, string lastname, string middlename, string gender, string dateofbirth, string pwd, string username)
        {
            InitializeComponent();

            student = new Student();
            student.ID = studentId;
            student.FirstName = firstname;
            student.MiddleName = middlename;
            student.LastName = lastname;
            student.Gender = gender;
            student.DateOfBirth = dateofbirth;
            student.account.Password = pwd;
            student.account.AccountID = accountId;
            student.account.UserName = username;
            student.Role = role;

            op = ConstantLiterals.CLOSE_LITERAL;
            this.loginForm = loginForm != null ? loginForm : new LoginForm();
            this.loginForm.Hide();
            SetStudentGradePanel();
        }

        // Logout label click event handler
        private void logoutLbl_Click(object sender, EventArgs e)
        {
            op = ConstantLiterals.LOGOUT_LITERAL;
            Close();
        }

        // Form closed event handler
        private void StudentForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (op.Equals(ConstantLiterals.CLOSE_LITERAL)) { this.loginForm.Close(); }
            else if (op.Equals(ConstantLiterals.LOGOUT_LITERAL))
            {
                this.loginForm.Show();
                if (File.Exists(ConstantLiterals.COOKIE_FILE_NAME))
                {
                    File.Delete(ConstantLiterals.COOKIE_FILE_NAME);
                }
            }
        }

        // Set all active panel indicator text box visiblity to false
        private void ResetActivePanelIndicators()
        {
            studentAccActivePI.Visible = false;
            studentGradeActiveFlagTxtBx.Visible = false;
            studentMsgActivePI.Visible = false;
            StudentannActivePI.Visible = false;
            StudentviewActActivePI.Visible = false;
            StudenthelpActivePI.Visible = false;
            StudentresActivePI.Visible = false;
            StudentlogoutActivePI.Visible = false;
        }

        /* Grade label click event handler START */
        private void gradeLbl_Click(object sender, EventArgs e)
        {
            if (!studentgradePanel.Visible)
            {
                if (StudentAccountPanel.Visible)
                {
                    StudentAccountPanel.Visible = false;
                    ResetAccountPanelControls();
                }
                else if (StudentViewActPanel.Visible)
                {
                    StudentViewActPanel.Visible = false;
                    ResetViewActivityPanelControls();
                }
                else if (AnnouncementPanel.Visible)
                {
                    AnnouncementPanel.Visible = false;
                    ClearAnnouncementPanelControlsContent();
                }
                SetStudentGradePanel();
            }
        }

        // Set visiblity and data to Student-Grade-Panel
        private void SetStudentGradePanel()
        {
            studentgradePanel.Visible = true;
            ResetActivePanelIndicators();
            studentGradeActiveFlagTxtBx.Visible = true;

            var studentMarks = student.GetStudentGradeOnSubjects(student.ID);

            if (studentMarks.Count > 0)
            {
                foreach (var studentMark in studentMarks)
                {
                    studentgradeDGV.Rows.Add(studentMark.SubjectName, studentMark.Assesment, studentMark.Project, studentMark.MidExam, studentMark.FinalExam);
                }
            }
        }

        private void ResetGradePanelControls()
        {
            studentgradeDGV.Rows.Clear();
        }
        /* Grade label click event handler END */

        /* Account label click event handler START */
        private void studentaccountLbl_Click(object sender, EventArgs e)
        {
            if (!StudentAccountPanel.Visible)
            {
                if (studentgradePanel.Visible)
                {
                    studentgradePanel.Visible = false;
                    ResetGradePanelControls();
                }
                else if (StudentViewActPanel.Visible)
                {
                    StudentViewActPanel.Visible = false;
                    ResetViewActivityPanelControls();
                }
                else if (AnnouncementPanel.Visible)
                {
                    AnnouncementPanel.Visible = false;
                    ClearAnnouncementPanelControlsContent();
                }
                SetAccountPanel();
            }
        }

        // Set visiblity and data to Account-Panel
        private void SetAccountPanel()
        {
            StudentAccountPanel.Visible = true;
            ResetActivePanelIndicators();
            studentAccActivePI.Visible = true;

            studentfNameLbl.Text = $"Full Name : {student.FirstName} {student.MiddleName} {student.LastName}";
            studentuserNameLbl.Text = $"Username : {student.account.UserName}";
            studentbirthdateLbl.Text = $"Date Of birth : {student.DateOfBirth}";

            var classroom = student.GetStudentClassroom(student.ID);
            if (classroom != string.Empty)
            {
                studentgradeLevelLbl.Text = $"Assigned Classroom : {classroom}";
            }
        }

        // Reset account panel controls content
        private void ResetAccountPanelControls(bool both = true, int op = 0)
        {
            if (both)
            {
                StudentAccountViewPanel.Visible = true;
                StudentChangePwdPanel.Visible = false;

                studentfNameLbl.Text = string.Empty;
                studentuserNameLbl.Text = string.Empty;
                studentbirthdateLbl.Text = string.Empty;
                studentgradeLevelLbl.Text = string.Empty;

                changePwdMsgLbl.Text = string.Empty;
            }

            if (both || op == 1)
            {
                newPwdTxtBx.Clear();
                oldPwdTxtBx.Clear();
                retypedPwdTxtBx.Clear();
            }
        }

        // Change password label click event handler
        private void studentChangePwdLbl_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (!StudentChangePwdPanel.Visible)
            {
                StudentAccountViewPanel.Visible = false;
                StudentChangePwdPanel.Visible = true;
            }
        }

        // Close change password panel picture click event handler
        private void pictureBox10_Click(object sender, EventArgs e)
        {
            if (StudentChangePwdPanel.Visible)
            {
                StudentChangePwdPanel.Visible = false;
                StudentAccountViewPanel.Visible = true;
            }
        }

        // Change password button click event habdler
        private void changePwdBtn_Click(object sender, EventArgs e)
        {
            string newPwd = newPwdTxtBx.Text;
            string oldPwd = oldPwdTxtBx.Text;
            string retypedPwd = retypedPwdTxtBx.Text;

            if (newPwd != string.Empty && oldPwd != string.Empty && retypedPwd != string.Empty)
            {
                if (newPwd.Length >= 6)
                {
                    if (newPwd == retypedPwd)
                    {
                        if (oldPwd == student.account.Password)
                        {
                            if (student.account.ChangePassword(newPwd))
                            {
                                changePwdMsgLbl.ForeColor = Color.Green;
                                changePwdMsgLbl.Text = ConstantLiterals.PASSWORD_CHANGED;
                                ResetAccountPanelControls(false, 1);
                            }
                            else
                            {
                                changePwdMsgLbl.ForeColor = Color.IndianRed;
                                changePwdMsgLbl.Text = ConstantLiterals.PASSWORD_NOT_CHANGED;
                            }
                        }
                        else
                        {
                            changePwdMsgLbl.ForeColor = Color.IndianRed;
                            changePwdMsgLbl.Text = ConstantLiterals.INCORRECT_OLD_PASSWORD;
                        }
                    }
                    else
                    {
                        changePwdMsgLbl.ForeColor = Color.IndianRed;
                        changePwdMsgLbl.Text = ConstantLiterals.INCORRECT_RETYPED_PASSWORD;
                    }
                }
                else
                {
                    changePwdMsgLbl.ForeColor = Color.IndianRed;
                    changePwdMsgLbl.Text = ConstantLiterals.INVALID_PASSWORD_LENGTH;
                }
            }
            else
            {
                changePwdMsgLbl.ForeColor = Color.IndianRed;
                changePwdMsgLbl.Text = ConstantLiterals.FORM_INPUT_WARNING_MESSAGE;
            }
        }
        /* Account label click event handler END */

        /* View Activity label click event handling START */
        private void StudentviewActLbl_Click(object sender, EventArgs e)
        {
            if (!StudentViewActPanel.Visible)
            {
                if (StudentAccountPanel.Visible)
                {
                    StudentAccountPanel.Visible = false;
                    ResetAccountPanelControls();
                }
                else if (studentgradePanel.Visible)
                {
                    studentgradePanel.Visible = false;
                    ResetGradePanelControls();
                }
                else if (AnnouncementPanel.Visible) 
                {
                    AnnouncementPanel.Visible = false;
                    ClearAnnouncementPanelControlsContent();
                }

                SetViewActivityPanel();
            }
        }

        private void ResetViewActivityPanelControls()
        {
            studentviewActDGV.Rows.Clear();
            StudentViewActMsgLbl.Text = string.Empty;
        }

        private void SetViewActivityPanel()
        {
            StudentViewActPanel.Visible = true;
            ResetActivePanelIndicators();
            StudentviewActActivePI.Visible = true;

            //string test = DateTime.Now.ToString("dd/mm/yyyy");
            //MessageBox.Show(test);

            var dailyActivities = student.GetActivity();
            if (dailyActivities != null)
            {
                if (dailyActivities.Count > 0) { StudentViewActMsgLbl.Text = $"Activities For {dailyActivities[0].ReportedAt}"; }
                else
                {
                    StudentViewActMsgLbl.Text = $"No Activity Found For {DateTime.Now.Date.ToString("MM/dd/yyyy")}";
                }

                foreach (var dailyActivity in dailyActivities)
                {
                    studentviewActDGV.Rows.Add(dailyActivity.Subject.SubjectName, dailyActivity.Activity);
                }
            }
        }
        /* View Activity label click event handling END */

        /* Announcement label click event handling START */
        private void StudentannounceLbl_Click(object sender, EventArgs e)
        {
            if (!AnnouncementPanel.Visible) 
            {
                if (StudentAccountPanel.Visible)
                {
                    StudentAccountPanel.Visible = false;
                    ResetAccountPanelControls();
                }
                else if (studentgradePanel.Visible)
                {
                    studentgradePanel.Visible = false;
                    ResetGradePanelControls();
                }
                else if (StudentViewActPanel.Visible)
                {
                    StudentViewActPanel.Visible = false;
                    ResetViewActivityPanelControls();
                }

                SetAnnouncementPanel();
            }
        }

        private void SetAnnouncementPanel() 
        {
            AnnouncementPanel.Visible = true;
            ClearAnnouncementPanelControlsContent();

            var response = student.GetAnnouncements();

            if (response != null) 
            {
                foreach (var obj in response) 
                {
                    AnnouncementfLPanel.Controls.Add(new SharedBehaviour().SetupAnnouncementPanel(obj));
                }
            }
        }

        private void ClearAnnouncementPanelControlsContent() 
        {
            AnnouncementfLPanel.Controls.Clear();
        }
        /* Announcement label click event handling END */
    }
}
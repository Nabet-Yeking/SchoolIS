using SchoolIS.Forms;
using SchoolIS.DTOs;
using SchoolIS.Properties;
using SchoolIS;
using SchoolIS.Controllers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SchoolIS
{
    public partial class BabysitterForm : Form
    {
        /* Data Members Of Babysitter-Form */
        LoginForm loginForm;
        Babysitter babysitter;
        string closeOperation;

        /* Constructor */
        public BabysitterForm(LoginForm loginForm, Guid accountId, string role, Guid employeeId, string firstname, string lastname, string middlename, string gender, string dateofbirth, string pwd, string username)
        {
            InitializeComponent();

            babysitter = new Babysitter();
            babysitter.account.AccountID = accountId;
            babysitter.Role = role;
            babysitter.ID = employeeId;
            babysitter.FirstName = firstname;
            babysitter.LastName = lastname;
            babysitter.MiddleName = middlename;
            babysitter.Gender = gender;
            babysitter.DateOfBirth = dateofbirth;
            babysitter.account.Password = pwd;
            babysitter.account.UserName = username;

            closeOperation = ConstantLiterals.CLOSE_LITERAL;
            this.loginForm = loginForm != null ? loginForm : new LoginForm();
            this.loginForm.Hide();
            SetBsitterClassPanel();
        }

        // Form form-closed event hanlder
        private void BabysitterForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (this.closeOperation == ConstantLiterals.CLOSE_LITERAL) { this.loginForm.Close(); }
            else if (this.closeOperation == ConstantLiterals.LOGOUT_LITERAL)
            {
                if (File.Exists(ConstantLiterals.COOKIE_FILE_NAME)) { File.Delete(ConstantLiterals.COOKIE_FILE_NAME); };
                this.loginForm.Show();
            }
        }

        // Logout label click event handler
        private void BslogoutLbl_Click(object sender, EventArgs e)
        {
            this.closeOperation = ConstantLiterals.LOGOUT_LITERAL;
            this.Close();
        }

        /* Baby sitter class label click event handling START */
        private void BsitterClassLbl_Click(object sender, EventArgs e)
        {
             if (!BsitterClassPanel.Visible)
            {
                if (BsitterAccPanel.Visible)
                {
                    BsitterAccPanel.Visible = false;
                    ResetBsitterAccountPanelControlsContent();
                }
                else if (BsitterActivityPanel.Visible)
                {
                    BsitterActivityPanel.Visible = false;
                    ResetBsitterActivityPanelControls();
                }
                else if (BsitterMsgPanel.Visible)
                {
                    BsitterMsgPanel.Visible = false;
                    ResetBsitterMessageControlsContent();
                }
                else if (BsAnnouncementPl.Visible)
                {
                    BsAnnouncementPl.Visible = false;
                    ClearBsAnnouncementPLControlsContentClear();
                }

                SetBsitterClassPanel();
            }
        }

        //comment
        private void SetBsitterClassPanel()
        {
            BsitterClassPanel.Visible = true;
            ResetActivePanelIndicators();
            BsitterClassActFlagTxtBx.Visible = true;

            var classrooms = babysitter.GetBabysitterAssignedClassroom();
            if (classrooms.Count > 0)
            {
                foreach (var classroom in classrooms)
                {
                    Button btn = new Button();
                    btn.Width = 161;
                    btn.Height = 150;
                    btn.Text = $"Classrooom\n{classroom.GradeLevel.ToString()}{classroom.SectionName}";
                    btn.Click += ClassBtn_click;
                    btn.Tag = classroom.classroomID;
                    BsitterClassFlPanel.Controls.Add(btn);
                }
            }
        }

        //comment
        private void ClassBtn_click(object? sender, EventArgs e)
        {
            Button? btn = sender as Button;
            if (!StudentListInBsitterAssClassDGV.Visible && btn != null)
            {
                FromDGVtoClassBackBtn.Visible = true;
                BsitterClassFlPanel.Visible = false;
                StudentListInBsitterAssClassDGV.Visible = true;
                StudentListInBsitterAssClassDGV.Rows.Clear();

                int classroomId = int.Parse(btn.Tag.ToString());
                var studentList = babysitter.GetClassroomStudents(classroomId);

                if (studentList.Count > 0)
                {
                    foreach (var student in studentList)
                    {
                        string fullname = $"{student.FirstName} {student.MiddleName} {student.LastName}";
                        StudentListInBsitterAssClassDGV.Rows.Add(student.classroomstudentID, fullname);
                    }
                }
            }
        }

        //comment
        private void FromDGVtoClassBackBtn_Click(object sender, EventArgs e)
        {
            if (StudentListInBsitterAssClassDGV.Visible)
            {
                FromDGVtoClassBackBtn.Visible = false;
                StudentListInBsitterAssClassDGV.Visible = false;
                BsitterClassFlPanel.Visible = true;
            }
        }

        //comment
        private void ResetBsitterClassPanelControlsContent()
        {
            BsitterClassFlPanel.Controls.Clear();
            StudentListInBsitterAssClassDGV.Rows.Clear();
            BsitterClassFlPanel.Visible = true;
            StudentListInBsitterAssClassDGV.Visible = false;
            FromDGVtoClassBackBtn.Visible = false;
        }
        /* Baby-sitter class label click event handling END */

        /* Baby-sitter account label click event handling START */
        //comment
        private void BsitterAccLbl_Click(object sender, EventArgs e)
        {
            if (!BsitterAccPanel.Visible)
            {
                if (BsitterClassPanel.Visible)
                {
                    BsitterClassPanel.Visible = false;
                    ResetBsitterClassPanelControlsContent();
                }
                else if (BsitterActivityPanel.Visible)
                {
                    BsitterActivityPanel.Visible = false;
                    ResetBsitterActivityPanelControls();
                }
                else if (BsitterMsgPanel.Visible)
                {
                    BsitterMsgPanel.Visible = false;
                    ResetBsitterMessageControlsContent();
                }
                else if (BsAnnouncementPl.Visible)
                {
                    BsAnnouncementPl.Visible = false;
                    ClearBsAnnouncementPLControlsContentClear();
                }

                SetBsitterAccountPanel();
            }
        }

        //comment
        private void SetBsitterAccountPanel()
        {
            BsitterAccPanel.Visible = true;
            ResetActivePanelIndicators();
            BsitterAccActiveFlagTxtBx.Visible = true;

            string fullname = $"Full Name : {babysitter.FirstName} {babysitter.MiddleName} {babysitter.LastName}";

            BsitterfNameLbl.Text = fullname;
            BsitterRoleLbl.Text = $"Role : {babysitter.Role}";
            BsitteruserNameLbl.Text = $"Username : {babysitter.account.UserName}";
            BsitterbirthdateLbl.Text = $"{babysitter.DateOfBirth.ToString()}";
        }

        //comment
        private void ResetBsitterAccountPanelControlsContent(bool both = true, int op = 0)
        {
            if (both)
            {
                BsitterChangePwdPanel.Visible = false;
                BsitterAccViewChildPanel.Visible = true;
                BsitterfNameLbl.Text = string.Empty;
                BsitterRoleLbl.Text = string.Empty;
                BsitteruserNameLbl.Text = string.Empty;
                BsitterbirthdateLbl.Text = string.Empty;
            }

            if (both || op == 1)
            {
                BsitteroldPwdTxtBx.Clear();
                BsitternewPwdTxtBx.Clear();
                BsitterretypedPwdTxtBx.Clear();
            }
        }

        //comment
        private void BsitterChangePwdLbl_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (!BsitterChangePwdPanel.Visible)
            {
                BsitterAccViewChildPanel.Visible = false;
                BsitterChangePwdPanel.Visible = true;
            }
        }

        //comment
        private void ClosePictureBox10_Click(object sender, EventArgs e)
        {
            if (BsitterChangePwdPanel.Visible)
            {
                BsitterAccViewChildPanel.Visible = true;
                BsitterChangePwdPanel.Visible = false;
            }
        }

        //comment
        private void BsitterchangePwdBtn_Click(object sender, EventArgs e)
        {
            string newPwd = BsitternewPwdTxtBx.Text;
            string oldPwd = BsitteroldPwdTxtBx.Text;
            string retypedPwd = BsitterretypedPwdTxtBx.Text;

            if (newPwd != string.Empty && oldPwd != string.Empty && retypedPwd != string.Empty)
            {
                if (newPwd.Length >= 6)
                {
                    if (newPwd == retypedPwd)
                    {
                        if (oldPwd == babysitter.account.Password)
                        {
                            if (babysitter.account.ChangePassword(newPwd))
                            {
                                BsitterPwdMsgLbl.ForeColor = Color.Green;
                                BsitterPwdMsgLbl.Text = ConstantLiterals.PASSWORD_CHANGED;
                                ResetBsitterAccountPanelControlsContent(false, 1);
                            }
                            else
                            {
                                BsitterPwdMsgLbl.ForeColor = Color.IndianRed;
                                BsitterPwdMsgLbl.Text = ConstantLiterals.PASSWORD_NOT_CHANGED;
                            }
                        }
                        else
                        {
                            BsitterPwdMsgLbl.ForeColor = Color.IndianRed;
                            BsitterPwdMsgLbl.Text = ConstantLiterals.INCORRECT_OLD_PASSWORD;
                        }
                    }
                    else
                    {
                        BsitterPwdMsgLbl.ForeColor = Color.IndianRed;
                        BsitterPwdMsgLbl.Text = ConstantLiterals.INCORRECT_RETYPED_PASSWORD;
                    }
                }
                else
                {
                    BsitterPwdMsgLbl.ForeColor = Color.IndianRed;
                    BsitterPwdMsgLbl.Text = ConstantLiterals.INVALID_PASSWORD_LENGTH;
                }
            }
            else
            {
                BsitterPwdMsgLbl.ForeColor = Color.IndianRed;
                BsitterPwdMsgLbl.Text = ConstantLiterals.FORM_INPUT_WARNING_MESSAGE;
            }
        }
        /* Baby-sitter account label click event handling END */

        //comment
        private void ResetActivePanelIndicators()
        {
            BsitterClassActFlagTxtBx.Visible = false;
            BsitterAnnounceActFlagTxtBx.Visible = false;
            BsitterAccActiveFlagTxtBx.Visible = false;
            BsitterActivityActFlagTxtBx.Visible = false;
            BsitterMsgActFlagTxtBx.Visible = false;
            BsitterHelpActFlagTxtBx.Visible = false;
            BsitterLogoutActFlagTxtBx.Visible = false;
        }

        /* Baby-sitter activity label click event handling START */
        private void BsitterActivityLbl_Click(object sender, EventArgs e)
        {
            if (!BsitterActivityPanel.Visible)
            {
                if (BsitterAccPanel.Visible)
                {
                    BsitterAccPanel.Visible = false;
                    ResetBsitterAccountPanelControlsContent();
                }
                else if (BsitterClassPanel.Visible)
                {
                    BsitterClassPanel.Visible = false;
                    ResetBsitterClassPanelControlsContent();
                }
                else if (BsitterMsgPanel.Visible)
                {
                    BsitterMsgPanel.Visible = false;
                    ResetBsitterMessageControlsContent();
                }
                else if (BsAnnouncementPl.Visible)
                {
                    BsAnnouncementPl.Visible = false;
                    ClearBsAnnouncementPLControlsContentClear();
                }

                SetBsitterActivityPanel();
            }
        }

        //comment
        private void SetBsitterActivityPanel()
        {
            BsitterActivityPanel.Visible = true;
            ResetActivePanelIndicators();
            BsitterActivityActFlagTxtBx.Visible = true;

            var classrooms = babysitter.GetBabysitterAssignedClassroom();
            if (classrooms.Count > 0)
            {
                foreach (var classroom in classrooms)
                {
                    Button btn = new Button();
                    btn.Width = 161;
                    btn.Height = 150;
                    btn.Text = $"Classrooom\n{classroom.GradeLevel.ToString()}{classroom.SectionName}";
                    btn.Click += ActivityClassBtn_click;
                    btn.Tag = classroom.classroomID;
                    DailyActivityFlPanel.Controls.Add(btn);
                }
            }
        }

        //
        private void ActivityClassBtn_click(object? sender, EventArgs e)
        {
            Button? Class = sender as Button;
            if (Class != null)
            {
                DailyActivityBackBtn.Visible = true;
                BsitterClassActivityDGV.Visible = true;
                DailyActivityFlPanel.Visible = false;
                int classroomID = int.Parse(Class.Tag.ToString());
                GetDailyActivity(classroomID);
            }
        }

        //
        private void GetDailyActivity(int classroomID)
        {
            var dailyActivities = babysitter.GetDailyActivity(classroomID);
            DateOfclassActivityLbl.Text = $"Activities On {DateTime.Now.ToString("MM/dd/yyyy")}";

            if (dailyActivities.Item1 != null)
            {
                if (dailyActivities.Item1.Count > 0)
                {
                    foreach (var activity in dailyActivities.Item1)
                    {
                        BsitterClassActivityDGV.Rows.Add(activity.Subject.SubjectName, activity.Activity, ConstantLiterals.STUDENT_MARK_SAVE_COLUMN_SAVE_CELL);
                        int rowIx = BsitterClassActivityDGV.Rows.Count;
                        BsitterClassActivityDGV.Rows[rowIx - 1].Cells["IorU"].Style.ForeColor = Color.FromArgb(33, 150, 243);
                        BsitterClassActivityDGV.Rows[rowIx - 1].Cells["IorU"].Style.Font = new Font("GAGALIN", 9);
                        BsitterClassActivityDGV.Rows[rowIx - 1].Cells["IorU"].Tag = (ConstantLiterals.STUDENT_MARK_UPDATE_LABEL_TAG, classroomID, activity.Subject.SubjectID, activity.ReportedAt);
                    }
                }
            }

            if (dailyActivities.Item2 != null)
            {
                if (dailyActivities.Item2.Count > 0)
                {
                    foreach (var Noactivity in dailyActivities.Item2)
                    {
                        BsitterClassActivityDGV.Rows.Add(Noactivity.SubjectName, string.Empty, ConstantLiterals.STUDENT_MARK_SAVE_COLUMN_SAVE_CELL);
                        int rowIx = BsitterClassActivityDGV.Rows.Count;
                        BsitterClassActivityDGV.Rows[rowIx - 1].Cells["IorU"].Style.ForeColor = Color.FromArgb(33, 150, 243);
                        BsitterClassActivityDGV.Rows[rowIx - 1].Cells["IorU"].Style.Font = new Font("GAGALIN", 9);
                        BsitterClassActivityDGV.Rows[rowIx - 1].Cells["IorU"].Tag = (ConstantLiterals.STUDENT_MARK_INSERT_LABEL_TAG, classroomID, Noactivity.SubjectID, DateTime.Now.Date.ToString("MM/dd/yyyy"));
                    }
                }
            }
        }

        //
        private void ResetBsitterActivityPanelControls()
        {
            DailyActivityBackBtn.Visible = false;
            DailyActivityFlPanel.Visible = true;
            DailyActivityFlPanel.Controls.Clear();
            DateOfclassActivityLbl.Text = string.Empty;
            BsitterClassActivityDGV.Visible = false;
            BsitterClassActivityDGV.Rows.Clear();
            DateOfclassActivityLbl.Text = "Daily class activity.";
        }

        // Back button picture-Box click event handler
        private void DailyActivityBackBtn_Click(object sender, EventArgs e)
        {
            BsitterClassActivityDGV.Visible = false;
            DailyActivityFlPanel.Visible = true;
            DailyActivityBackBtn.Visible = false;
            BsitterClassActivityDGV.Rows.Clear();
        }

        //
        private void BsitterClassActivityDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowIx = e.RowIndex;
            int colIx = e.ColumnIndex;

            if (rowIx >= 0 && colIx == BsitterClassActivityDGV.Columns["IorU"].Index)
            {
                if (BsitterClassActivityDGV.Rows[rowIx].Cells["IorU"].Tag is ValueTuple<string, int, int, string> tagValues)
                {
                    if (BsitterClassActivityDGV.Rows[rowIx].Cells["activity"].Value != null)
                    {
                        string act = BsitterClassActivityDGV.Rows[rowIx].Cells["activity"].Value.ToString();
                        if (babysitter.AddAndUpdateActivity(tagValues.Item1, tagValues.Item2, tagValues.Item3, tagValues.Item4, act))
                        {
                            BsitterClassActivityDGV.Rows.Clear();
                            GetDailyActivity(tagValues.Item2);
                        };
                    }
                }
            }
        }
        /*  Baby-sitter activity label click event handling END */

        /* Baby-sitter message label click event handling START */
        private void BsitterMsgLbl_Click(object sender, EventArgs e)
        {
            if (!BsitterMsgPanel.Visible)
            {
                if (BsitterAccPanel.Visible)
                {
                    BsitterAccPanel.Visible = false;
                    ResetBsitterAccountPanelControlsContent();
                }
                else if (BsitterActivityPanel.Visible)
                {
                    BsitterActivityPanel.Visible = false;
                    ResetBsitterActivityPanelControls();
                }
                else if (BsitterClassPanel.Visible)
                {
                    BsitterClassPanel.Visible = false;
                    ResetBsitterClassPanelControlsContent();
                }
                else if (BsAnnouncementPl.Visible)
                {
                    BsAnnouncementPl.Visible = false;
                    ClearBsAnnouncementPLControlsContentClear();
                }

                SetBsitterMessagePanel();
            }
        }

        //
        private void SetBsitterMessagePanel()
        {
            BsitterMsgPanel.Visible = true;
            ResetActivePanelIndicators();
            BsitterMsgActFlagTxtBx.Visible = true;

            var classrooms = babysitter.GetBabysitterAssignedClassroom();
            if (classrooms.Count > 0)
            {
                foreach (var classroom in classrooms)
                {
                    Button btn = new Button();
                    btn.Width = 161;
                    btn.Height = 150;
                    btn.Text = $"Classrooom\n{classroom.GradeLevel.ToString()}{classroom.SectionName}";
                    btn.Click += MessageClassBtn_click;
                    btn.Tag = classroom.classroomID;
                    StudentClassflowLayoutPanel.Controls.Add(btn);
                }
            }
        }

        //
        private void ResetBsitterMessageControlsContent()
        {
            StudentAccflowLayoutPanel.Controls.Clear();
            StudentClassflowLayoutPanel.Controls.Clear();
            StudentClassflowLayoutPanel.Visible = true;
            StudentAccflowLayoutPanel.Visible = false;
        }

        //
        private Panel SetupAccountPanelBanner(ref TextBox studentname, ref TextBox studentID, ref LinkLabel message)
        {
            Panel panel = new Panel();
            panel.Width = 508;
            panel.Height = 76;
            panel.Padding = new Padding(15, 15, 15, 15);
            panel.BorderStyle = BorderStyle.FixedSingle;

            PictureBox pictureBox = new PictureBox();
            pictureBox.DrawToBitmap(Resources.icons8_student_96, new Rectangle(new Point(0, 0), new Size(45, 45)));
            pictureBox.InitialImage = null;
            pictureBox.Size = new Size(45, 45);
            pictureBox.Location = new Point(16, 15);
            pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;

            panel.Controls.Add(pictureBox);
            panel.Controls.Add(studentname);
            panel.Controls.Add(studentID);
            panel.Controls.Add(message);

            return panel;
        }

        //
        private void MessageClassBtn_click(object? sender, EventArgs e)
        {
            Button? btn = sender as Button;
            if (!StudentListInBsitterAssClassDGV.Visible && btn != null)
            {
                StudentClassflowLayoutPanel.Visible = false;
                StudentAccflowLayoutPanel.Visible = true;
                StudentAccflowLayoutPanel.Controls.Clear();

                int classroomId = int.Parse(btn.Tag.ToString());
                var studentList = babysitter.GetClassroomStudents(classroomId);

                if (studentList.Count > 0)
                {
                    foreach (var student in studentList)
                    {
                        TextBox studentname = new TextBox();
                        string fullname = $"{student.FirstName} {student.MiddleName} {student.LastName}";
                        studentname.Text = $"Name : {fullname}";
                        studentname.Location = new Point(81, 10);
                        studentname.Width = 322;
                        studentname.Height = 24;
                        studentname.BorderStyle = BorderStyle.None;
                        studentname.Enabled = false;

                        TextBox studentID = new TextBox();
                        studentID.Text = $"Student ID : {student.classroomstudentID}";
                        studentID.Location = new Point(81, 40);
                        studentID.Width = 322;
                        studentID.Height = 24;
                        studentID.BorderStyle = BorderStyle.None;
                        studentID.Enabled = false;

                        LinkLabel msg = new LinkLabel();
                        msg.Text = "Message";
                        msg.Location = new Point(412, 20);
                        msg.Click += MsgLinklabel_Click;

                        var panel = SetupAccountPanelBanner(ref studentname, ref studentID, ref msg);
                        StudentAccflowLayoutPanel.Controls.Add(panel);
                    }
                }
            }
        }

        private void MsgLinklabel_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Test");
        }
        /* Baby-sitter message label click event handling END */

        /* Baby-sitter announcement label click event handling START */
        private void BsitterAnnounceLbl_Click(object sender, EventArgs e)
        {
            if (!BsAnnouncementPl.Visible)
            {
                if (BsitterAccPanel.Visible)
                {
                    BsitterAccPanel.Visible = false;
                    ResetBsitterAccountPanelControlsContent();
                }
                else if (BsitterActivityPanel.Visible)
                {
                    BsitterActivityPanel.Visible = false;
                    ResetBsitterActivityPanelControls();
                }
                else if (BsitterMsgPanel.Visible)
                {
                    BsitterMsgPanel.Visible = false;
                    ResetBsitterMessageControlsContent();
                }
                else if (BsitterClassPanel.Visible)
                {
                    BsitterClassPanel.Visible = false;
                    ResetBsitterClassPanelControlsContent();
                }

                SetBsAnnouncementPL();
            }
        }

        //
        private void SetBsAnnouncementPL()
        {
            BsAnnouncementPl.Visible = true;
            ResetActivePanelIndicators();
            BsitterAnnounceActFlagTxtBx.Visible = true;
            ClearBsAnnouncementPLControlsContentClear();

            var response = babysitter.GetAnnouncements();

            if (response != null)
            {
                foreach (var obj in response)
                {
                    BsAnnouncementfLPanel.Controls.Add(new SharedBehaviour().SetupAnnouncementPanel(obj));
                }
            }
        }

        private void ClearBsAnnouncementPLControlsContentClear() => BsAnnouncementfLPanel.Controls.Clear();
        /* Baby-sitter announcement label click event handling END */
    }
}
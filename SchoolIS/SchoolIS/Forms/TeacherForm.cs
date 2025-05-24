using Microsoft.Identity.Client;
using SchoolIS.Forms;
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
using System.Windows.Forms.VisualStyles;

namespace SchoolIS
{
    public partial class TeacherForm : Form
    {
        /* Datat Members Of TeacherForm */
        LoginForm loginForm;
        Teacher teacher;
        string closeOperation;

        /* Constructor */
        public TeacherForm(LoginForm loginForm, Guid accountId, string role, Guid employeeId, string firstname, string lastname, string middlename, string gender, string pwd)
        {
            InitializeComponent();

            this.teacher = new Teacher();
            this.teacher.account.AccountID = accountId;
            this.teacher.ID = employeeId;
            this.teacher.Role = role;
            this.teacher.FirstName = firstname;
            this.teacher.MiddleName = middlename;
            this.teacher.LastName = lastname;
            this.teacher.Gender = gender;
            this.teacher.account.Password = pwd;

            this.closeOperation = ConstantLiterals.CLOSE_LITERAL;
            this.loginForm = loginForm != null ? loginForm : new LoginForm();
            SetSubjectPanel();
        }

        // This Method is referenced for logout label click event
        private void logoutLbl_Click(object sender, EventArgs e)
        {
            ResetActivePanelIndicators();
            TFlogoutActiveFlagTxtBx.Visible = true;
            this.closeOperation = ConstantLiterals.LOGOUT_LITERAL;
            this.Close();
        }

        // Form closed event handler
        private void TeacherForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (this.closeOperation == ConstantLiterals.CLOSE_LITERAL) { this.loginForm.Close(); }
            else if (this.closeOperation == ConstantLiterals.LOGOUT_LITERAL)
            {
                if (File.Exists(ConstantLiterals.COOKIE_FILE_NAME)){File.Delete(ConstantLiterals.COOKIE_FILE_NAME);}
                this.loginForm.Show();
            }
        }

        /* Subject Panel Setup */
        private void subjectsLbl_Click(object sender, EventArgs e)
        {
            if (!subjectsPanel.Visible)
            {
                /* 
                   Set visiblity of announcement and resource panel to false 
                   and clearing their child flowlayout panel.
                */
                resourcePanel.Visible = false;
                resflowLayoutP.Controls.Clear();
                announcementPanel.Visible = false;
                announceflowLayoutP.Controls.Clear();
                accountPanel.Visible = false;

                SetSubjectPanel();
            }
        }

        //
        public void SetSubjectPanel()
        {
            backBtnPicBx.Visible = false;
            subjectsPanel.Visible = true;
            subjectsFlPanel.Visible = true;
            studentLstPanel.Visible = false;
            stuDGRV.Rows.Clear();
            classesPanel.Visible = false;
            classesPanel.Controls.Clear();
            ResetActivePanelIndicators();
            TeacherSubActiveFlagTxtBx.Visible = true;
            subjectsFlPanel.Controls.Clear();
            var response = this.teacher.FetchTeacherTeachingSubjects();

            if (response != null)
            {
                for (int i = 0; i < response.Count; i++)
                {
                    string sub = response[i].subjectID.SubjectName;
                    int glevel = response[i].subjectID.GradeLevel;

                    Button btn = new Button();
                    btn.Width = 161;
                    btn.Height = 150;
                    btn.Text = $"{sub} \n For Grade {glevel.ToString()}";
                    btn.Tag = response[i].subjectID.SubjectID;
                    btn.Click += Btn_Click;
                    subjectsFlPanel.Controls.Add(btn);

                    for (int j = i + 1; j < response.Count; j++)
                    {
                        if (sub == response[j].subjectID.SubjectName && glevel == response[j].subjectID.GradeLevel) { response.RemoveAt(j); }
                    }
                }
            }
            else
            {
                MessageBox.Show(ConstantLiterals.MESSAGE_BOX_ERROR_TITTLE);
            }
        }

        //
        private void Btn_Click(object? sender, EventArgs e)
        {
            Button? subjectBtn = sender as Button;
            if (subjectBtn != null)
            {
                int subjectId = int.Parse(subjectBtn.Tag.ToString());
                subjectsFlPanel.Visible = false;
                backBtnPicBx.Visible = true;
                classesPanel.Visible = true;
                classesPanel.Controls.Clear();

                var response = this.teacher.FetchClassesForSubject(subjectId);
                if (response != null)
                {
                    foreach (var classroom in response)
                    {
                        var tuple = (subjectId, classroom.classroomID);
                        Button btn = new Button
                        {
                            Width = 161,
                            Height = 150,
                            Text = $"{classroom.GradeLevel}{classroom.SectionName}",
                            Tag = tuple
                        };

                        btn.Click += classBtn_Click;
                        classesPanel.Controls.Add(btn);
                    }
                }
            }
        }

        //
        private void classBtn_Click(object? sender, EventArgs e)
        {
            Button? classBtn = sender as Button;
            if (classBtn != null)
            {
                classesPanel.Visible = false;
                studentLstPanel.Visible = true;
                if (classBtn.Tag is ValueTuple<int, int> tuples)
                {
                    int subjectId = tuples.Item1;
                    int classroomId = tuples.Item2;
                    FillStudentMarkListDGV(subjectId, classroomId);
                }
            }
        }

        //
        public void FillStudentMarkListDGV(int subjectId, int classroomId)
        {
            var result = this.teacher.FetchClassStudentsMarkList(subjectId, classroomId);
            stuDGRV.Rows.Clear();

            if (result.Count == 2)
            {
                if (result[0].Count > 0)
                {
                    foreach (var classStudent in result[0])
                    {
                        string studentFullName = $"{classStudent.FirstName} {classStudent.MiddleName} {classStudent.LastName}";
                        stuDGRV.Rows.Add(studentFullName, classStudent.markList[0].Assesment, classStudent.markList[0].Project, classStudent.markList[0].MidExam, classStudent.markList[0].FinalExam, ConstantLiterals.STUDENT_MARK_SAVE_COLUMN_NAME);
                        int rowIx = stuDGRV.Rows.Count;
                        stuDGRV.Rows[rowIx - 1].Cells[ConstantLiterals.STUDENT_MARK_SAVE_COLUMN_NAME].Style.ForeColor = Color.FromArgb(33, 150, 243);
                        stuDGRV.Rows[rowIx - 1].Cells[ConstantLiterals.STUDENT_MARK_SAVE_COLUMN_NAME].Style.Font = new Font("GAGALIN", 9);
                        stuDGRV.Rows[rowIx - 1].Cells[ConstantLiterals.STUDENT_MARK_SAVE_COLUMN_NAME].Tag = (ConstantLiterals.STUDENT_MARK_UPDATE_LABEL_TAG, classStudent.classroomstudentID, subjectId, classroomId);
                    }
                }
            }

            if (result.Count == 2)
            {
                if (result[1].Count > 0)
                {
                    foreach (var classStudent in result[1])
                    {
                        string studentFullName = $"{classStudent.FirstName} {classStudent.MiddleName} {classStudent.LastName}";
                        stuDGRV.Rows.Add(studentFullName, string.Empty, string.Empty, string.Empty, string.Empty, ConstantLiterals.STUDENT_MARK_SAVE_COLUMN_SAVE_CELL);
                        int rowIx = stuDGRV.Rows.Count;
                        stuDGRV.Rows[rowIx - 1].Cells[ConstantLiterals.STUDENT_MARK_SAVE_COLUMN_NAME].Style.ForeColor = Color.FromArgb(33, 150, 243);
                        stuDGRV.Rows[rowIx - 1].Cells[ConstantLiterals.STUDENT_MARK_SAVE_COLUMN_NAME].Style.Font = new Font("GAGALIN", 9);
                        stuDGRV.Rows[rowIx - 1].Cells[ConstantLiterals.STUDENT_MARK_SAVE_COLUMN_NAME].Tag = (ConstantLiterals.STUDENT_MARK_INSERT_LABEL_TAG, classStudent.classroomstudentID, subjectId, classroomId);
                    }
                }
            }
        }

        // This Method is referenced for student grid-view cell content click event
        private void StuDGRV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowIx = e.RowIndex;
            int colIx = e.ColumnIndex;

            if (rowIx >= 0 && colIx == stuDGRV.Columns[ConstantLiterals.STUDENT_MARK_SAVE_COLUMN_NAME].Index)
            {
                if (stuDGRV.Rows[rowIx].Cells[ConstantLiterals.STUDENT_MARK_SAVE_COLUMN_NAME].Tag is ValueTuple<string, int, int, int> tagValues)
                {
                    decimal Assesment, project, midExam, finalExam;
                    if (decimal.TryParse(stuDGRV.Rows[rowIx].Cells["Assesment"].Value.ToString(), out Assesment) &&
                        decimal.TryParse(stuDGRV.Rows[rowIx].Cells["project"].Value.ToString(), out project) &&
                        decimal.TryParse(stuDGRV.Rows[rowIx].Cells["midExam"].Value.ToString(), out midExam) &&
                        decimal.TryParse(stuDGRV.Rows[rowIx].Cells["finalExam"].Value.ToString(), out finalExam))
                    {
                        if (Assesment >= 0 && Assesment <= ConstantLiterals.ASSESMENT_MAX_VALUE &&
                            project >= 0 && project <= ConstantLiterals.PROJECT_MAX_VALUE &&
                            midExam >= 0 && midExam <= ConstantLiterals.MIDEXAM_MAX_VALUE &&
                            finalExam >= 0 && finalExam <= ConstantLiterals.FINALEXAM_MAX_VALUE)
                        {
                            decimal[] studentmarks = new decimal[] { Assesment, project, midExam, finalExam };
                            teacher.InsertOrUpdateStudentMarkOnSubject(tagValues.Item1, tagValues.Item2, tagValues.Item3, studentmarks);
                            FillStudentMarkListDGV(tagValues.Item3, tagValues.Item4);
                        }
                    }
                }
            }
        }

        /* Announcement Panel Setup START */
        private void AnnouncementLbl_Click(object sender, EventArgs e)
        {
            if (!announcementPanel.Visible)
            {
                /* 
                   Set visiblity of subject and resource panel to false 
                   and clearing their child flowlayout panel.
                */
                subjectsPanel.Visible = false;
                subjectsFlPanel.Controls.Clear();
                stuDGRV.Rows.Clear();
                classesPanel.Controls.Clear();
                resourcePanel.Visible = false;
                resflowLayoutP.Controls.Clear();
                accountPanel.Visible = false;

                SetAnnouncementPanel();
            }
        }

        //
        private void SetAnnouncementPanel()
        {
            announcementPanel.Visible = true;
            announceflowLayoutP.Controls.Clear();
            ResetActivePanelIndicators();
            TeacherAnnActiveFlagTxtBx.Visible = true;

            var response = teacher.GetAnnouncements();

            if (response != null) 
            {
                foreach (var item in response) 
                {
                    announceflowLayoutP.Controls.Add(new SharedBehaviour().SetupAnnouncementPanel(item));
                }
            }
        }

        /* Resourec Panel Setup START */
        private void resourcesLbl_Click(object sender, EventArgs e)
        {
            if (!resourcePanel.Visible)
            {
                /* 
                   Set visiblity of announcement and subject panel to false 
                   and clearing their child flowlayout panel.
                */
                subjectsPanel.Visible = false;
                subjectsFlPanel.Controls.Clear();
                stuDGRV.Rows.Clear();
                classesPanel.Controls.Clear();
                announcementPanel.Visible = false;
                announceflowLayoutP.Controls.Clear();
                accountPanel.Visible = false;

                SetResourcePanel();
            }
        }

        //
        public void SetResourcePanel()
        {
            resourcePanel.Visible = true;
            resflowLayoutP.Controls.Clear();
            ResetActivePanelIndicators();
            TeacherResActiveFlagTxtBx.Visible = true;
        }

        /* Back button event handler */
        private void backBtnPicBx_Click(object sender, EventArgs e)
        {
            if (classesPanel.Visible)
            {
                SetSubjectPanel();
            }
            else if (studentLstPanel.Visible)
            {
                studentLstPanel.Visible = false;
                classesPanel.Visible = true;
            }
        }

        /* Setting Account Panel */
        private void accountLbl_Click(object sender, EventArgs e)
        {
            if (!accountPanel.Visible)
            {
                /* 
                   Set visiblity of announcement, resource and subject panel to false 
                   and clearing their child flowlayout panel.
                */
                subjectsPanel.Visible = false;
                subjectsFlPanel.Controls.Clear();
                stuDGRV.Rows.Clear();
                classesPanel.Controls.Clear();
                announcementPanel.Visible = false;
                announceflowLayoutP.Controls.Clear();
                resourcePanel.Visible = false;
                resflowLayoutP.Controls.Clear();

                SetAccountPanel();
            }
        }

        //
        public void SetAccountPanel()
        {
            accountPanel.Visible = true;
            accountViewPanel.Visible = true;
            changePwdPanel.Visible = false;
            ResetActivePanelIndicators();
            TeacherAccActiveFlagTxtBx.Visible = true;

            teacherNameLbl.Text = $"{teacher.FirstName} {teacher.MiddleName} {teacher.LastName}";
            genderLbl.Text = teacher.Gender;
            roleLbl.Text = teacher.Role;
        }

        // This Method is referenced for change Password link label click event
        private void changePwdLinkLbl_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (accountPanel.Visible && accountViewPanel.Visible)
            {
                accountViewPanel.Visible = false;
                changePwdPanel.Visible = true;
                oldPwdTxtBx.Clear();
                newPwdTxtBx.Clear();
                retypedPwdTxtBx.Clear();
            }
        }

        // This Method is referenced for close picture-box click event
        private void closePictureBx_Click(object sender, EventArgs e)
        {
            if (accountPanel.Visible && changePwdPanel.Visible)
            {
                accountViewPanel.Visible = true;
                changePwdPanel.Visible = false;
            }
        }

        // This Method is referenced for change-password button click event
        private void changePwdBtn_Click(object sender, EventArgs e)
        {
            string oldPwd = oldPwdTxtBx.Text;
            string newPwd = newPwdTxtBx.Text;
            string retypedPwd = retypedPwdTxtBx.Text;

            if (oldPwd != String.Empty && newPwd != String.Empty && retypedPwd != String.Empty)
            {
                if (newPwd.Length >= 6)
                {
                    if (newPwd == retypedPwd)
                    {
                        if (teacher.account.Password == oldPwd)
                        {
                            if (teacher.account.ChangePassword(newPwd))
                            {
                                changePwdMsgLbl.Text = ConstantLiterals.PASSWORD_CHANGED;
                                changePwdMsgLbl.ForeColor = Color.Green;
                                oldPwdTxtBx.Clear();
                                newPwdTxtBx.Clear();
                                retypedPwdTxtBx.Clear();
                            }
                        }
                        else
                        {
                            changePwdMsgLbl.Text = ConstantLiterals.INCORRECT_OLD_PASSWORD;
                            changePwdMsgLbl.ForeColor = Color.IndianRed;
                        }
                    }
                    else
                    {
                        changePwdMsgLbl.Text = ConstantLiterals.INCORRECT_RETYPED_PASSWORD;
                        changePwdMsgLbl.ForeColor = Color.IndianRed;
                    }
                }
                else
                {
                    changePwdMsgLbl.Text = ConstantLiterals.INVALID_PASSWORD_LENGTH;
                    changePwdMsgLbl.ForeColor = Color.IndianRed;
                }
            }
            else
            {
                changePwdMsgLbl.Text = ConstantLiterals.FORM_INPUT_WARNING_MESSAGE;
                changePwdMsgLbl.ForeColor = Color.IndianRed;
            }
        }

        // comment
        private void ResetActivePanelIndicators()
        {
            TeacherAccActiveFlagTxtBx.Visible = false;
            TeacherAnnActiveFlagTxtBx.Visible = false;
            TeacherHelpActiveFlagTxtBx.Visible = false;
            TeacherResActiveFlagTxtBx.Visible = false;
            TeacherSubActiveFlagTxtBx.Visible = false;
            TFAboutActiveFlagTxtBx.Visible = false;
            TFlogoutActiveFlagTxtBx.Visible = false;
        }
    }
}
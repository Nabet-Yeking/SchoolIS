using Microsoft.VisualBasic.Logging;
using SchoolIS.Forms;
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using SchoolIS.Controllers;
using SchoolIS.DTOs;

namespace SchoolIS
{
    public partial class AdminForm : Form
    {
        /* Data Members */
        LoginForm? loginForm;
        Admin admin;
        string opFlag;

        /* Adapters for dashboard objects list view */
        List<MinimizedBasicInfo>? userObjectLists;
        List<Classroom>? classroomsLists;
        int noMaleStaff = 0, noFemaleStaff = 0;

        /* Constructors */
        public AdminForm(LoginForm loginForm, Guid accountId, string role, Guid employeeId, string firstname, string lastname, string middlename, string gender, string pwd)
        {
            InitializeComponent();

            admin = new Admin();
            admin.account.AccountID = accountId;
            admin.account.Role = role;
            admin.ID = employeeId;
            admin.FirstName = firstname;
            admin.LastName = lastname;
            admin.MiddleName = middlename;
            admin.Gender = gender;
            admin.account.Password = pwd;

            this.loginForm = loginForm != null ? loginForm : new LoginForm();
            opFlag = ConstantLiterals.CLOSE_LITERAL;
            this.loginForm.Hide();
            SetDashboardViewPanel();
        }

        // Admin form closed event handler
        private void AdminForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (loginForm != null && opFlag.Equals(ConstantLiterals.LOGOUT_LITERAL)) { this.loginForm.Show(); }
            else if (loginForm != null) { this.loginForm.Close(); }
        }

        // Radio button click event handler
        private void assignRadioBtn_Click(object sender, EventArgs e)
        {
            if (assignRadioBtn.Checked)
            {
                List<Classroom> classrooms = admin.GetAllClassrooms();
                if (classrooms.Count > 0)
                {
                    foreach (var classroom in classrooms)
                    {
                        string c = $"{classroom.GradeLevel}{classroom.SectionName}";
                        assignClasstoStudentCmbBx.Items.Add(c);
                    }
                }
                assignRadioBtn.Checked = false;
            }
            else
            {
                assignClasstoStudentCmbBx.Items.Clear();
                assignRadioBtn.Checked = true;
            }
        }

        /* Dashboard-Panel Click Event Handling START */
        private void dashboardLbl_Click(object sender, EventArgs e)
        {
            if (!dashboardViewPanel.Visible)
            {
                if (addPanel.Visible)
                {
                    addPanel.Visible = false;
                    AddPanelElementsContentClear();
                }
                else if (assignPanel.Visible)
                {
                    assignPanel.Visible = false;
                    AssignPanelElementsContentClear();
                }
                else if (registerPanel.Visible)
                {
                    registerPanel.Visible = false;
                    RegisterPanelElemnetsContentClear();
                }
                else if (AdminAnnouncementPl.Visible)
                {
                    AdminAnnouncementPl.Visible = false;
                    AnnouncementPanelControlsContentClear();
                }

                SetActivePanelFlag(); // Clear other panels active panel indicator
                dashboardActiveFlagTxtBx.Visible = true; // Set dashboard panel active panel indicator to visible
                SetDashboardViewPanel();
            }
        }

        // This method fill data control which is the first visible control of dashboard view panel
        private void SetDashboardViewPanel()
        {
            RefershDashboardView();
            dashboardViewPanel.Visible = true;
            bannerViewPanel.Visible = true;
            listofObjectsfromBannerPanel.Visible = false;
            RefereshDashPanelPicBx.Visible = true;
            BackDashPanelPicBx.Visible = false;

            if (userObjectLists != null)
            {
                int noStudent = 0, noAdmin = 0, noBabysitter = 0, noTeacher = 0, noParent = 0;

                foreach (var userObject in userObjectLists)
                {
                    switch (userObject.Role)
                    {
                        case ConstantLiterals.TEACHER:
                            noTeacher++;
                            break;
                        case ConstantLiterals.ADMIN:
                            noAdmin++;
                            break;
                        case ConstantLiterals.PARENT:
                            noParent++;
                            break;
                        case ConstantLiterals.BABYSITTER:
                            noBabysitter++;
                            break;
                        case ConstantLiterals.STUDENT:
                            noStudent++;
                            break;
                    }
                }

                noStudentLbl.Text = noStudent.ToString();
                noTeacherLbl.Text = noTeacher.ToString();
                noAdminsLbl.Text = noAdmin.ToString();
                noParentLbl.Text = noParent.ToString();
                noBabysitterLbl.Text = noBabysitter.ToString();
                noFemaleStaffLbl.Text = noFemaleStaff.ToString();
                noMaleStaffLbl.Text = noMaleStaff.ToString();
            }

            if (classroomsLists != null)
            {
                noClassesLbl.Text = classroomsLists.Count.ToString();
            }
        }

        // This method refill adapters which used as a data source for DGV(Data Grid View)
        private void RefershDashboardView()
        {
            var list = admin.FetchAllUserInformation();
            if (list.Item1 != null)
            {
                userObjectLists = list.Item1;
                noMaleStaff = list.Item4;
                noFemaleStaff = list.Item3;
            }

            if (list.Item2 != null)
            {
                classroomsLists = list.Item2;
            }
        }

        // This method handle refersh Picture-Box type control, which it is under dashboard panel control, of its' click event
        private void RefereshDashPanelPicBx_Click(object sender, EventArgs e) => SetDashboardViewPanel();

        // This method handle back Picture-Box type control, which it is under dashboard panel control, of its' click event
        private void BackDashPanelPicBx_Click(object sender, EventArgs e)
        {
            if (dashboardViewPanel.Visible)
            {
                bannerViewPanel.Visible = true;
                listofObjectsfromBannerPanel.Visible = false;
                BackDashPanelPicBx.Visible = false;
                RefereshDashPanelPicBx.Visible = true;
            }
        }

        // This method reset controls data under dashboard panel 
        public void DashboardPanelElementsClear()
        {
            // Banner panel clear
            noStudentLbl.Text = new int().ToString();
            noTeacherLbl.Text = new int().ToString();
            noAdminsLbl.Text = new int().ToString();
            noParentLbl.Text = new int().ToString();
            noBabysitterLbl.Text = new int().ToString();
            noFemaleStaffLbl.Text = new int().ToString();
            noMaleStaffLbl.Text = new int().ToString();
            noClassesLbl.Text = new int().ToString();
            lstofObjDGRV.DataSource = null;
        }

        // This method is set visiblity of the list of user objects panel to true
        // And set the userobjects adapter as a data source of Data Grid View 
        private void BannerLinkLbl_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string userType = string.Empty;
            if (e != null && e.Link != null && userObjectLists != null)
            {
                LinkLabel? templinkLbl = sender as LinkLabel;
                if (templinkLbl != null) userType = templinkLbl.Tag as string;

                if (userType != string.Empty)
                {
                    int flag = 0;
                    List<MinimizedBasicInfo> temp = new List<MinimizedBasicInfo>();
                    foreach (var userObj in userObjectLists)
                    {
                        if (userType == userObj.Role)
                        {
                            temp.Add(userObj);
                            flag = 1;
                        }
                        else
                        {
                            if (flag == 1) { break; }
                        }
                    }
                    lstofObjDGRV.DataSource = temp; // Set an adapter to DGV(Data Grid View) as a data source
                }

                RefereshDashPanelPicBx.Visible = false;
                BackDashPanelPicBx.Visible = true;
                bannerViewPanel.Visible = false;
                listofObjectsfromBannerPanel.Visible = true;
            }
        }

        // This method is set visiblity of the list of user objects panel to true
        // And set the classlist adapter as a data source of Data Grid View  
        private void ClassesBannerLinkLbl_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (classroomsLists != null)
            {
                lstofObjDGRV.DataSource = classroomsLists; // Setting an adapter to DGV(Data Grid View) as a data source
                bannerViewPanel.Visible = false;
                listofObjectsfromBannerPanel.Visible = true;
                RefereshDashPanelPicBx.Visible = false;
                BackDashPanelPicBx.Visible = true;
            }
        }
        /* Dashboard-Panel Click Event Handling END */

        /* Add-Panel Click Event Handling START */
        private void addLbl_Click(object sender, EventArgs e)
        {
            if (!addPanel.Visible)
            {
                if (dashboardViewPanel.Visible)
                {
                    dashboardViewPanel.Visible = false;
                    DashboardPanelElementsClear();
                }
                else if (assignPanel.Visible)
                {
                    assignPanel.Visible = false;
                    AssignPanelElementsContentClear();
                }
                else if (registerPanel.Visible)
                {
                    registerPanel.Visible = false;
                    RegisterPanelElemnetsContentClear();
                }
                else if (AdminAnnouncementPl.Visible)
                {
                    AdminAnnouncementPl.Visible = false;
                    AnnouncementPanelControlsContentClear();
                }

                SetActivePanelFlag(); // Set visiblity of active panel indicator of other panels to false
                addActiveFlagTxtBx.Visible = true;
                addPanel.Visible = true;
                SetAddSubjectTabPage();
            }
        }

        // This method reset controls data under add panel
        private void AddPanelElementsContentClear()
        {
            // Add-subject tab page elements
            selectedGradeLvlComBx.Items.Clear();
            addSubjectDesTxtBx.Clear();
            addSubjectNameTxtBx.Clear();
            availableSubjectDGRV.Rows.Clear();
            addSubjecterrMsgLbl.Text = String.Empty;

            // Add-grade level tab page elements
            gradeLvlNumericUD.Value = new decimal();
            availableGradeLvlDGRV.DataSource = null;
            addGradeerrMsgLbl.Text = String.Empty;

            // Add-classroom tab page elements
            addClassroomSecNTxtBx.Clear();
            gradeLvlCmbBx.Items.Clear();
            addClassDGRV.DataSource = null;
            addClasserrMsgLbl.Text = String.Empty;
        }

        /* Add-Panel Click Event Handling END */

        /* Register-Panel Click Event Handling START */
        private void registerLbl_Click(object sender, EventArgs e)
        {
            if (!registerPanel.Visible)
            {
                if (addPanel.Visible)
                {
                    addPanel.Visible = false;
                    AddPanelElementsContentClear();
                }
                else if (assignPanel.Visible)
                {
                    assignPanel.Visible = false;
                    AssignPanelElementsContentClear();
                }
                else if (dashboardViewPanel.Visible)
                {
                    dashboardViewPanel.Visible = false;
                    DashboardPanelElementsClear();
                }
                else if (AdminAnnouncementPl.Visible)
                {
                    AdminAnnouncementPl.Visible = false;
                    AnnouncementPanelControlsContentClear();
                }

                SetActivePanelFlag(); // Set active panel indicator of all panels to false 
                registerActiveFlagTxtBx.Visible = true;
                registerPanel.Visible = true;
            }
        }

        // This method is reset controls data udner register panel
        private void RegisterPanelElemnetsContentClear(bool BothForm = true, int WhichForm = -1)
        {
            if (BothForm || WhichForm == 1)
            {
                // Register student tab page elements content clearing
                studentFNameTxtBx.Clear();
                studentLNameTxtBx.Clear();
                studentMNameTxtBx.Clear();
                studentAddressTxtBx.Clear();
                studentPNumTxtBx.Clear();
                studentGenderComBx.SelectedIndex = -1;
                studentBirthPicker.Value = DateTime.Now;
                studentDOJPicker.Value = DateTime.Now;
                assignClasstoStudentCmbBx.ResetText();
                assignRadioBtn.Checked = false;

                studentParentFName.Clear();
                studentParentMName.Clear();
                studentParentLName.Clear();
                studentParentPNum.Clear();
                studentParentGenderCmbBx.SelectedIndex = -1;
                studentParentAddress.Clear();
                studentParentEmail.Clear();
            }

            if (BothForm || WhichForm == 2)
            {
                // Register employee tab page elements content clearing
                EmpFNameTxtBx.Clear();
                EmpMNameTxtBx.Clear();
                EmpLNameTxtBx.Clear();
                employeeEmailTxtBx.Clear();
                EmpAddressTxtBx.Clear();
                EmpPNumTxtBx.Clear();
                EmpAgeViewTxtBx.Clear();
                EmpBirthPicker.Value = DateTime.Now;
                EmpGenderCmbBx.SelectedIndex = -1;
                EmpRoleCmbBx.SelectedIndex = -1;
            }
        }
        /* Register-Panel Click Event Handling END */

        /* Assign-Panel Click Event Handling START */
        private void assignLbl_Click(object sender, EventArgs e)
        {
            if (!assignPanel.Visible)
            {
                if (addPanel.Visible)
                {
                    addPanel.Visible = false;
                    AddPanelElementsContentClear();
                }
                else if (dashboardViewPanel.Visible)
                {
                    dashboardViewPanel.Visible = false;
                    DashboardPanelElementsClear();
                }
                else if (registerPanel.Visible)
                {
                    registerPanel.Visible = false;
                    RegisterPanelElemnetsContentClear();
                }
                else if (AdminAnnouncementPl.Visible)
                {
                    AdminAnnouncementPl.Visible = false;
                    AnnouncementPanelControlsContentClear();
                }

                SetActivePanelFlag(); // Set active panel indicator of all panels to false
                assignActiveFlagTxtBx.Visible = true;
                assignPanel.Visible = true;
                SetAssignPanelAssignTeacherPanel();
            }
        }

        // This method is reset controls data under assign panel 
        private void AssignPanelElementsContentClear()
        {
            // Assign teacher tab page elements clearing
            assignTeacherDGRV.Rows.Clear();
            teacherAssignerrMsgLbl.Text = String.Empty;
            assignTeacherClassroomCmbBx.Items.Clear();
            assignTeacherSubjectCmbBx.Items.Clear();

            // Assign student tab page elements clearing
            assignStudentClassroomCmbBx.Items.Clear();
            assignStudentErrMsgLbl.Text = String.Empty;
            assignStudentDGRV.Rows.Clear();

            // Assign babysitter tab page elements clearing
            assignBabysitterClassCmbBx.Items.Clear();
            assignBabysitterDGRV.Rows.Clear();
            assignBabysitterErrMsgLbl.Text = String.Empty;
        }
        /* Assign-Panel Click Event Handling END */

        // This method handle logout logic link label Click event
        private void logoutLbl_Click(object sender, EventArgs e)
        {
            SetActivePanelFlag();
            logoutActiveFlagTxtBx.Visible = true;

            opFlag = ConstantLiterals.LOGOUT_LITERAL;
            if (File.Exists(ConstantLiterals.COOKIE_FILE_NAME)) { File.Delete(ConstantLiterals.COOKIE_FILE_NAME); }
            this.Close();
        }

        // This methos handle clear form label click event
        private void RegistrationFormCleanerLbl_Click(object sender, EventArgs e)
        {
            Label? label = sender as Label;
            if (label != null)
            {
                if (label.Name == studentFormCleanerLbl.Name)
                {
                    RegisterPanelElemnetsContentClear(false, 1);
                }
                else
                {
                    RegisterPanelElemnetsContentClear(false, 2);
                }
            }
        }

        // This method reset visiblity of active panel indicator flag to false
        private void SetActivePanelFlag()
        {
            dashboardActiveFlagTxtBx.Visible = false;
            addActiveFlagTxtBx.Visible = false;
            assignActiveFlagTxtBx.Visible = false;
            registerActiveFlagTxtBx.Visible = false;
            announceActiveFlagTxtBx.Visible = false;
            resActiveFlagTxtBx.Visible = false;
            aboutActiveFlagTxtBx.Visible = false;
            logoutActiveFlagTxtBx.Visible = false;
        }

        /* Registration-tab-pages logic handling START */
        // This method handle a button in employee registration panel of click event
        private void EmpInfoRegBtn_Click(object sender, EventArgs e)
        {
            // Extracting data from text-box type controls
            BasicInfo basicInfo = new BasicInfo();
            basicInfo.FirstName = EmpFNameTxtBx.Text;
            basicInfo.MiddleName = EmpMNameTxtBx.Text;
            basicInfo.LastName = EmpLNameTxtBx.Text;
            basicInfo.Address = EmpAddressTxtBx.Text;
            basicInfo.PhoneNo = EmpPNumTxtBx.Text;
            basicInfo.Email = employeeEmailTxtBx.Text;
            basicInfo.DateOfBirth = EmpBirthPicker.Value.ToString();
            basicInfo.DateOfJoin = DateOfJoindatePicker.Value.ToString();

            // Extracting data from Combo-Box type controls
            if (EmpGenderCmbBx.SelectedIndex > -1) { basicInfo.Gender = EmpGenderCmbBx.SelectedItem.ToString(); }
            else { basicInfo.Gender = String.Empty; }
            if (EmpRoleCmbBx.SelectedIndex > -1) { basicInfo.Role = EmpRoleCmbBx.SelectedItem.ToString(); }
            else { basicInfo.Role = String.Empty; }

            // Validating that all controls was have a data
            if (basicInfo.FirstName == String.Empty || basicInfo.MiddleName == String.Empty || basicInfo.LastName == String.Empty || basicInfo.Address == String.Empty || basicInfo.Email == String.Empty
                || basicInfo.PhoneNo == String.Empty || basicInfo.Gender == String.Empty || basicInfo.Role == String.Empty)
            {
                MessageBox.Show(ConstantLiterals.FORM_INPUT_WARNING_MESSAGE, ConstantLiterals.MESSAGE_BOX_ERROR_TITTLE, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                // Invoking a method which is a member of admin
                if (admin.RegisterEmployee(basicInfo))
                {
                    MessageBox.Show(ConstantLiterals.SUCCESSFUL_REGISTRATION, ConstantLiterals.MESSAGE_BOX_SUCCESS_TITTLE, MessageBoxButtons.OK);
                }
            }
        }

        //
        private void studentInfoRegBtn_Click(object sender, EventArgs e)
        {
            //
            string FN = studentFNameTxtBx.Text;
            string LN = studentLNameTxtBx.Text;
            string MN = studentMNameTxtBx.Text;
            string As = studentAddressTxtBx.Text;
            string PN = studentPNumTxtBx.Text;
            string GE = studentGenderComBx.SelectedIndex > -1 ? studentGenderComBx.SelectedItem.ToString() : string.Empty;
            string DB = studentBirthPicker.Value.ToString();
            string DJ = studentDOJPicker.Value.ToString();
            string Class = string.Empty;

            //
            if (FN != string.Empty && LN != string.Empty && MN != string.Empty && As != string.Empty && DJ != string.Empty
                && LN != string.Empty && PN != string.Empty && GE != string.Empty && DB != string.Empty)
            {
                Student student = new Student();
                student.FirstName = FN;
                student.LastName = LN;
                student.MiddleName = MN;
                student.Address = As;
                student.PhoneNo = PN;
                student.Gender = GE;
                student.DateOfBirth = DB;
                student.DateOfJoin = DJ;

                //
                if (!assignRadioBtn.Checked && assignClasstoStudentCmbBx.SelectedIndex > -1)
                {
                    Class = assignClasstoStudentCmbBx.SelectedItem.ToString();
                }
                else if (!assignRadioBtn.Checked)
                {
                    assignClasstoStudentCmbBx.Focus();
                    MessageBox.Show("Assign Class Radio Button is Unchecked!", ConstantLiterals.MESSAGE_BOX_ERROR_TITTLE, MessageBoxButtons.OK);
                    return;
                }

                // Parent information validation
                student.Parent.FirstName = studentParentFName.Text;
                student.Parent.MiddleName = studentParentMName.Text;
                student.Parent.LastName = studentParentLName.Text;
                student.Parent.Address = studentParentAddress.Text;
                student.Parent.PhoneNo = studentParentPNum.Text;
                student.Parent.Email = studentParentEmail.Text;
                student.Parent.Gender = studentParentGenderCmbBx.SelectedIndex > -1 ? studentParentGenderCmbBx.SelectedItem.ToString() : string.Empty;

                //
                if (student.Parent.FirstName != string.Empty && student.Parent.MiddleName != string.Empty
                    && student.Parent.LastName != string.Empty && student.Parent.Address != string.Empty
                    && student.Parent.PhoneNo != string.Empty && student.Parent.Email != string.Empty
                    && student.Parent.Gender != string.Empty)
                {
                    if (admin.RegisterStudent(student, Class))
                    {
                        MessageBox.Show(ConstantLiterals.SUCCESSFUL_REGISTRATION, ConstantLiterals.MESSAGE_BOX_SUCCESS_TITTLE, MessageBoxButtons.OK);
                    }
                    else
                    {
                        MessageBox.Show(ConstantLiterals.UNSUCCESSFUL_REGISTRATION, ConstantLiterals.MESSAGE_BOX_ERROR_TITTLE, MessageBoxButtons.OK);
                    }
                }
                else
                {
                    studentParentFName.Focus();
                    MessageBox.Show(ConstantLiterals.FORM_INPUT_WARNING_MESSAGE, ConstantLiterals.MESSAGE_BOX_ERROR_TITTLE, MessageBoxButtons.OK);
                }
            }
            else
            {
                studentFNameTxtBx.Focus();
                MessageBox.Show(ConstantLiterals.FORM_INPUT_WARNING_MESSAGE, ConstantLiterals.MESSAGE_BOX_ERROR_TITTLE, MessageBoxButtons.OK);
            }
        }

        //
        private void studentDOJPicker_ValueChanged(object sender, EventArgs e) => textBox1.Text = (DateTime.Now.Year - studentDOJPicker.Value.Year).ToString();

        // This method handle a date picker in employee registration panel of value changed event
        private void DateOfJoindatePicker_ValueChanged(object sender, EventArgs e) => DateOfJoinViewTxtBx.Text = (DateTime.Now.Year - DateOfJoindatePicker.Value.Year).ToString();

        // This method handle a date picker in student registration panel of value changed event
        private void studentBirthPicker_ValueChanged(object sender, EventArgs e)
        {
            int BirthYear = studentBirthPicker.Value.Year;
            studentAgeViewTxtBx.Text = (DateTime.Now.Year - BirthYear).ToString();
        }

        // This method handle a date picker in employee registration panel of value changed event
        private void EmpBirthPicker_ValueChanged(object sender, EventArgs e)
        {
            int BirthYear = EmpBirthPicker.Value.Year;
            EmpAgeViewTxtBx.Text = (DateTime.Now.Year - BirthYear).ToString();
        }
        /*  Registration tab-pages logic handling END */

        /* Add-panel tab pages logic handling START */
        /* Add-Grade tab page logic START */
        private void addGradeLvlBtn_Click(object sender, EventArgs e)
        {
            int gradelevel = (int)gradeLvlNumericUD.Value;
            if (gradelevel > 0 && gradelevel <= 12)
            {
                int Rows = availableGradeLvlDGRV.Rows.Count;
                if (Rows > 0)
                {
                    for (int i = 0; i < Rows; i++)
                    {
                        int availableGrade = int.Parse(availableGradeLvlDGRV.Rows[i].Cells["GradeLevel"].Value.ToString());
                        if (availableGrade == gradelevel)
                        {
                            addGradeerrMsgLbl.Text = ConstantLiterals.ADD_DUPLICATION_WARNING;
                            return;
                        }
                    }
                }
                admin.AddGradeLevel(gradelevel);
                SetAddGradeLevelTabPage();
            }
            else { addGradeerrMsgLbl.Text = ConstantLiterals.INVALID_DATA_WARNING; }
        }

        //
        private void SetAddGradeLevelTabPage()
        {
            var gradelevels = admin.GetGradeLevels();
            if (gradelevels != null && gradelevels.Count > 0)
            {
                availableGradeLvlDGRV.DataSource = gradelevels;
            }
        }
        /* Add-Grade tab page logic END */

        // This method handle selected event of add tab control
        private void AddtabControl_Selected(object sender, TabControlEventArgs e)
        {
            if (e.TabPageIndex == 0)
            {
                SetAddSubjectTabPage();
            }
            else if (e.TabPageIndex == 1)
            {
                SetAddGradeLevelTabPage();
            }
            else if (e.TabPageIndex == 2)
            {
                SetAddClassroomTabPage();
            }
        }

        /* Add-Subject tab pages logic handling START */
        // This method handle gradelevel combo box event, which its selected index changed
        private void selectedGradeLvlComBx_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox? cmbBx = sender as ComboBox;
            if (cmbBx != null)
            {
                int gradelevel = int.Parse(cmbBx.SelectedItem.ToString());
                GetSubjects(gradelevel);
            }
        }

        //
        private void SetAddSubjectTabPage()
        {
            if (AddtabControl.SelectedIndex != 0) { AddtabControl.SelectedIndex = 0; }
            availableSubjectDGRV.Rows.Clear();

            var gradelevels = admin.GetGradeLevels();
            if (gradelevels != null && gradelevels.Count > 0)
            {
                selectedGradeLvlComBx.Items.Clear();
                foreach (var gradelevel in gradelevels)
                {
                    selectedGradeLvlComBx.Items.Add(gradelevel.GradeLevel);
                }
            }
        }

        //
        private void GetSubjects(int gradelevel)
        {
            List<ClassSubject>? classSubjects = admin.GetSubjects(gradelevel);
            if (classSubjects != null)
            {
                availableSubjectDGRV.Rows.Clear();
                foreach (ClassSubject classSubject in classSubjects)
                {
                    availableSubjectDGRV.Rows.Add(classSubject.SubjectName, classSubject.GradeLevel);
                }
            }
        }

        //
        private void addSubjectBtn_Click(object sender, EventArgs e)
        {
            int GradeLevel = selectedGradeLvlComBx.SelectedIndex > -1 ? int.Parse(selectedGradeLvlComBx.SelectedItem.ToString()) : 0;
            string SubjectName = addSubjectNameTxtBx.Text.ToString();
            string SubjectDescription = addSubjectDesTxtBx.Text;

            if (GradeLevel != 0 && SubjectName != String.Empty && SubjectDescription != String.Empty)
            {
                int rows = availableSubjectDGRV.RowCount;
                for (int i = 0; i < rows; i++)
                {
                    string sName = availableSubjectDGRV.Rows[i].Cells["subjectName"].Value.ToString();
                    if (string.Equals(SubjectName.ToLower(), sName.ToLower()))
                    {
                        addSubjecterrMsgLbl.Text = ConstantLiterals.ADD_DUPLICATION_WARNING;
                        return;
                    }
                }

                if (admin.AddSubject(GradeLevel, SubjectName, SubjectDescription))
                {
                    addSubjecterrMsgLbl.Text = ConstantLiterals.ADD_SUCCESS_MESSAGE;
                    addSubjectNameTxtBx.Clear();
                    addSubjectDesTxtBx.Clear();
                    GetSubjects(GradeLevel);
                }
                else { addSubjecterrMsgLbl.Text = "Try again!"; }
            }
            else { addSubjecterrMsgLbl.Text = ConstantLiterals.FORM_INPUT_WARNING_MESSAGE; }
        }
        /* Add-Subject tab pages logic handling END */

        /* Add-Classroom tab page logic handling START */
        public void SetAddClassroomTabPage()
        {
            addClassDGRV.DataSource = null;
            var gradelevels = admin.GetGradeLevels();

            if (gradelevels != null && gradelevels.Count > 0)
            {
                gradeLvlCmbBx.Items.Clear();
                foreach (var gradelevel in gradelevels)
                {
                    gradeLvlCmbBx.Items.Add(gradelevel.GradeLevel);
                }
            }
        }

        //
        private void gradeLvlCmbBx_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox? cmbBox = sender as ComboBox;
            if (cmbBox != null)
            {
                int gradelevel = int.Parse(cmbBox.SelectedItem.ToString());
                InitClassroomDGRV(gradelevel);
            }
        }

        //
        private void InitClassroomDGRV(int gradelevel)
        {
            addClassDGRV.DataSource = null;
            List<Classroom> classrooms = admin.GetSpecificGradeClassrooms(gradelevel);
            if (classrooms.Count > 0) { addClassDGRV.DataSource = classrooms; }
        }

        //
        private void AddClassroomBtn_Click(object sender, EventArgs e)
        {
            int gradelevel = gradeLvlCmbBx.SelectedIndex > -1 ? int.Parse(gradeLvlCmbBx.SelectedItem.ToString()) : 0;

            if (addClassroomSecNTxtBx.Text != String.Empty && gradelevel != 0)
            {
                char sec = addClassroomSecNTxtBx.Text[0];
                if (sec / 1 >= 65 && sec / 1 <= 90)
                {
                    int Rows = addClassDGRV.Rows.Count;
                    if (Rows > 0)
                    {
                        for (int i = 0; i < Rows; i++)
                        {
                            if (addClassDGRV.Rows[i].Cells["SectionName"].Value.ToString()[0] == sec)
                            {
                                addClasserrMsgLbl.Text = ConstantLiterals.ADD_DUPLICATION_WARNING;
                                return;
                            }
                        }
                    }
                    if (admin.AddClassroom(gradelevel, sec))
                    {
                        addClasserrMsgLbl.Text = ConstantLiterals.ADD_SUCCESS_MESSAGE;
                        InitClassroomDGRV(gradelevel);
                    }
                }
            }
        }
        /* Add-Classroom tab page logic handling END */
        /* Add-panel tab pages logic handling END */

        /* Assign-panel tab pages logic handling START */
        private void SetAssignPanelAssignTeacherPanel()
        {
            _ = assignPanelTabctrl.SelectedIndex != 0 ? assignPanelTabctrl.SelectedIndex = 0 : 0;
            assignTeacherClassroomCmbBx.Items.Clear();
            RefershDashboardView();
            assignTeacherDGRV.Rows.Clear();

            if (userObjectLists != null)
            {
                int flag = 0;
                foreach (var item in userObjectLists)
                {
                    if (item.Role == ConstantLiterals.TEACHER)
                    {
                        string FullName = $"{item.FirstName} {item.MiddleName} {item.LastName}";
                        assignTeacherDGRV.Rows.Add(item.ID, FullName);
                        flag = 1;
                    }
                    else
                    {
                        if (flag == 1) { break; }
                    }
                }
            }

            SetClassroomCmbBx(ref assignTeacherClassroomCmbBx);
        }

        //
        private void assignTeacherBtn_Click(object sender, EventArgs e)
        {
            string? subject = assignTeacherSubjectCmbBx.SelectedItem != null ? assignTeacherSubjectCmbBx.SelectedItem.ToString() : string.Empty;
            string? classroom = assignTeacherClassroomCmbBx.SelectedItem != null ? assignTeacherClassroomCmbBx.SelectedItem.ToString() : string.Empty;

            if (subject != string.Empty && classroom != string.Empty)
            {
                Guid teacherID = assignTeacherDGRV.SelectedRows.Count > 0 ? Guid.Parse(assignTeacherDGRV.SelectedRows[0].Cells[0].Value.ToString()) : Guid.Empty;
                if (teacherID != Guid.Empty)
                {
                    int status = admin.AssignClassroomAndSubjectForTeacher(teacherID, classroom, subject);
                    if (status == 0)
                    {
                        teacherAssignerrMsgLbl.ForeColor = Color.Green;
                        teacherAssignerrMsgLbl.Text = ConstantLiterals.ASSIGNED;
                    }
                    else if (status == -1)
                    {
                        teacherAssignerrMsgLbl.ForeColor = Color.IndianRed;
                        teacherAssignerrMsgLbl.Text = ConstantLiterals.NOT_ASSIGNED;
                    }
                    else if (status == 1)
                    {
                        teacherAssignerrMsgLbl.ForeColor = Color.IndianRed;
                        teacherAssignerrMsgLbl.Text = ConstantLiterals.ASSIGN_DUPLICATION_WARNING;
                    }
                }
                else
                {
                    teacherAssignerrMsgLbl.ForeColor = Color.IndianRed;
                    teacherAssignerrMsgLbl.Text = "Teacher Must Be Selected!";
                }
            }
            else
            {
                teacherAssignerrMsgLbl.Text = ConstantLiterals.FORM_INPUT_WARNING_MESSAGE;
            }
        }

        //
        private void assignStudentBtn_Click(object sender, EventArgs e)
        {
            string classroom = assignStudentClassroomCmbBx.SelectedIndex > -1 ? assignStudentClassroomCmbBx.SelectedItem.ToString() : string.Empty;
            Guid studentID = assignStudentDGRV.SelectedRows.Count > 0 ? Guid.Parse(assignStudentDGRV.SelectedRows[0].Cells[0].Value.ToString()) : Guid.Empty;

            if (classroom != string.Empty && studentID != Guid.Empty)
            {
                if (admin.AssignClasrromForStudent(studentID, classroom))
                {
                    assignStudentErrMsgLbl.ForeColor = Color.Green;
                    assignStudentErrMsgLbl.Text = ConstantLiterals.ASSIGNED;
                    SetAssignPanelAssignStudent();
                }
                else
                {
                    assignStudentErrMsgLbl.ForeColor = Color.IndianRed;
                    assignStudentErrMsgLbl.Text = ConstantLiterals.NOT_ASSIGNED;
                }
            }
        }

        //
        private void SetAssignPanelAssignStudent()
        {
            assignStudentClassroomCmbBx.Items.Clear();
            assignStudentDGRV.Rows.Clear();
            RefershDashboardView();

            if (userObjectLists != null)
            {
                int flag = 0;
                foreach (var studentUser in userObjectLists)
                {
                    if (studentUser.Role == ConstantLiterals.STUDENT)
                    {
                        string fullName = $"{studentUser.FirstName} {studentUser.MiddleName} {studentUser.LastName}";
                        assignStudentDGRV.Rows.Add(studentUser.ID, fullName);
                        flag = 1;
                    }
                    else
                    {
                        if (flag == 1) { break; }
                    }
                }
            }

            SetClassroomCmbBx(ref assignStudentClassroomCmbBx);
        }

        //
        private void SetClassroomCmbBx(ref ComboBox cmbBx)
        {
            if (classroomsLists != null)
            {
                foreach (var classrooms in classroomsLists)
                {
                    string classroom = $"{classrooms.GradeLevel}{classrooms.SectionName}";
                    cmbBx.Items.Add(classroom);
                }
            }
        }

        //
        private void assignPanelTabctrl_Selected(object sender, TabControlEventArgs e)
        {
            if (e.TabPageIndex == 0)
            {
                SetAssignPanelAssignTeacherPanel();
            }
            else if (e.TabPageIndex == 1)
            {
                SetAssignPanelAssignStudent();
            }
            else if (e.TabPageIndex == 2)
            {
                SetAssignPanelAssignBabysitter();
            }
        }

        //
        private void assignBabysitterBtn_Click(object sender, EventArgs e)
        {
            string classroom = assignBabysitterClassCmbBx.SelectedIndex > -1 ? assignBabysitterClassCmbBx.SelectedItem.ToString() : string.Empty;

            if (classroom != string.Empty)
            {
                Guid employeeID = assignBabysitterDGRV.SelectedRows.Count > 0 ? Guid.Parse(assignBabysitterDGRV.SelectedRows[0].Cells[0].Value.ToString()) : Guid.Empty;
                if (employeeID != Guid.Empty)
                {
                    int status = admin.AssignClassroomForBabysitter(employeeID, classroom);
                    MessageBox.Show(status.ToString());
                    if (status == 0)
                    {
                        assignBabysitterErrMsgLbl.Text = ConstantLiterals.ASSIGNED;
                    }
                    else if (status == 1)
                    {
                        assignBabysitterErrMsgLbl.Text = ConstantLiterals.ASSIGN_DUPLICATION_WARNING;
                    }
                    else if (status == 2)
                    {
                        assignBabysitterErrMsgLbl.Text = ConstantLiterals.NOT_ASSIGNED;
                    }
                }
            }
            else
            {
                assignBabysitterErrMsgLbl.Text = ConstantLiterals.FORM_INPUT_WARNING_MESSAGE;
            }
        }

        //
        private void SetAssignPanelAssignBabysitter()
        {
            assignBabysitterClassCmbBx.Items.Clear();
            assignBabysitterDGRV.Rows.Clear();
            RefershDashboardView();

            if (userObjectLists != null)
            {
                int flag = 0;
                foreach (var babysitter in userObjectLists)
                {
                    if (babysitter.Role == ConstantLiterals.BABYSITTER)
                    {
                        string fullName = $"{babysitter.FirstName} {babysitter.MiddleName} {babysitter.LastName}";
                        assignBabysitterDGRV.Rows.Add(babysitter.ID, fullName);
                        flag = 1;
                    }
                    else
                    {
                        if (flag == 1) { break; }
                    }
                }
            }

            SetClassroomCmbBx(ref assignBabysitterClassCmbBx);
        }

        //
        private void assignTeacherClassroomCmbBx_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox? cmbBx = sender as ComboBox;
            assignTeacherSubjectCmbBx.Items.Clear();

            if (cmbBx != null)
            {
                string tempStr = cmbBx.SelectedItem.ToString();
                int gradeLvl = 0;
                if (tempStr != null) { gradeLvl = int.Parse(((char)tempStr[0]).ToString()); }
                List<ClassSubject>? Classsubjects = admin.GetSubjects(gradeLvl);

                if (Classsubjects != null)
                {
                    foreach (ClassSubject subject in Classsubjects)
                    {
                        assignTeacherSubjectCmbBx.Items.Add(subject.SubjectName);
                    }
                }
            }
        }
        /* Assign-panel tab pages logic handling START */

        /* Announcement-panel setting up START */
        private void announcementLbl_Click(object sender, EventArgs e)
        {
            if (!AdminAnnouncementPl.Visible)
            {
                if (addPanel.Visible)
                {
                    addPanel.Visible = false;
                    AddPanelElementsContentClear();
                }
                else if (dashboardViewPanel.Visible)
                {
                    dashboardViewPanel.Visible = false;
                    DashboardPanelElementsClear();
                }
                else if (assignPanel.Visible)
                {
                    assignPanel.Visible = false;
                    AssignPanelElementsContentClear();
                }
                else if (registerPanel.Visible)
                {
                    registerPanel.Visible = false;
                    RegisterPanelElemnetsContentClear();
                }

                SetActivePanelFlag(); // Clear other panels active panel indicator
                announceActiveFlagTxtBx.Visible = true; // Set dashboard panel active panel indicator to visible
                SetAnnouncementPanel();
            }
        }

        //
        private void SetAnnouncementPanel()
        {
            var announcements = admin.GetAnnouncements();
            AnnouncementflowLayoutPanel.Controls.Clear();

            if (announcements != null)
            {
                foreach (var announce in announcements)
                {
                    AnnouncementflowLayoutPanel.Controls.Add(new SharedBehaviour().SetupAnnouncementPanel(announce));
                }
            }

            if (!AdminAnnouncementPl.Visible) AdminAnnouncementPl.Visible = true;
        }

        //
        private void ClearAddAnnouncementTabPageControlsData()
        {
            PostDateTimePicker.Value = DateTime.Now;
            AnnouncementSubjectTxtBx.Clear();
            AnnouncementMsgTxtBx.Clear();
        }

        //
        private void AnnouncementPanelControlsContentClear()
        {
            AnnouncementflowLayoutPanel.Controls.Clear();
            if (AnnouncementTabCtrl.SelectedIndex != 0) { AnnouncementTabCtrl.SelectedIndex = 0; }
            ClearAddAnnouncementTabPageControlsData();
        }

        //
        private void PostAnnounceBtn_Click(object sender, EventArgs e)
        {
            string subject = AnnouncementSubjectTxtBx.Text;
            string date = PostDateTimePicker.Value.ToString();
            string msg = AnnouncementMsgTxtBx.Text;

            if (subject != string.Empty && date != string.Empty && msg != string.Empty)
            {
                if (admin.SetAnnouncements(new Announcement { Message = msg, PostDate = date, Subject = subject }))
                {
                    MessageBox.Show(ConstantLiterals.ADD_SUCCESS_MESSAGE, ConstantLiterals.MESSAGE_BOX_SUCCESS_TITTLE, MessageBoxButtons.OK);
                    ClearAddAnnouncementTabPageControlsData();
                    SetAnnouncementPanel();
                }
            }
        }

        /* Announcement-panel setting up END */
    }
}
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolIS
{
    internal static class ConstantLiterals
    {
        public const string CLOSE_LITERAL = "Close";
        public const string LOGOUT_LITERAL = "Logout";

        public const string FORM_INPUT_WARNING_MESSAGE = "All Inputs Are Required!";
        public const string ADD_SUCCESS_MESSAGE = "Successfully Added!";
        public const string ADD_DUPLICATION_WARNING = "Was Already Added!";
        public const string ASSIGN_DUPLICATION_WARNING = "Was Already Assigned!";
        public const string INVALID_DATA_WARNING = "Invalid Values!";
        public const string ASSIGNED = "Assigned!";
        public const string NOT_ASSIGNED = "Not Assigned!";
        public const string BABYSITTER = "Babysitter";

        public const string COOKIE_FILE_NAME = "Cookie";
        public const string SUCCESSFUL_REGISTRATION = "Successfully Registered!";
        public const string UNSUCCESSFUL_REGISTRATION = "Registeration Unsuccessful!";

        public const string ADMIN = "Admin";
        public const string TEACHER = "Teacher";
        public const string STUDENT = "Student";
        public const string PARENT = "Parent";

        public const string AUTOLOGIN_FAILED = "Auto login failed!";
        public const string INVALID_USERNAME_OR_PASSWORD = "Invalid Username Or Password!";
        public const string INCORRECT_OLD_PASSWORD = "Old Password is Incorrect!";
        public const string INCORRECT_RETYPED_PASSWORD = "Retyped Password is Incorrect!";
        public const string PASSWORD_CHANGED = "Password Changed Successfully!";
        public const string PASSWORD_NOT_CHANGED = "Password Not Changed!";
        public const string INVALID_PASSWORD_LENGTH = "Password length must be 6!";

        public const string STUDENT_MARK_SAVE_COLUMN_NAME = "save";
        public const string STUDENT_MARK_UPDATE_LABEL_TAG = "Update";
        public const string STUDENT_MARK_INSERT_LABEL_TAG = "Insert";
        public const string STUDENT_MARK_SAVE_COLUMN_SAVE_CELL = "SAVE";

        public const string DATABASE_CONNECTION_ERROR_TITTLE = "CONNECTION ERROR";
        public const string MESSAGE_BOX_ERROR_TITTLE = "Error";
        public const string MESSAGE_BOX_SUCCESS_TITTLE = "Success";

        public const string NO_ACTIVITY_FOUND = "No Activity Found For Today!";
        public const string ENTROPY_VALUE = "Test123";

        public const decimal ASSESMENT_MAX_VALUE = 1M;
        public const decimal PROJECT_MAX_VALUE = 20M;
        public const decimal MIDEXAM_MAX_VALUE = 25M;
        public const decimal FINALEXAM_MAX_VALUE = 50M;
    }
}
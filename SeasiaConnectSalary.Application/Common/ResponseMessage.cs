using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeasiaConnectSalary.Application.Common
{
    public static class ResponseMessage
    {

        #region ForApiValidationMessage
        public static readonly string ErrorMessageForPswdNotMatch = "Password and confirm password is not match.";
        #endregion

        #region ForApiResponseMessage
        public static readonly string SuccessMessageForUserCreated = "Sign up successful!";
        public static readonly string ErrorMessageForEmailEmpty = "Please provide Email.";
        public static readonly string ErrorMessageForDuplicateSignUpEmail = "Provided email is already registered.";
        public static readonly string ErrorMessageForInvalidEmailFormat = "Invalid email format.";
        public static readonly string ErrorMessageForIncorrectEmailAndMobileNumber = "Username or Password doesn't match!";
        public static readonly string ErrorMessageForIncorrectPswd = "Email or Password doesn't match!";
        public static readonly string SuccessMessageForLogin = "Sign in successful!";
        public static readonly string SuccessMessageForLoadAssignment = "Record inserted successfully.";

        #endregion
    }
}

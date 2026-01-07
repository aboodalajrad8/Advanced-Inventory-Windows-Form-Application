using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advanced_InventoryApp.Models
{

    // Exceprion Happend when user register with some errors 
    public class RegisterException : Exception
    {
        public RegisterException() {}
        public RegisterException(string message) : base(message) { }
        public RegisterException(string message , Exception innerException) : base(message, innerException) {}
    }

    // Exception happend when user login failed 
    public class LoginException : Exception
    {
        public LoginException() { }
        public LoginException(string message) : base(message) { }
        public LoginException(string message, Exception innerException) : base(message, innerException) { }
    }

    // If Email Already Exsist 
    public class EmailAlreadyExistsException : Exception
    {
        public EmailAlreadyExistsException() { }
        public EmailAlreadyExistsException(string message) : base(message) { }
        public EmailAlreadyExistsException(string message, Exception innerException) : base(message, innerException) { }
    }
    // If email not found 
    public class EmailNotFoundException : Exception
    {
        public EmailNotFoundException() { }
        public EmailNotFoundException(string message) : base(message) { }
        public EmailNotFoundException(string message, Exception innerException) : base(message, innerException) { }
    }
    // Exception Maybe I don't use ! 
    public class DataNotValidException : Exception
    {
        public DataNotValidException() { }
        public DataNotValidException(string message) : base(message) { }
        public DataNotValidException(string message, Exception innerException) : base(message, innerException) { }
    }

    public class PasswordHasNoUpperCase : Exception
    {
        public PasswordHasNoUpperCase() { }
        public PasswordHasNoUpperCase(string message) : base(message) { }
        public PasswordHasNoUpperCase(string message, Exception InnerException) : base(message, InnerException) { }
    }

    public class PasswordHasNoSpecialCharacter : Exception
    {
        public PasswordHasNoSpecialCharacter() { }
        public PasswordHasNoSpecialCharacter(string message) : base(message) { }
        public PasswordHasNoSpecialCharacter(string message, Exception InnerException) { }
    }

    public class CategoryAlreadyExists : Exception 
    { 
        public CategoryAlreadyExists() { }
        public CategoryAlreadyExists(string message) : base(message) { }
        public CategoryAlreadyExists(string message , Exception innerException) { }

        public class CategoryNotFoundException : Exception
        {
            public CategoryNotFoundException()
            {
                
            }
            public CategoryNotFoundException(string message ): base(message) 
            {
                
            }
            public CategoryNotFoundException(string message, Exception innerException)
            {

            }
            
        }
    }
}

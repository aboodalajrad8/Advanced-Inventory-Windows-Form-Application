using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advanced_InventoryApp.Models
{
    public static class Validator
    {
        // Extension method to validate email format
        public static bool IsValidEmail(this string email)
        {
            // Use System.Net.Mail.MailAddress to validate email format
            // return true if valid, false otherwise
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        // Extension method to validate password strength
        public static bool IsStrongPassword(this string password)
        {
            // Check If password length is at least 8 characters
            if (string.IsNullOrEmpty(password) || password.Length < 8)
                return false;
            // Check for at least one uppercase letter, one lowercase letter, one digit, and one special character
            bool hasUpper = false, hasLower = false, hasDigit = false, hasSpecial = false;
            foreach (char c in password)
            {
                if (char.IsUpper(c)) hasUpper = true;
                else if (char.IsLower(c)) hasLower = true;
                else if (char.IsDigit(c)) hasDigit = true;
                else if (!char.IsLetterOrDigit(c)) hasSpecial = true;
            }
            // Return true only if all conditions are met
            // true + true  = true
            // true + false = false
            return hasUpper && hasLower && hasDigit && hasSpecial;
        }

        public static bool IsValidName(this string name)
        {
            // Check if name is not null or empty and contains only letters and spaces
            // Maybe this method can be improved later to support more complex names with hyphens or apostrophes
            // I think this is enough for now
            // also I think the method is not important for the project requirements
            if (string.IsNullOrEmpty(name))
                return false;
            foreach (char c in name)
            {
                // check if char is not a letter and not a whitespace
                if (!char.IsLetter(c) && !char.IsWhiteSpace(c))
                    return false;
            }
            return true;
        }
        
    }
}

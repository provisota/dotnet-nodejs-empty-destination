using System;
using System.Text.RegularExpressions;

namespace Helpers
{
    public static class ValidationHelper
    {
        private static readonly Regex EmailRegex = new Regex(
            "^[_a-zA-Z0-9-\\.+]+@[_a-zA-Z0-9-]+\\.([a-zA-Z]{2,})$",
            RegexOptions.Compiled | RegexOptions.IgnoreCase
        );

        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return false;
            }

            return EmailRegex.IsMatch(email);
        }
    }
}

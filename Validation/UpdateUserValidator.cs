namespace Validation
{
    public class UpdateUserValidator
    {
        public List<string> Validate(UpdateUserDto userDto)
        {
            var errors = new List<string>();

            if (userDto == null)
            {
                errors.Add("User data is required.");
                return errors;
            }

            if (string.IsNullOrWhiteSpace(userDto.Name))
            {
                errors.Add("Name must not be empty.");
            }
            else if (userDto.Name.Length > 100)
            {
                errors.Add("Name must not exceed 100 characters.");
            }

            if (string.IsNullOrWhiteSpace(userDto.Email))
            {
                errors.Add("Email must not be empty.");
            }
            else if (!IsValidEmail(userDto.Email))
            {
                errors.Add("Email format is invalid.");
            }

            return errors;
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var emailAddress = new System.Net.Mail.MailAddress(email);
                return emailAddress.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }

    public class UpdateUserDto
    {
        public string Name { get; set; }
        public string Email { get; set; }
    }
}

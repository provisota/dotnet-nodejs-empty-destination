using System;

namespace Exceptions
{
    /// <summary>
    /// Custom exception to handle scenarios where an email already exists in the system.
    /// </summary>
    public class EmailAlreadyExistsException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the EmailAlreadyExistsException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        public EmailAlreadyExistsException(string message) : base(message)
        {
        }
    }
}

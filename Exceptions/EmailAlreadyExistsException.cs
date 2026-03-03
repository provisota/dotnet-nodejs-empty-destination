using System;

namespace Exceptions
{
    /// <summary>
    /// Custom exception to handle duplicate email errors.
    /// </summary>
    public class EmailAlreadyExistsException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EmailAlreadyExistsException"/> class with a custom error message.
        /// </summary>
        /// <param name="message">The custom error message describing the exception.</param>
        public EmailAlreadyExistsException(string message) : base(message)
        {
        }
    }
}

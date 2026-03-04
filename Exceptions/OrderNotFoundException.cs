using System;

namespace Exceptions
{
    /// <summary>
    /// Custom exception to handle scenarios where an order does not exist in the system.
    /// </summary>
    public class OrderNotFoundException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="OrderNotFoundException"/> class with a default error message.
        /// </summary>
        public OrderNotFoundException() : base("The specified order was not found.") {}

        /// <summary>
        /// Initializes a new instance of the <see cref="OrderNotFoundException"/> class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        public OrderNotFoundException(string message) : base(message) {}

        /// <summary>
        /// Initializes a new instance of the <see cref="OrderNotFoundException"/> class with a specified error message and a reference to the inner exception.
        /// </summary>
        /// <param name="message">The message that explains the reason for the exception.</param>
        /// <param name="innerException">The exception that is the cause of the current exception.</param>
        public OrderNotFoundException(string message, Exception innerException) : base(message, innerException) {}
    }
}

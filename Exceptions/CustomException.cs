using System;

namespace Exceptions
{
    public class CustomException : Exception
    {
        // Default constructor
        public CustomException() : base()
        {
        }

        // Constructor to accept custom error message
        public CustomException(string message) : base(message)
        {
        }

        // Constructor to accept custom error message and inner exception
        public CustomException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}

using System;

namespace Exceptions
{
    // Custom exception for user not found scenario
    public class UserNotFoundException : Exception
    {
        public UserNotFoundException() : base("The specified user was not found.") {}
        public UserNotFoundException(string message) : base(message) {}
        public UserNotFoundException(string message, Exception inner) : base(message, inner) {}
    }

    // Custom exception for email conflict scenario
    public class EmailConflictException : Exception
    {
        public EmailConflictException() : base("There is a conflict with the specified email.") {}
        public EmailConflictException(string message) : base(message) {}
        public EmailConflictException(string message, Exception inner) : base(message, inner) {}
    }
}

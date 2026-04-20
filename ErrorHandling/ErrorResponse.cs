using System;

namespace ErrorHandling
{
    /// <summary>
    /// Represents a standardized error response within the application.
    /// </summary>
    public class ErrorResponse
    {
        /// <summary>
        /// Gets or sets the error message.
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// Gets or sets the HTTP status code.
        /// </summary>
        public int StatusCode { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="ErrorResponse"/> class.
        /// </summary>
        /// <param name="message">The error message.</param>
        /// <param name="statusCode">The HTTP status code.</param>
        public ErrorResponse(string message, int statusCode)
        {
            Message = message;
            StatusCode = statusCode;
        }

        /// <summary>
        /// Returns a string representation of the error response.
        /// </summary>
        /// <returns>A string describing the error response.</returns>
        public override string ToString()
        {
            return $"Error: {Message}, Status Code: {StatusCode}";
        }
    }
}

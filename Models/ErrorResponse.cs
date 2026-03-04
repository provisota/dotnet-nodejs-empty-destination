namespace Models
{
    /// <summary>
    /// Represents a standardized error response for the API.
    /// </summary>
    public class ErrorResponse
    {
        /// <summary>
        /// Gets or sets the HTTP status code of the error.
        /// </summary>
        public int StatusCode { get; set; }

        /// <summary>
        /// Gets or sets the error message providing details about the error.
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="ErrorResponse"/> class.
        /// </summary>
        /// <param name="statusCode">The HTTP status code.</param>
        /// <param name="message">The error message.</param>
        public ErrorResponse(int statusCode, string message)
        {
            StatusCode = statusCode;
            Message = message;
        }

        /// <summary>
        /// Provides a string representation of the error response.
        /// </summary>
        /// <returns>A string representation of the error response.</returns>
        public override string ToString()
        {
            return $"ErrorResponse: {{ StatusCode: {StatusCode}, Message: \"{Message}\" }}";
        }
    }
}

namespace Models
{
    /// <summary>
    /// A standardized error response model.
    /// </summary>
    public class ErrorResponse
    {
        /// <summary>
        /// Status code indicating the result of the operation.
        /// </summary>
        public int StatusCode { get; set; }

        /// <summary>
        /// Error message providing details about the error.
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="ErrorResponse"/> class.
        /// </summary>
        /// <param name="statusCode">The status code.</param>
        /// <param name="message">The error message.</param>
        public ErrorResponse(int statusCode, string message)
        {
            StatusCode = statusCode;
            Message = message;
        }
    }
}

namespace Models.Responses
{
    /// <summary>
    /// Represents a standardized error response with an error code and message.
    /// </summary>
    public class ErrorResponse
    {
        /// <summary>
        /// Gets or sets the error code representing the type of error.
        /// </summary>
        public string ErrorCode { get; set; }

        /// <summary>
        /// Gets or sets the error message providing details about the error.
        /// </summary>
        public string ErrorMessage { get; set; }
    }
}

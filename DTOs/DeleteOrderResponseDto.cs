namespace Project.DTOs
{
    public class DeleteOrderResponseDto
    {
        /// <summary>
        /// Gets or sets the message indicating success or error details.
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// Gets or sets the HTTP status code of the response.
        /// </summary>
        public int StatusCode { get; set; }
    }
}

namespace DTOs
{
    public class DeleteOrderResponseDto
    {
        /// <summary>
        /// A message detailing the result of the delete action.
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// The status code representing the result of the operation.
        /// </summary>
        public int StatusCode { get; set; }

        public DeleteOrderResponseDto(string message, int statusCode)
        {
            Message = message;
            StatusCode = statusCode;
        }
    }
}

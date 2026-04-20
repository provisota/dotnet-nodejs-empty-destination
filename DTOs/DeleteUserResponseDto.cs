namespace DTOs
{
    /// <summary>
    /// Represents the response returned by the Delete User endpoint.
    /// </summary>
    public class DeleteUserResponseDto
    {
        /// <summary>
        /// Indicates whether the user was successfully deleted.
        /// </summary>
        public bool Ok { get; set; }

        /// <summary>
        /// Serializes the response into the format {"ok":true}.
        /// </summary>
        public string SerializeResponse()
        {
            return $"{{\"ok\":{Ok.ToString().ToLower()}}}";
        }
    }
}

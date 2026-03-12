namespace DTOs
{
    public class UserDTO
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        // Add additional fields as needed for data transfer

        // Parameterless constructor
        public UserDTO() {}

        // Parameterized constructor
        public UserDTO(int id, string username, string email, string firstName, string lastName)
        {
            Id = id;
            Username = username;
            Email = email;
            FirstName = firstName;
            LastName = lastName;
        }
    }
}

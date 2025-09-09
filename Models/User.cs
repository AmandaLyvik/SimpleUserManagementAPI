namespace UserManagementAPI.Models
{
    public class User
    {
        public int Id { get; set; } // Unique identifier
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
    }
}

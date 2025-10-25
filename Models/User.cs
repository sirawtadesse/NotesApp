namespace NotesApp.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty; // Initialize to prevent null warning
        public string Password { get; set; } = string.Empty; // Initialize to prevent null warning
    }
}
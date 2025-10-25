namespace NotesApp.Models
{
    public class Note
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;   // Initialize
        public string Content { get; set; } = string.Empty; // Initialize
        public DateTime CreatedAt { get; set; }
        public int UserId { get; set; }
    }
}
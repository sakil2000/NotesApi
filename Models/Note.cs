using System.ComponentModel.DataAnnotations;

namespace NotesApi.Models
{
    public class Note
    {
        [Key]
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Content { get; set; }
        public DateTime createdAt { get; set; }
        public bool IsDeleted { get; set; } = false;
    }
}

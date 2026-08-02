using System.ComponentModel.DataAnnotations;

namespace NotesApi.DTOs.NotesDTOs
{
    public class NotesDTO
    {
        public int Id;        
        public string? Title { get; set; }
        
        public string? Content { get; set; }
        public DateTime createdAt { get; set; }
    }
}

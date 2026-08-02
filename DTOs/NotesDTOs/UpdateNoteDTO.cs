using System.ComponentModel.DataAnnotations;

namespace NotesApi.DTOs.NotesDTOs
{
    public class UpdateNoteDTO
    {
        [Required]
        [StringLength(500)]
        public string? Title { get; set; } 
        [Required]
        public string? Content { get; set; }
    }
}

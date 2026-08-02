using System.ComponentModel.DataAnnotations;

namespace NotesApi.DTOs.NotesDTOs
{
    public class PatchNoteDTO
    {
        
        [StringLength(500)]
        public string? Title { get; set; }
        
        public string? Content { get; set; }
    }
}

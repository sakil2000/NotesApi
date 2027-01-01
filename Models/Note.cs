using System.ComponentModel.DataAnnotations;

namespace NotesApi.Models
{
    public class Note:BaseAuditEntity
    {
       
        public string? Title { get; set; }
        public string? Content { get; set; }
  
    }
}

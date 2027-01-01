using System.ComponentModel.DataAnnotations;

namespace NotesApi.Models
{
    public abstract class BaseEntity
    {
        [Key]
        public int Id { get; set; }
        
        public bool IsDeleted { get; set; } =false;
    }

}

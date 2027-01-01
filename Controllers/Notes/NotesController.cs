using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NotesApi.Data;
using NotesApi.DTOs.NotesDTOs;
using NotesApi.Models;

namespace NotesApi.Controllers.Notes
{
    [Authorize]
    [ApiController]
    [Route("api/notes")]
    public class NotesController : ControllerBase
    {
        private readonly AppDbContext dbcontext;

        public NotesController(AppDbContext DbContext)
        {
             dbcontext = DbContext;
        }

        //GET /api/notes 
        [HttpGet]        
        public IActionResult GetAll()
        {
            var notesDTO = dbcontext.Notes.Where(n => !n.IsDeleted)
                .Select(n => new NotesDTO
                {
                    Id = n.Id,
                    Title = n.Title,
                    createdAt = n.CreatedAt
                })
                .ToList();            
            return Ok(notesDTO);
        }

        //GET /api/notes/5
        [HttpGet("{id}")]        
        public IActionResult GetNoteById(int id)
        {
            var note = dbcontext.Notes.FirstOrDefault(n => n.Id == id && !n.IsDeleted);
            if(note == null)
            {
                return NotFound("No notes found on that Id");
            }

            var noteDTO = new NotesDTO
            {
                Id = note.Id,
                Title = note.Title,
                Content = note.Content,
                createdAt = note.CreatedAt
                
            };

            return Ok(noteDTO);
        }

        //POST /api/notes
        [HttpPost]
        public IActionResult CreateNote(CreateNoteDTO noteDto)
        {
            var note = new Note
            {
                CreatedAt = DateTime.UtcNow,
                Title = noteDto.Title,
                Content = noteDto.Content,
                IsDeleted = false

            };
           
            dbcontext.Notes.Add(note);
            dbcontext.SaveChanges();
            var result = new NotesDTO
            {
                Id = note.Id,
                Title = note.Title,
                Content = note.Content,
                createdAt = note.CreatedAt

            };
            return CreatedAtAction(nameof(GetNoteById), new {id = note.Id},result);
        }

        //PUT /api/notes/1
        [HttpPut("{id}")]
        public IActionResult UpdateNote(int id,UpdateNoteDTO noteDTO)
        {
            
            var existingnote = dbcontext.Notes.FirstOrDefault(n => n.Id == id && !n.IsDeleted);
            if (existingnote == null)
                return NotFound();
            
            
             existingnote.Title = noteDTO.Title;
             existingnote.Content = noteDTO.Content;
            
            dbcontext.SaveChanges();
            return NoContent();
        }

        //Patch api/notes/1
        [HttpPatch("{id}")]
        public IActionResult UpdateNotePatch(int id,JsonPatchDocument< PatchNoteDTO> patch)
        {
            if (patch == null)
                return BadRequest();

            var note = dbcontext.Notes
                .FirstOrDefault(n => n.Id == id && !n.IsDeleted);

            if (note == null)
                return NotFound();

            // Entity -> DTO
            var dto = new PatchNoteDTO
            {
                Title = note.Title,
                Content = note.Content
            };

            // Apply Patch
            patch.ApplyTo(dto, ModelState);

            // Validate
            if (!TryValidateModel(dto))
                return ValidationProblem(ModelState);

            // DTO -> Entity
            note.Title = dto.Title;
            note.Content = dto.Content;

            dbcontext.SaveChanges();

            return NoContent();
        }

        //DELETE /api/notes/5
        [HttpDelete("{id}")]
        public IActionResult DeleteNote(int id)
        {
            var note = dbcontext.Notes.FirstOrDefault( n => n.Id == id && !n.IsDeleted);
            if (note == null)
                return NotFound();

            note.IsDeleted = true;
            dbcontext.SaveChanges();
            return NoContent();
        }
        //[HttpDelete("{id}")]
        //public IActionResult DeleteNote(int id)
        //{
        //    var note = dbcontext.Notes.Find(id);
        //    if (note == null)
        //        return NotFound();

        //    dbcontext.Notes.Remove(note);
        //    dbcontext.SaveChanges();
        //    return NoContent();
        //}

    }
}

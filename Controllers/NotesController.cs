using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NotesApi.Data;
using NotesApi.Models;

namespace NotesApi.Controllers
{
    [ApiController]
    [Route("api/Notes")]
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
            var notes = dbcontext.Notes.Where(n => !n.IsDeleted).ToList();            
            return Ok(notes);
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

            return Ok(note);
        }

        //POST /api/notes
        [HttpPost]
        public IActionResult CreateNote(Note note)
        {
            dbcontext.Notes.Add(note);
            dbcontext.SaveChanges();
            return CreatedAtAction(nameof(GetNoteById), new {id = note.Id},note);
        }

        //PUT /api/notes/1
        [HttpPut("{id}")]
        public IActionResult UpdateNote(int id,Note note)
        {
            if (id != note.Id)
                return BadRequest(); 

            
            var existingnote = dbcontext.Notes.FirstOrDefault(n => n.Id == id && !n.IsDeleted);
            if (existingnote == null)
                return NotFound();

            existingnote.Title = note.Title;
            existingnote.Content = note.Content;
            
            dbcontext.SaveChanges();
            return NoContent();
        }

        //Patch api/notes/1
        [HttpPatch("{id}")]
        public IActionResult UpdateNotePatch(int id,JsonPatchDocument< Note> patch)
        {
            var note = dbcontext.Notes.FirstOrDefault(n => n.Id == id && !n.IsDeleted);
            if (note == null)
                return NotFound();
            patch.ApplyTo(note,ModelState);

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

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

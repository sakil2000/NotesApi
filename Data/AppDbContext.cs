using Microsoft.EntityFrameworkCore;
using NotesApi.Models;
using System.Data;

namespace NotesApi.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options):base(options)
        {
            
        }
        public DbSet<Note> Notes { get; set; }
        public DbSet<User>Users { get; set; }
    }
}
